using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace RepositorioFacturacionProductos.Data.Utils
{
    public interface IUnitOfWork : IDisposable //limpia lo que queda de las conexiones
    {
        // Sirve para centralizar el acceso a los repositorios y controlar las transacciones.

        //repositorios disponibles
        IArticuloRepositorio Articulo { get;  }
        IFacturaRepositorio Factura { get; }

        //metodos de control de transaccion
        void BeginTransaction();
        void Commit();
        void Rollback();
    }
}
