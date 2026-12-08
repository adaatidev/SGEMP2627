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
            services.AddScoped<IDistritoRepository, DistritoRepository>();
            services.AddSingleton<IChicaMagicaRepository, ChicaMagicaRepository>();

            services.AddScoped<IGetListadoChicasMagicasByDistritoIdUseCase, GetListadoChicasMagicasByDistritoIdUseCase>();
            services.AddScoped<IAnadirChicaMagicaUseCase, AnadirChicaMagicaUseCase>();

            return services;
        }
    }
}