using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositorioFacturacionProductos.Domain
{
    public class Factura
    {
        public int IdFactura { get; set; }
        public string Cliente { get; set; }
        public DateTime Fecha { get; set; }
        public FormaPago FormaPago { get; set; }
        //public List<FormaPago> lstFormaPagos { get; set; }

        
        public List<DetalleFactura> DetalleFactura { get; set; }

        

        public Factura() //inicializa la lista cuando se crea una factura
        {
            DetalleFactura = new List<DetalleFactura>();
            //lstFormaPagos = new List<FormaPago>();
        }

        public void AgregarDetalle(DetalleFactura detalleFactura)
        {
            DetalleFactura.Add(detalleFactura);

        }

        //public void AgregarFormaPago(FormaPago formapago)
        //{
        //    lstFormaPagos.Add(formapago);

        //}

        public void RemoverDetalle(int index)
        {
            DetalleFactura.RemoveAt(index);
            //lstFormaPagos.RemoveAt(index);  
        }

        public double Total()
        {   
            double total = 0;
            foreach (DetalleFactura detalleFactura in DetalleFactura)
            {
                total += detalleFactura.SubTotal();
            }

            return total;
        }
         

    }
}
