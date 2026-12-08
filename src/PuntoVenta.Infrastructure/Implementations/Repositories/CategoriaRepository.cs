using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Interfaces;
using PuntoVenta.Domain.Models;
using PuntoVenta.Infrastructure.Implementations.DbContexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Infrastructure.Implementations.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        public CategoriaRepository(PuntoVentaContext context)
        {
            _context = context;
        }
        private readonly PuntoVentaContext _context;

        public async Task<IEnumerable<Categoria>> ObtenerTodasAsync()
        {
            return await _context.Categorias.AsNoTracking().ToListAsync();
        }
        public async Task<Categoria?> ObtenerPorIdAsync(int id)
        {
            return await _context.Categorias
                .FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task AddAsync(Categoria categoria)
        {
            await _context.Categorias.AddAsync(categoria);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Categoria categoria) 
        {
            _context.Categorias.Update(categoria);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(Categoria categoria)
        {
            _context.Categorias.Remove(categoria);
            await _context.SaveChangesAsync();
        }
    }
}
