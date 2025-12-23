using Consul;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RestaurantService.Config; 

public static class ConsulExtensions
{
    public static void AddConsulConfig(this IServiceCollection services, IConfiguration configuration)
    {
        var consulConfig = configuration.GetSection("ConsulConfig").Get<ConsulConfig>();
        services.AddSingleton(consulConfig);

        services.AddSingleton<IConsulClient, ConsulClient>(p => new ConsulClient(cfg =>
        {
            cfg.Address = new Uri(consulConfig.Address);
        }));

        services.Configure<ServiceConfig>(configuration.GetSection("ServiceConfig"));
    }

    public static IApplicationBuilder UseConsul(this IApplicationBuilder app, IHostApplicationLifetime lifetime)
    {
        var consulClient = app.ApplicationServices.GetRequiredService<IConsulClient>();
        var serviceConfig = app.ApplicationServices.GetRequiredService<Microsoft.Extensions.Options.IOptions<ServiceConfig>>().Value;

        var uri = new Uri($"{serviceConfig.ServiceAddress}:{serviceConfig.ServicePort}");

        var registration = new AgentServiceRegistration()
        {
            ID = serviceConfig.ServiceId,
            Name = serviceConfig.ServiceName,
            Address = uri.Host,
            Port = uri.Port,
            Check = new AgentServiceCheck
            {
                HTTP = $"{uri.Scheme}://{uri.Host}:{uri.Port}/health",
                Interval = TimeSpan.FromSeconds(10),
                Timeout = TimeSpan.FromSeconds(5),
                DeregisterCriticalServiceAfter = TimeSpan.FromMinutes(1)
            }
        };

        // register service on startup
        consulClient.Agent.ServiceRegister(registration).Wait();

        // deregister on shutdown
        lifetime.ApplicationStopping.Register(() =>
        {
            consulClient.Agent.ServiceDeregister(registration.ID).Wait();
        });

        return app;
    }
}
