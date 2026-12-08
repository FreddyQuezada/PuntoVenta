using PuntoVenta.Application.ViewModels;
using PuntoVenta.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Application.Interfaces
{
    public interface IVentaService
    {
        Task RegistrarVentaAsync(RegistrarVentaViewModel modelo);

        Task<IEnumerable<Venta>> ObtenerVentasAsync();

        Task<Venta?> ObtenerVentaPorIdAsync(int id);
    }
}
