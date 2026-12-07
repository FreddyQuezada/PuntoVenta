using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Interfaces;
using PuntoVenta.Domain.Models;
using PuntoVenta.Infrastructure.Implementations.DbContexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Infrastructure.Implementations.Repositories
{
    public class FacturaRepository : IFacturaRepository
    {
        private readonly PuntoVentaContext _context;
        public FacturaRepository(PuntoVentaContext context)
        {
            _context = context;
        }
        public async Task<Factura?> ObtenerPorIdAsync(int id)
        {
            return await _context.Facturas
                .FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task AddAsync(Factura factura)
        {
            await _context.Facturas.AddAsync(factura);
            await _context.SaveChangesAsync();
        }
        public async Task<Factura?> ObtenerPorVentaIdAsync(int ventaId)
        {
            return await _context.Facturas
                .FirstOrDefaultAsync(f => f.VentaId == ventaId);
        }
    }
}
