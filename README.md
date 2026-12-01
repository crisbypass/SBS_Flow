# SBS.Flow

Sistema web desenvolvido como parte de um projeto de extensão universitária, com o objetivo de apoiar a gestão de clientes, ordens de serviço e despesas associadas às atividades de uma empresa de prestação de serviços.

## Objetivo

O SBS.Flow busca centralizar informações operacionais, facilitar o acompanhamento das ordens de serviço e organizar os registros de despesas vinculadas a cada serviço, contribuindo para a organização e o controle das atividades da empresa parceira.

## Funcionalidades

- **Clientes:** cadastro, consulta, atualização e exclusão.
- **Ordens de serviço:** cadastro, consulta, atualização e exclusão.
- **Despesas:** cadastro, consulta, atualização e exclusão de despesas vinculadas às ordens de serviço.
- **Consultas paginadas:** listagem dos registros com suporte à paginação.
- **Validações:** validações de entrada e regras de domínio.
- **Autenticação e autorização:** gerenciamento de sessão por cookies, autenticação por JWT Bearer e proteção dos endpoints da API conforme as políticas de autorização.

## Tecnologias

### Backend

- C#
- ASP.NET Core
- Arquitetura em camadas
- Entity Framework Core

### Frontend

- React
- TypeScript
- Vite

## Segurança e autenticação

A aplicação utiliza mecanismos de autenticação e proteção de sessão integrados ao ASP.NET Core:

- **Sessão por cookies:** gerenciamento da sessão autenticada por meio de cookies protegidos, com renovação e controle de validade da sessão.
- **Proteção contra CSRF:** utilização de tokens antiforgery para proteger operações realizadas por meio da sessão baseada em cookies.
- **JWT Bearer:** autenticação de requisições aos endpoints protegidos da API por meio de tokens JWT enviados no cabeçalho `Authorization`, utilizando o esquema `Bearer`.
- **Autorização:** aplicação de políticas de autorização para controlar o acesso aos recursos da API.

Os mecanismos são utilizados conforme a finalidade de cada endpoint e o fluxo de autenticação correspondente.

## Estrutura do projeto

```text
SBS.Flow/
├── SBS.Flow.Domain/
├── SBS.Flow.Application/
├── SBS.Flow.Infrastructure/
├── SBS.Flow.Web/
├── sbs_flow.react.client/
└── docs/
    └── uml/
```

### Camadas da aplicação

| Projeto | Responsabilidade |
|---|---|
| `SBS.Flow.Domain` | Entidades e regras de domínio. |
| `SBS.Flow.Application` | Casos de uso, Commands, Queries, Handlers, validações e contratos. |
| `SBS.Flow.Infrastructure` | Implementações de infraestrutura e persistência. |
| `SBS.Flow.Web` | API HTTP, Controllers e integração das camadas. |
| `sbs_flow.react.client` | Interface web desenvolvida em React. |

## Documentação

Os diagramas UML estão disponíveis no diretório [`docs/uml`](docs/uml):

- [Arquitetura](docs/uml/architecture/architecture.mmd)
- [Modelo de classes do domínio](docs/uml/classes/domain-model.mmd)
- [Casos de uso](docs/uml/use-cases/use-cases.mmd)
- [Sequência — Criar Cliente](docs/uml/sequence/create-customer.mmd)
- [Sequência — Criar Ordem de Serviço](docs/uml/sequence/create-service-order.mmd)
- [Sequência — Criar Despesa](docs/uml/sequence/create-service-expense.mmd)

## Instalação e execução

### Pré-requisitos

- Git
- .NET SDK compatível com o projeto
- Node.js e npm

Recomenda-se utilizar o .NET SDK correspondente ao `TargetFramework` do projeto Web.

### 1. Clonar o repositório

```bash
git clone <URL_DO_REPOSITORIO>
cd SBS.Flow
```

### 2. Restaurar os pacotes do backend

Na raiz da solução:

```bash
dotnet restore
```

### 3. Configurar os User Secrets

O projeto utiliza o mecanismo User Secrets do ASP.NET Core para armazenar configurações locais que não devem ser versionadas.

Inicialize os User Secrets no projeto Web, caso necessário:

```bash
dotnet user-secrets init --project SBS.Flow.Web
```

Configure os valores necessários para execução dos testes:

```bash
dotnet user-secrets set "EmailProvider:SenderAddress" "SEU_EMAIL" --project SBS.Flow.Web
dotnet user-secrets set "EmailProvider:UserName" "SEU_EMAIL" --project SBS.Flow.Web
dotnet user-secrets set "Identity:Users:0:Email" "EMAIL_DO_ADMINISTRADOR_DE_TESTE" --project SBS.Flow.Web
```

O endereço do remetente e o usuário SMTP podem ser o mesmo, conforme a configuração do provedor.

Para conferir os secrets cadastrados localmente:

```bash
dotnet user-secrets list --project SBS.Flow.Web
```

### 4. Configuração de e-mail

O projeto possui configurações de validação de domínio de e-mail e de envio de mensagens por SMTP.

#### Domínios permitidos

Os domínios aceitos para os endereços de e-mail dos usuários da aplicação são definidos pela propriedade `EmailValidation:AllowedDomains`, no `appsettings.json`.

A configuração padrão contempla os seguintes provedores:

- `outlook.com`
- `yahoo.com`
- `yahoo.com.br`
- `gmail.com` (Google)

A validação restringe os endereços de e-mail dos usuários aos domínios configurados. Caso seja necessário utilizar outro provedor, os domínios correspondentes podem ser acrescentados à lista `AllowedDomains`.

Essa configuração diz respeito aos endereços aceitos pela aplicação e não determina qual provedor será utilizado para o envio das mensagens.

#### Provedor SMTP

O envio de e-mails utiliza configurações SMTP, que podem ser ajustadas no `appsettings.json` conforme o provedor escolhido.

Entre os parâmetros configuráveis estão:

- `EmailProvider:Host`: endereço do servidor SMTP.
- `EmailProvider:Port`: porta de comunicação.
- `EmailProvider:SenderName`: nome apresentado como remetente.
- `EmailProvider:SenderAddress`: endereço de e-mail do remetente.
- `EmailProvider:UserName`: usuário utilizado na autenticação SMTP.
- `EmailProvider:SecureSocketOptions`: modalidade de segurança da conexão.
- `EmailProvider:AppSecret`: senha de aplicativo utilizada na autenticação, quando exigida pelo provedor.

A configuração disponibilizada para demonstração utiliza uma senha de aplicativo SMTP. Essa credencial é específica para a autenticação de aplicações externas e **não substitui, altera ou interfere na senha original da conta de e-mail**.

Provedores que exigem autenticação por senha de aplicativo podem disponibilizar essa credencial nas configurações de segurança da própria conta. Ela não deve ser confundida com a senha convencional utilizada para acessar o serviço de e-mail.

Caso seja utilizado outro provedor SMTP, será necessário ajustar os parâmetros correspondentes e fornecer as credenciais exigidas por ele.

**Importante para os testes de envio:** é necessário configurar um endereço de e-mail válido e acessível, com uma conta compatível com as credenciais e o servidor SMTP definidos. Sem um endereço válido e uma configuração SMTP funcional, os testes de envio de mensagens não poderão ser concluídos corretamente.

### 5. Executar o backend

```bash
dotnet run --project SBS.Flow.Web
```

A API será inicializada de acordo com as configurações de execução do projeto.

### 6. Instalar as dependências do frontend

```bash
cd sbs_flow.react.client
```

Caso exista `package-lock.json`, utilize:

```bash
npm ci
```

Caso contrário:

```bash
npm install
```

### 7. Executar o frontend em desenvolvimento

```bash
npm run dev
```

O endereço local da interface será informado pelo Vite no terminal.

### 8. Gerar a versão de produção do frontend

Para gerar os arquivos otimizados da interface:

```bash
npm run build
```

O Vite gera os arquivos de produção no diretório `dist`, incluindo o documento HTML, os arquivos JavaScript, CSS e demais recursos utilizados pela aplicação.

Na configuração atual do projeto Web, os arquivos de interface destinados à hospedagem pelo ASP.NET Core são disponibilizados por meio de `wwwroot`. A geração e a disponibilização desses arquivos dependem da configuração de build do projeto frontend e da integração com o projeto Web.

### 9. Formas de execução da aplicação

O SBS.Flow permite duas formas de execução, conforme a necessidade do desenvolvedor.

#### Opção 1 — Backend e frontend executados separadamente

Nessa modalidade, o ASP.NET Core é executado como backend e o React é executado independentemente pelo servidor de desenvolvimento do Vite.

- Execute o backend com `dotnet run --project SBS.Flow.Web`.
- Execute o frontend com `npm run dev`, dentro do diretório `sbs_flow.react.client`.

Essa é uma forma prática de desenvolver e testar a aplicação, permitindo que backend e frontend sejam executados separadamente, sem a necessidade de atualizar os arquivos de `wwwroot` a cada alteração na interface.

#### Opção 2 — ASP.NET Core servindo os arquivos estáticos do React

Também é possível utilizar o próprio ASP.NET Core para hospedar a interface React, disponibilizando os arquivos estáticos gerados pelo Vite.

Para isso, gere a versão de produção do frontend:

```bash
npm run build
```

Nessa modalidade, é importante manter o conteúdo de `wwwroot` atualizado com os arquivos gerados pelo build do frontend, para que o ASP.NET Core disponibilize a versão mais recente da interface.

Sempre que houver alterações no frontend, gere novamente o build e atualize os arquivos estáticos utilizados pelo projeto Web.

As duas modalidades são válidas. A escolha depende da finalidade da execução: desenvolvimento independente dos projetos ou hospedagem integrada da interface pelo ASP.NET Core.

## Importante — Ambiente exclusivamente de teste

**As configurações disponibilizadas e utilizadas neste projeto são destinadas exclusivamente a desenvolvimento, demonstração e testes.**

- A identidade de administrador configurada na aplicação é fictícia e destinada ao ambiente de teste.
- A JWK (JSON Web Key) utilizada na configuração é uma chave de teste, mantida fixa para facilitar a reprodução e a execução do projeto.
- As demais configurações de teste podem ser mantidas para a execução local, desde que os dados necessários ao ambiente de cada desenvolvedor estejam corretamente configurados.
- O administrador fictício e as chaves de teste não representam credenciais ou configurações de segurança apropriadas para produção.
- Não utilize as configurações, credenciais, chaves ou identidades de teste em um ambiente de produção.
- Para executar os testes de envio de e-mail, utilize um endereço válido e credenciais apropriadas para testes.
- Não utilize nem compartilhe credenciais pessoais de terceiros.

### Proteção de dados

A aplicação utiliza o mecanismo **ASP.NET Core Data Protection**, disponibilizado pelo framework e registrado por meio de `AddDataProtection()`, para fornecer serviços gerenciados de proteção criptográfica de dados utilizados pelos componentes integrados ao mecanismo.

O gerenciamento das chaves de proteção é realizado pelo próprio sistema de Data Protection do ASP.NET Core.

O projeto não foi preparado com configurações de produção. A utilização em produção exigiria revisão e substituição das configurações de teste, credenciais, chaves criptográficas, identidade administrativa e demais parâmetros de segurança.

## Projeto de extensão

O SBS.Flow foi desenvolvido no contexto de uma atividade de extensão universitária, aproximando conhecimentos acadêmicos de uma demanda real da comunidade, por meio da construção de uma solução de software voltada à organização e gestão de serviços.