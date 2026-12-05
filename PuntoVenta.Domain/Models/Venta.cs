using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Domain.Models
{
    internal class Venta
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public int ClienteId { get; set; }
        public decimal Total { get; set; }
        public Cliente Cliente { get; set; } = null!;
        public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
        public Factura? Factura { get; set; }
    }
}
