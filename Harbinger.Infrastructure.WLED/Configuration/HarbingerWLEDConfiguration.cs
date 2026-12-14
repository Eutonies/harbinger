using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace Harbinger.Infrastructure.WLED.Configuration;

public class HarbingerWLEDConfiguration
{
    public const string DefaultElementName = "WLED";

    public string WebSocketUrl { get; set; }


    public static HarbingerWLEDConfiguration Bind(IConfiguration conf, string configurationElementName = DefaultElementName)
    {
        var returnee = new HarbingerWLEDConfiguration();
        conf.Bind(configurationElementName, returnee);
        return returnee;
    }


}

public static class HarbingerWLEDConfigurationExtensions
{
    public static IServiceCollection AddWLEDConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        var config = HarbingerWLEDConfiguration.Bind(configuration);
        services.ConfigureOptions(config);
        services.AddSingleton(config);
        return services;
    }
}

