using PuntoVenta.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Domain.Interfaces
{
    public interface IVentaRepository
    {
        Task<IEnumerable<Venta>> ObtenerTodasAsync();
        Task<Venta?> ObtenerPorIdAsync(int id);
        Task RegistrarAsync(Venta venta);
    }
}
