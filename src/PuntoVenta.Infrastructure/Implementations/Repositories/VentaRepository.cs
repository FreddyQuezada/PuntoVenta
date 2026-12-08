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
        /*
         * public async Task<IEnumerable<Venta>> ObtenerTodasAsync()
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
    }*/
        public async Task RegistrarAsync(Venta venta)
        {
            using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Consultar los productos involucrados
                var ids = venta.Detalles
                    .Select(d => d.ProductoId)
                    .Distinct()
                    .ToList();

                var productos = await _context.Productos
                    .Where(p => ids.Contains(p.Id))
                    .ToListAsync();

                // 2. Validar nuevamente el inventario
                foreach (var detalle in venta.Detalles)
                {
                    var producto = productos.FirstOrDefault(
                        p => p.Id == detalle.ProductoId);

                    if (producto == null)
                        throw new InvalidOperationException(
                            "Producto no encontrado.");

                    if (producto.Stock < detalle.Cantidad)
                        throw new InvalidOperationException(
                            $"Stock insuficiente para {producto.Nombre}.");
                }

                // 3. Guardar la venta y sus detalles
                _context.Ventas.Add(venta);

                await _context.SaveChangesAsync();

                // 4. Descontar inventario
                foreach (var detalle in venta.Detalles)
                {
                    var producto = productos.First(
                        p => p.Id == detalle.ProductoId);

                    producto.Stock -= detalle.Cantidad;
                }

                // 5. Crear la factura
                var factura = new Factura
                {
                    Numero = $"FAC-{venta.Id:D6}",
                    Fecha = DateTime.Now,
                    VentaId = venta.Id,
                    Total = venta.Total
                };

                _context.Facturas.Add(factura);

                await _context.SaveChangesAsync();

                // 6. Confirmar transacción
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<Venta>> ObtenerTodasAsync()
        {
            return await _context.Ventas
                .Include(v => v.Cliente)
                .OrderByDescending(v => v.Fecha)
                .ToListAsync();
        }

        public async Task<Venta?> ObtenerPorIdAsync(int id)
        {
            return await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles)
                    .ThenInclude(d => d.Producto)
                .Include(v => v.Factura)
                .FirstOrDefaultAsync(v => v.Id == id);
        }
    }
}
