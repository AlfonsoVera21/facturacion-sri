using FacturacionSri.Application.Abstractions.Persistence;
using FacturacionSri.Application.Abstractions.Subscriptions;
using FacturacionSri.Infrastructure.Email;
using FacturacionSri.Infrastructure.Persistence;
using FacturacionSri.Infrastructure.Subscriptions;
using FacturacionSri.Sri.Autorizacion;
using FacturacionSri.Sri.Envio;
using FacturacionSri.Sri.Firma;
using FacturacionSri.Sri.Pdf;
using FacturacionSri.Sri.Xml;
using Microsoft.Extensions.DependencyInjection;

namespace FacturacionSri.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
        services.AddScoped<ISubscriptionService, SubscriptionService>();
        services.AddHttpClient();
        services.AddScoped<ClaveAccesoGenerator>();
        services.AddScoped<FacturaXmlGenerator>();
        services.AddScoped<FirmaXmlService>();
        services.AddScoped<SriRecepcionService>();
        services.AddScoped<SriAutorizacionService>();
        services.AddScoped<FacturaPdfService>();
        services.AddScoped<EmailService>();

        if (!IsEfDesignTime())
        {
            services.AddHostedService<SubscriptionExpirationWorker>();
        }

        return services;
    }

    private static bool IsEfDesignTime()
    {
        var commandLine = Environment.CommandLine;
        return commandLine.Contains("dotnet-ef", StringComparison.OrdinalIgnoreCase) ||
               commandLine.Contains("ef.dll", StringComparison.OrdinalIgnoreCase);
    }
}
