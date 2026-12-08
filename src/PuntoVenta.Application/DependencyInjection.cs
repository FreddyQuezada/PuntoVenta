using Microsoft.Extensions.DependencyInjection;
using PuntoVenta.Application.Interfaces;
using PuntoVenta.Application.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(
            this IServiceCollection services)
        {
            services.AddScoped<IVentaService, VentaService>();

            return services;
        }
    }
}
