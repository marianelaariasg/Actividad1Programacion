using RepositorioFacturacionProductos.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositorioFacturacionProductos.Data
{
    public interface IFacturaRepositorio
    {
        Factura GetById (int id);

        List<Factura> GetAll();
        bool Save (Factura factura);


    }
}
