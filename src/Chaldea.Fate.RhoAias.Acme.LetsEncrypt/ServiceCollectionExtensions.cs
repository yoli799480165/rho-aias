using Chaldea.Fate.RhoAias;
using Chaldea.Fate.RhoAias.Acme.LetsEncrypt;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IRhoAiasConfigurationBuilder AddRhoAiasLetsEncrypt(this IRhoAiasConfigurationBuilder builder)
    {
        builder.Services.AddRhoAiasLetsEncrypt(builder.Configuration);
        return builder;
    }

    public static IRhoAiasApplicationBuilder UseRhoAiasLetsEncrypt(this IRhoAiasApplicationBuilder app)
    {
        app.ApplicationBuilder.UseRhoAiasLetsEncrypt();
        return app;
    }

    public static IServiceCollection AddRhoAiasLetsEncrypt(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMemoryCache();
        services.Configure<RhoAiasLetsEncryptOptions>(configuration.GetSection("RhoAias:Acme:LetsEncrypt"));
        services.AddKeyedSingleton<IAcmeProvider, LetsEncryptAcmeProvider>("LetsEncrypt");
        return services;
    }

    public static IApplicationBuilder UseRhoAiasLetsEncrypt(this IApplicationBuilder app)
    {
        var endpoint = app.GetEndpointRoute();
        endpoint.MapGet("/.well-known/acme-challenge/{token}",
            async (IMemoryCache cache, HttpContext context, string token) =>
            {
                if (cache.TryGetValue(token, out var value))
                {
                    context.Response.ContentType = "text/plain";
                    await context.Response.WriteAsync(value.ToString());
                    return;
                }

                context.Response.StatusCode = 404;
            }).ExcludeFromDescription(); // ignore for swagger
        return app;
    }
}
