using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Interfaces;
using PuntoVenta.Domain.Models;
using PuntoVenta.Infrastructure.Implementations.DbContexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Infrastructure.Implementations.Repositories
{
    public class VentaRepository : IVentaRepository
    {
        private readonly PuntoVentaContext _context;
        public VentaRepository(PuntoVentaContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Venta>> ObtenerTodasAsync()
        {
            return await _context.Ventas.AsNoTracking().ToListAsync();
        }
        public async Task<Venta?> ObtenerPorIdAsync(int id)
        {
            return await _context.Ventas
                .FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task RegistrarAsync(Venta venta)
        {
            await _context.Ventas.AddAsync(venta);
            await _context.SaveChangesAsync();
        }
    }
}
