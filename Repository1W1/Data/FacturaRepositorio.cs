using Microsoft.Data.SqlClient;
using RepositorioFacturacionProductos.Data.Utils;
using RepositorioFacturacionProductos.Domain;
using System;
using System.Collections.Generic;
using System.Data;
//using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace RepositorioFacturacionProductos.Data
{
    public class FacturaRepositorio : IFacturaRepositorio
    {
        private SqlConnection connection;

        public FacturaRepositorio(SqlConnection connection)
        {
            this.connection = connection;
        }

        public List<Factura> GetAll()
        {
            throw new NotImplementedException();
            //List<Factura> lstFacturas = new List<Factura>();

            //var dataTable = DataHelper.GetInstance().ExecuteSPQuery("");

            ////mapear. recorro la fila y cargo objetos en la lista
            //foreach (DataRow row in dataTable.Rows)//rows toda las filas de la dataTable
            //{
            //    Factura factura = new Factura();
            //    factura.Codigo = (int)row["id_factura"];
            //    factura.Fecha = (DateTime)row["fecha"];
            //    factura.FormaPago = new FormaPago();

            //    //factura.DetallleFactura = new DetalleFactura();


            //    lstFacturas.Add(factura);
            //}

            //return lstFacturas;

        }

        public Factura GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool Save(Factura factura)//aca se graba factura y el detalle
        {
            
            //primero necesito una conexion
            bool result = true;
            SqlConnection cnn = null;
            SqlTransaction tran = null;
            try
            {
                cnn = DataHelper.GetInstance().GetConnection();
                cnn.Open();
                tran = cnn.BeginTransaction(); // comienza la transaccion
                var cmd = new SqlCommand("SP_INSERTAR_FACTURA",cnn,tran);//con esa conexion, bajo esa transaccion, ejecuto el sp
                cmd.CommandType = CommandType.StoredProcedure;//si no le pongo storedProduce intrepta que es un query
                cmd.Parameters.AddWithValue("@cliente",factura.Cliente);
                cmd.Parameters.AddWithValue("@nombre_forma_pago", factura.FormaPago.Nombre);

                //parametro de salida para que el detalle pueda recuperar el id generado de la factura
                //es como las lineas que defininen parametros de entrada pero este define de salida
                SqlParameter parametroSql = new SqlParameter("id_factura",SqlDbType.Int);//sqldbtype por los tipos de dato que devuelve
                parametroSql.Direction = ParameterDirection.Output;//defino parametro de salida
                cmd.Parameters.Add(parametroSql);

                cmd.ExecuteNonQuery();//se usa cuando se modifican datos

                int IdFactura = (int)parametroSql.Value;
                int IdDetalleFactura = 1; //aca inicia a contar los detalles

                foreach (var detalleFactura in factura.DetalleFactura)
                {
                    var cmdDetallFactura = new SqlCommand("SP_INSERTAR_DETALLE_FACTURA", cnn, tran);
                    //usa la misma conexion que factura porque todavia no se cerro
                    cmd.CommandType=CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("id_detalle_facturas",IdDetalleFactura);
                    cmd.Parameters.AddWithValue("articulo", detalleFactura.Articulo.Codigo);//solo se manda el codigo no el objeto entero
                    cmd.Parameters.AddWithValue("cantidad", detalleFactura.Cantidad);
                    cmd.Parameters.AddWithValue("precio", detalleFactura.Precio);

                    cmd.ExecuteNonQuery(); //cada vez que se ejecuta guarda un detalle

                    IdDetalleFactura++;

                }


                tran.Commit();//guarda los cambios
            }
            catch (SqlException)
            {
                if (tran != null) // si la transaccion no anda hace rollback
                    tran.Rollback();
                result = false; // por si algo falla

            }
            finally//finally siempre se ejecuta
            {
                if (cnn != null && cnn.State == ConnectionState.Open)
                {
                    cnn.Close();
                }
            }


            return result;
        }
    }
}
