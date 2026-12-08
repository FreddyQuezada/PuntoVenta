using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Application.ViewModels
{
    public class RegistrarVentaViewModel
    {
        public int ClienteId { get; set; }

        public List<ProductoVentaViewModel> Productos { get; set; }
            = new();
    }

    public class ProductoVentaViewModel
    {
        public int ProductoId { get; set; }

        public int Cantidad { get; set; }
    }
}
