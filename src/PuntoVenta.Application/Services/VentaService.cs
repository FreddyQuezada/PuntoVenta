using PuntoVenta.Application.Interfaces;
using PuntoVenta.Application.ViewModels;
using PuntoVenta.Domain.Interfaces;
using PuntoVenta.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Application.Services
{
    public class VentaService : IVentaService
    {
        private readonly IProductoRepository _productoRepository;
        private readonly IVentaRepository _ventaRepository;

        public VentaService(
            IProductoRepository productoRepository,
            IVentaRepository ventaRepository)
        {
            _productoRepository = productoRepository;
            _ventaRepository = ventaRepository;
        }

        public async Task RegistrarVentaAsync(
            RegistrarVentaViewModel modelo)
        {
            // Validar que exista al menos un producto
            if (modelo.Productos == null || !modelo.Productos.Any())
            {
                throw new InvalidOperationException(
                    "La venta debe contener al menos un producto.");
            }

            var venta = new Venta
            {
                ClienteId = modelo.ClienteId,
                Fecha = DateTime.Now,
                Detalles = new List<DetalleVenta>()
            };

            decimal total = 0;

            foreach (var item in modelo.Productos)
            {
                // Validar cantidad
                if (item.Cantidad <= 0)
                {
                    throw new InvalidOperationException(
                        "La cantidad debe ser mayor que cero.");
                }

                // Consultar producto
                var producto = await _productoRepository
                    .ObtenerPorIdAsync(item.ProductoId);

                if (producto == null)
                {
                    throw new InvalidOperationException(
                        "Uno de los productos no existe.");
                }

                // Validar stock
                if (item.Cantidad > producto.Stock)
                {
                    throw new InvalidOperationException(
                        $"Stock insuficiente para {producto.Nombre}.");
                }

                // Calcular subtotal
                decimal subtotal = producto.Precio * item.Cantidad;

                var detalle = new DetalleVenta
                {
                    ProductoId = producto.Id,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = producto.Precio,
                    Subtotal = subtotal
                };

                venta.Detalles.Add(detalle);

                total += subtotal;
            }

            venta.Total = total;

            // Guardar la venta
            await _ventaRepository.RegistrarAsync(venta);
        }

        public async Task<IEnumerable<Venta>> ObtenerVentasAsync()
        {
            return await _ventaRepository.ObtenerTodasAsync();
        }

        public async Task<Venta?> ObtenerVentaPorIdAsync(int id)
        {
            return await _ventaRepository.ObtenerPorIdAsync(id);
        }
    }
}