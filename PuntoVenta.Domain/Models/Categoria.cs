using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Domain.Models
{
    internal class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}
