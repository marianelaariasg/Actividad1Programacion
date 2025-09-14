using Microsoft.Data.SqlClient;
using RepositorioFacturacionProductos.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositorioFacturacionProductos.Data.Utils
{
    public class UnitOfWork : IUnitOfWork
    {
        //implementacion de unit of work
        //usa una sola conexion y transaccion compartida para varios repositorios
        public IArticuloRepositorio Articulo { get;}
        public IFacturaRepositorio Factura { get; }

        private readonly SqlConnection _connection; // conexion a la bd
        private SqlTransaction _transaction; // transaccion activa

        //constructor iniciliza las conexiones y los repositorios

        public UnitOfWork()
        {
            _connection = DataHelper.GetInstance().GetConnection();
            Articulo = new ArticuloRepositorio(_connection); // se generan constructores 
            Factura = new FacturaRepositorio(_connection);

        }
        public void BeginTransaction()
        {
            if (_connection.State != System.Data.ConnectionState.Open)
                _connection.Open();

            _transaction = _connection.BeginTransaction();

            // Pasamos la transacción a los repositorios//usetransaction es un metodo que esta en los repositorios
            (Articulo as ArticuloRepositorio)?.UseTransaction(_transaction);
            (Factura as FacturaRepositorio)?.UseTransaction(_transaction);
        }

        //guarda los cambios
        public void Commit()
        {
            _transaction?.Commit();
            _connection.Close();
        }

        //libera los recursso
        public void Dispose()
        {
            _transaction?.Dispose();
            if (_connection.State == System.Data.ConnectionState.Open)
                _connection.Close();
        }

        //vuelve la transaccion a su estado original si algo falla
        public void Rollback()
        {
            _transaction?.Rollback();
            _connection.Close();
        }
    }
}
