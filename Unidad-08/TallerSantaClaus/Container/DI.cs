using Application.UseCases.Classes;
using Application.UseCases.Interfaces;
using Data.Repositories;
using Domain.Interfaces.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Container
{
    public static class DI
    {
        public static IServiceCollection AddContainer(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<ICartaRepository, CartaRepository>();
            services.AddScoped<IGetTallerSantaUseCase, GetTallerSantaUseCase>();
            services.AddScoped<IEditarCartaUseCase, EditarCartaUseCase>();
            services.AddScoped<IAnadirCartaUseCase, AnadirCartaUseCase>();
            return services;
        }
    }
}
