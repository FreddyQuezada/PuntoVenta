using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Infrastructure.Implementations.DbContexts
{
    public class PuntoVentaContextFactory
        : IDesignTimeDbContextFactory<PuntoVentaContext>
    {
        public PuntoVentaContext CreateDbContext(string[] args)
        {
            var optionsBuilder =
            new DbContextOptionsBuilder<PuntoVentaContext>();

            optionsBuilder.UseSqlServer(
                "Server=localhost,1433;Database=PuntoDeVenta;User Id=sa;Password=Itla12345#;TrustServerCertificate=True"
            );

            return new PuntoVentaContext(optionsBuilder.Options);
        }
    }
}
