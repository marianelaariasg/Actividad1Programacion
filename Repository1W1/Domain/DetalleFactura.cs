using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositorioFacturacionProductos.Domain
{
    public class DetalleFactura
    {
        public int Codigo { get; set; }
        //public Factura Factura { get; set; }
        public Articulo Articulo { get; set; }
        public int Cantidad { get; set; }

        public double Precio { get; set; }

        public double SubTotal()
        {
            return Precio * Cantidad;
        }

        //public List<DetalleFactura> lstDetalleFactura;
    }
}
