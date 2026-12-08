using Domain.Interfaces.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Data.Repositories;
using Microsoft.Extensions.Configuration;
using Application.UseCases.Interfaces;
using Application.UseCases.Classes;

namespace Container
{
    public static class DI
    {
        public static IServiceCollection AddContainer(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IMisionRepository, MisionRepository>();
            services.AddScoped<IListaMisionesConMisionSeleccionadaDTOUseCase, ListaMisionesConMisionSeleccionadaDTOUseCase>();
            return services;
        }
    }
}
