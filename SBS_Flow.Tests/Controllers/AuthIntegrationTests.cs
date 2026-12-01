using Microsoft.Extensions.Configuration;
using SBS_Flow.Application.Features.Authentication.DTOs;
using SBS_Flow.Application.ServiceExpenses.Commands.CreateServiceExpense;
using SBS_Flow.Application.ServiceOrders.Commands.CreateServiceOrder;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace SBS_Flow.Tests.Controllers
{

    public sealed class AuthIntegrationTests : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        private readonly string _csrfHeaderName;
        private readonly string _sessionCookieExpiresAtHeaderName;
        private readonly string _sessionCookieIssuedAtHeaderName;

        private readonly string _email;
        private readonly string _password;

        public string? IdentityCookie { get; private set; }
        public string? CsrfToken { get; private set; }
        public string? AccessToken { get; private set; }
        public DateTimeOffset? TokenExpiresAt { get; private set; }

        public string? SessionCookieExpiresAt { get; private set; }
        public string? SessionCookieIssuedAt { get; private set; }

        private static readonly JsonSerializerOptions JsonOptions =
            new(JsonSerializerDefaults.Web);

        public AuthIntegrationTests()
        {
            _configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .AddUserSecrets<AuthIntegrationTests>()
                .Build();

            var apiBaseUrl = GetRequiredSetting(
                "IntegrationTests:ApiBaseUrl");

            _csrfHeaderName = GetRequiredSetting(
                "IntegrationTests:CsrfHeaderName");

            _sessionCookieExpiresAtHeaderName = GetRequiredSetting(
                "IntegrationTests:SessionCookieExpiresAtHeaderName");

            _sessionCookieIssuedAtHeaderName = GetRequiredSetting(
                "IntegrationTests:SessionCookieIssuedAtHeaderName");

            _email = GetRequiredSetting("Identity:Users:0:Email");
            _password = GetRequiredSetting("Identity:Users:0:Password");

            var handler = new HttpClientHandler
            {
                UseCookies = false
            };

            _httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri(apiBaseUrl),
                Timeout = TimeSpan.FromMinutes(30)
            };
        }

        private string GetRequiredSetting(string key) =>
            _configuration[key]
            ?? throw new InvalidOperationException(
                $"A configuração '{key}' não foi encontrada.");

        [Fact]
        public async Task LoginAsync()
        {
            var command = new
            {
                Email = _email,
                Password = _password,
                RememberMe = false
            };

            using var response = await _httpClient.PostAsJsonAsync(
                "auth/login",
                command);

            var responseBody = await response.Content.ReadAsStringAsync();

            Assert.True(
                response.IsSuccessStatusCode,
                $"Login falhou: {(int)response.StatusCode} - {responseBody}");

            Assert.True(
                response.Headers.TryGetValues(
                    "Set-Cookie",
                    out var setCookieHeaders),
                "A resposta não contém Set-Cookie.");

            // Preserva todos os cookies, incluindo autenticação e antiforgery.
            IdentityCookie = string.Join(
                "; ",
                setCookieHeaders!
                    .Select(header => header.Split(';', 2)[0]));

            Assert.False(string.IsNullOrWhiteSpace(IdentityCookie));

            Assert.True(
                response.Headers.TryGetValues(
                    _csrfHeaderName,
                    out var csrfHeaders),
                $"A resposta não contém o cabeçalho {_csrfHeaderName}.");

            CsrfToken = csrfHeaders!.FirstOrDefault();

            Assert.False(
                string.IsNullOrWhiteSpace(CsrfToken),
                "O token CSRF não foi retornado no login.");

            if (response.Headers.TryGetValues(
                    _sessionCookieExpiresAtHeaderName,
                    out var expiresHeaders))
            {
                SessionCookieExpiresAt = expiresHeaders.FirstOrDefault();
            }

            if (response.Headers.TryGetValues(
                    _sessionCookieIssuedAtHeaderName,
                    out var issuedHeaders))
            {
                SessionCookieIssuedAt = issuedHeaders.FirstOrDefault();
            }

            await CaptureAccessTokenAsync();
        }

        private async Task CaptureAccessTokenAsync(
            CancellationToken cancellationToken = default)
        {
            Assert.False(
                string.IsNullOrWhiteSpace(IdentityCookie),
                "É necessário executar o login antes de solicitar o token.");

            Assert.False(
                string.IsNullOrWhiteSpace(CsrfToken),
                "É necessário obter o token CSRF antes de solicitar o Access Token.");

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "auth/token");

            request.Headers.Add("Cookie", IdentityCookie);
            request.Headers.Add(_csrfHeaderName, CsrfToken);

            using var response = await _httpClient.SendAsync(
                request,
                cancellationToken);

            var responseBody = await response.Content.ReadAsStringAsync(
                cancellationToken);

            Assert.True(
                response.IsSuccessStatusCode,
                $"Emissão do token falhou: {(int)response.StatusCode} - {responseBody}");

            var token = JsonSerializer.Deserialize<AccessTokenDTO>(
                responseBody,
                JsonOptions);

            Assert.NotNull(token);
            Assert.False(string.IsNullOrWhiteSpace(token.AccessToken));

            AccessToken = token.AccessToken;
        }

        [Fact]
        public async Task CreateCustomers_ShouldHandleConcurrentRequests()
        {
            await LoginAsync();

            const int customerCount = 10;
            const int maxDegreeOfParallelism = 50;

            using var cancellationTokenSource =
                new CancellationTokenSource(TimeSpan.FromMinutes(2));

            var results = new ConcurrentBag<
                (int Index, HttpStatusCode StatusCode, string Body)>();

            await Parallel.ForEachAsync(
                Enumerable.Range(1, customerCount),
                new ParallelOptions
                {
                    MaxDegreeOfParallelism = maxDegreeOfParallelism,
                    CancellationToken = cancellationTokenSource.Token
                },
                async (index, cancellationToken) =>
                {
                    var result = await CreateCustomerAsync(
                        index,
                        cancellationToken);

                    results.Add((
                        index,
                        result.StatusCode,
                        result.Body));
                });

            Assert.Equal(customerCount, results.Count);

            var failures = results
                .Where(result => result.StatusCode != HttpStatusCode.Created)
                .OrderBy(result => result.Index)
                .ToArray();

            Assert.True(
                failures.Length == 0,
                "Falha na criação de customers:" +
                Environment.NewLine +
                string.Join(
                    Environment.NewLine,
                    failures.Select(failure =>
                        $"Customer {failure.Index}: HTTP " +
                        $"{(int)failure.StatusCode} - {failure.Body}")));
        }

        private async Task<(
            HttpStatusCode StatusCode,
            string Body,
            Guid? CustomerId)>
            CreateCustomerAsync(
                int index,
                CancellationToken cancellationToken = default)
        {
            var uniqueId = Guid.NewGuid().ToString("N");

            var command = new
            {
                Name = $"Customer Test {index}-{uniqueId}",
                Phone = (string?)null,
                Email = $"customer-{uniqueId}@example.test"
            };

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "customers")
            {
                Content = JsonContent.Create(command)
            };

            request.Headers.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    AccessToken);

            using var response = await _httpClient.SendAsync(
                request,
                cancellationToken);

            var body = await response.Content.ReadAsStringAsync(
                cancellationToken);

            Guid? customerId =
                response.StatusCode == HttpStatusCode.Created
                    ? JsonSerializer.Deserialize<Guid>(body)
                    : null;

            return (response.StatusCode, body, customerId);
        }

        [Fact]
        public async Task CreateServiceOrders_ShouldHandleConcurrentRequests()
        {
            await LoginAsync();

            const int customerCount = 1000;
            const int ordersPerCustomer = 1000;

            using var cancellationTokenSource =
                new CancellationTokenSource(TimeSpan.FromMinutes(30));

            var customers = new ConcurrentBag<Guid>();

            await Parallel.ForEachAsync(
                Enumerable.Range(1, customerCount),
                new ParallelOptions
                {
                    CancellationToken = cancellationTokenSource.Token
                },
                async (index, cancellationToken) =>
                {
                    var result = await CreateCustomerAsync(
                        index,
                        cancellationToken);

                    Assert.True(
                        result.StatusCode == HttpStatusCode.Created &&
                        result.CustomerId is not null,
                        $"Customer {index} não foi criado. " +
                        $"HTTP {(int)result.StatusCode}: {result.Body}");

                    customers.Add(result.CustomerId.Value);
                });

            Assert.Equal(customerCount, customers.Count);

            var orders = customers
                .SelectMany((customer, customerIndex) =>
                    Enumerable.Range(1, ordersPerCustomer)
                        .Select(orderIndex => new
                        {
                            CustomerId = customer,
                            Index = customerIndex * ordersPerCustomer + orderIndex
                        }))
                .ToArray();

            var failures = new ConcurrentBag<string>();

            await Parallel.ForEachAsync(
                orders,
                new ParallelOptions
                {
                    CancellationToken = cancellationTokenSource.Token
                },
                async (order, cancellationToken) =>
                {
                    var result = await CreateServiceOrderAsync(
                        order.CustomerId,
                        order.Index,
                        cancellationToken);

                    if (result.StatusCode != HttpStatusCode.Created)
                    {
                        failures.Add(
                            $"Ordem {order.Index}: HTTP " +
                            $"{(int)result.StatusCode} - {result.Body}");
                    }
                });

            Assert.Empty(failures);
        }

        private async Task<(
            HttpStatusCode StatusCode,
            string Body,
            Guid? ServiceOrderId)>
            CreateServiceOrderAsync(
                Guid customerId,
                int index,
                CancellationToken cancellationToken = default)
        {
            CreateServiceOrderCommand command = new(
                customerId,
                $"Service Order Test {index}",
                $"Local de teste {index}",
                (DateTimeOffset?)null,
                150.00m + index);

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "serviceorders")
            {
                Content = JsonContent.Create(command)
            };

            request.Headers.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    AccessToken);

            using var response = await _httpClient.SendAsync(
                request,
                cancellationToken);

            var body = await response.Content.ReadAsStringAsync(
                cancellationToken);

            Guid? serviceOrderId =
                response.StatusCode == HttpStatusCode.Created
                    ? JsonSerializer.Deserialize<Guid>(body)
                    : null;

            return (response.StatusCode, body, serviceOrderId);
        }

        [Fact]
        public async Task CreateServiceExpenses_ShouldHandleConcurrentRequests()
        {
            await LoginAsync();

            const int expenseCount = 1000000;

            using var cancellationTokenSource =
                new CancellationTokenSource(TimeSpan.FromMinutes(30));

            // Cria o customer e a ordem que serão utilizados pelas despesas.
            var customer = await CreateCustomerAsync(
                1,
                cancellationTokenSource.Token);

            Assert.True(
                customer.StatusCode == HttpStatusCode.Created &&
                customer.CustomerId is not null,
                $"Customer não foi criado. HTTP {(int)customer.StatusCode}: {customer.Body}");

            var order = await CreateServiceOrderAsync(
                customer.CustomerId.Value,
                1,
                cancellationTokenSource.Token);

            Assert.True(
                order.StatusCode == HttpStatusCode.Created &&
                order.ServiceOrderId is not null,
                $"Ordem não foi criada. HTTP {(int)order.StatusCode}: {order.Body}");

            var results = new ConcurrentBag<
                (int Index, HttpStatusCode StatusCode, string Body, Guid? ExpenseId)>();

            await Parallel.ForEachAsync(
                Enumerable.Range(1, expenseCount),
                new ParallelOptions
                {
                    CancellationToken = cancellationTokenSource.Token
                },
                async (index, cancellationToken) =>
                {
                    var result = await CreateServiceExpenseAsync(
                        order.ServiceOrderId.Value,
                        index,
                        cancellationToken);

                    results.Add((
                        index,
                        result.StatusCode,
                        result.Body,
                        result.ExpenseId));
                });

            Assert.Equal(expenseCount, results.Count);

            var failures = results
                .Where(x => x.StatusCode != HttpStatusCode.Created)
                .OrderBy(x => x.Index)
                .ToArray();

            Assert.True(
                failures.Length == 0,
                "Falha na criação de despesas:" +
                Environment.NewLine +
                string.Join(
                    Environment.NewLine,
                    failures.Select(x =>
                        $"Despesa {x.Index}: HTTP {(int)x.StatusCode} - {x.Body}")));

            Assert.All(results, x => Assert.NotNull(x.ExpenseId));

            Assert.Equal(
                expenseCount,
                results.Select(x => x.ExpenseId).Distinct().Count());
        }

        private async Task<(
            HttpStatusCode StatusCode,
            string Body,
            Guid? ExpenseId)>
            CreateServiceExpenseAsync(
                Guid serviceOrderId,
                int index,
                CancellationToken cancellationToken = default)
        {
            Assert.False(
                string.IsNullOrWhiteSpace(AccessToken),
                "É necessário emitir o token antes de criar despesas.");

            var command = new CreateServiceExpenseCommand(
                serviceOrderId,
                $"Service Expense Test {index}",
                "Teste",
                50.00m + index,
                DateTimeOffset.UtcNow);

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "serviceexpenses")
            {
                Content = JsonContent.Create(command)
            };

            request.Headers.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    AccessToken);

            using var response = await _httpClient.SendAsync(
                request,
                cancellationToken);

            var body = await response.Content.ReadAsStringAsync(
                cancellationToken);

            Guid? expenseId =
                response.StatusCode == HttpStatusCode.Created
                    ? JsonSerializer.Deserialize<Guid>(body)
                    : null;

            return (response.StatusCode, body, expenseId);
        }

        public void Dispose()
        {
            _httpClient.Dispose();            
        }
    }

}
