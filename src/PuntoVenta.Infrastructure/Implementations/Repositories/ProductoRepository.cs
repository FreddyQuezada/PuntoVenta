using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Interfaces;
using PuntoVenta.Domain.Models;
using PuntoVenta.Infrastructure.Implementations.DbContexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Infrastructure.Implementations.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly PuntoVentaContext _context;
        public ProductoRepository(PuntoVentaContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Producto>> ObtenerTodasAsync()
        {
            return await _context.Productos.AsNoTracking().ToListAsync();
        }
        public async Task AddAsync(Producto producto)
        {
            await _context.Productos.AddAsync(producto);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Producto producto)
        {
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(Producto producto)
        {
            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
        }
        public async Task<Producto?> ObtenerPorIdAsync(int id)
        {
            return await _context.Productos
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
