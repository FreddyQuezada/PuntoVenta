using PuntoVenta.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Domain.Interfaces
{
    public interface IFacturaRepository
    {
        Task<Factura?> ObtenerPorIdAsync(int id);
        Task<Factura?> ObtenerPorVentaIdAsync(int ventaId);
        Task AddAsync(Factura factura);
    }
}
