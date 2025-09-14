using RepositorioFacturacionProductos.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepositorioFacturacionProductos.Data.Utils;

namespace RepositorioFacturacionProductos.Data
{
    public class ArticuloRepositorio : IArticuloRepositorio // CLASE CONCRETA
    {
        private SqlConnection _connection;
        private SqlTransaction _transaction;

        //recibe la conexion de unit of work
        public ArticuloRepositorio(SqlConnection connection)
        {
            _connection = connection;
        }

        //asigna la transaccion
        public void UseTransaction (SqlTransaction transaction)
        {
            _transaction = transaction;
        }

        //ADO PROVEE LOS METODOS PARA EL MANEJO DE SQL
        //LOS MEOTODOS no tienen implementacion, solo son los metodos enunciados

        //private DataHelper _dataHelper;
        public bool Delete(int id)
        {
            throw new NotImplementedException();
        }

        public List<Articulo> GetAll()//metod de la interfaz
        {
            List<Articulo> lstProducts = new List<Articulo>();
            //objeto de datos, se llama instance

            //conectar BD
            //traer registros
            //del data helper fijate la instacia y a partir de esa instancia ejecuta el metodo
            //devuelve una tabla
            //deposita el variable dataTable 
            var dataTable = DataHelper.GetInstance().ExecuteSPQuery("SP_RECUPERAR_PRESUPUESTOS");

            //mapear. recorro la fila y cargo objetos en la lista
            foreach (DataRow row in dataTable.Rows)//rows toda las filas de la dataTable
            {
                Articulo product = new Articulo();
                product.Codigo = (int)row["codigo"];
                product.Nombre = (string)row["n_producto"];
                product.precioUnitario = (double)row["stock"];

                lstProducts.Add(product);
            }

            return lstProducts;
        }

        public Articulo GetById(int id)
        {
            throw new NotImplementedException();
        }

        //la instancia se abre y luego se cierra
        public bool Save(Articulo producto)
        {
            throw new NotImplementedException();
            //bool result = true;
            //SqlConnection cnn = null;
            //SqlTransaction tran = null;
            //try
            //{
            //    cnn = DataHelper.GetInstance().GetConnection();
            //    cnn.Open();


            //    tran.Commit();//guarda los cambios
            //}
            //catch (SqlException)
            //{
            //    if(tran != null) // si la transaccion no anda hace rollback
            //        tran.Rollback();
            //    result = false; // por si algo falla

            //}
            //finally//finally siempre se ejecuta
            //{
            //    if (cnn != null && cnn.State == ConnectionState.Open)
            //    {
            //        cnn.Close();
            //    }
            //}


            //return result;
        }


        List<Articulo> IArticuloRepositorio.GetAll()
        {
            throw new NotImplementedException();
        }

        Articulo IArticuloRepositorio.GetById(int id)
        {
            throw new NotImplementedException();
        }
    }
}
