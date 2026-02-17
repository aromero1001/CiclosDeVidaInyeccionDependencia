
//Quiero hacer inyeccion de dependencia en un proyecto de consola, para eso necesito instalar el paquete Microsoft.Extensions.DependencyInjection
using System;
using Microsoft.Extensions.DependencyInjection;
using CiclosDeVidaInyeccionDependencia.Repositories;
using CiclosDeVidaInyeccionDependencia.Classes;
using CiclosDeVidaInyeccionDependencia.Services;

namespace CiclosDeVidaInyeccionDependencia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);

            serviceCollection.AddTransient<TicketService>();

            var serviceProvider = serviceCollection.BuildServiceProvider();

            Console.WriteLine("-- Constructor Injection --");
            var serviceByConstructor = serviceProvider.GetService<TicketService>();
            serviceByConstructor.DoWorkUsingConstructorInjectedRepo();

            Console.WriteLine("\n-- Setter (Property) Injection --");
            var serviceBySetter = serviceProvider.GetService<TicketService>();
            serviceBySetter.Repository = serviceProvider.GetService<ITicketRepository>();
            serviceBySetter.DoWorkUsingPropertyInjectedRepo();

            Console.WriteLine("\n-- Method Injection --");
            // Method injection: resolvemos el repositorio y lo pasamos al método
            var serviceByMethod = serviceProvider.GetService<TicketService>();
            var repo = serviceProvider.GetService<ITicketRepository>();
            serviceByMethod.DoWorkUsingMethodInjectedRepo(repo);
        }

        public static void ConfigureServices(IServiceCollection services)
        {
            // Registrando el repositorio de tickets como un servicio Transient
            services.AddTransient<ITicketRepository, TicketRepository>();
            // Registrando el repositorio de tickets como un servicio Scoped
            // services.AddScoped<ITicketRepository, TicketRepository>();
            // Registrando el repositorio de tickets como un servicio Singleton
            // services.AddSingleton<ITicketRepository, TicketRepository>();
        }

    }
}