using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace SBS_Flow.Web.Filters
{
    public sealed class ConfigureSessionInfoOptions
    : IConfigureOptions<MvcOptions>
    {
        public void Configure(MvcOptions options)
        {
            options.Filters.AddService<SessionInfoResultFilter>();
        }
    }
}
