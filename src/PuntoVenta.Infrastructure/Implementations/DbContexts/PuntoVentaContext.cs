using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using PuntoVenta.Domain.Models;

namespace PuntoVenta.Infrastructure.Implementations.DbContexts
{
    public class PuntoVentaContext : DbContext
    {
        public PuntoVentaContext(DbContextOptions<PuntoVentaContext> options)
            : base(options) { }
        public virtual DbSet<Categoria> Categorias { get; set; }
        public virtual DbSet<Cliente> Clientes { get; set; }
        public virtual DbSet<DetalleVenta> DetallesVenta { get; set; }
        public virtual DbSet<Factura> Facturas { get; set; }
        public virtual DbSet<Producto> Productos { get; set; }
        public virtual DbSet<Venta> Ventas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(PuntoVentaContext).Assembly);
        }
    }
}