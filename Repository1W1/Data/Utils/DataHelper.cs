using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

//using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;


namespace RepositorioFacturacionProductos.Data.Utils
{
    //en esta clase se hace el PATRON SINGLETON
    //tiene que tener la cadena de conexion
    //la cadena de conexion es un atributo privado
    //click derecho sobre RepositorioFacturacionProductos (solucion) -> 
    //propiedades del proyecto -> recursos -> crear o abrir recursos -> + agrega recurso ->
    //StrConnection+pego cadena de conexion (GUARDAR CADENA EN RECURSO)

    public class DataHelper// PATRON SINGLETON
    {   
        //antes de tener un conexion tengo que tener una variable o atr4ibuto static, una instancia SINGLETON
        private static DataHelper? _instance;
        //como no estoy usando el framework de .net tengo que instalar el paquete de sql client
        private SqlConnection _connection;
        //private SqlCommand _command;


        private DataHelper()//CONSTRUCTOR PRIVADO  --PATRON SINGLETON--
        //Properties. Ese archivo es un archivo de recursos donde podés guardar:cadenas de texto
        //(se crea en carpeta properties del proyecto)
        //Visual Studio genera automáticamente una clase estática llamada Resources
        //Esa clase te permite acceder a esos recursos como si fueran propiedades estáticas de C#.
        //Resumen: properties guarda la cadena, resource nos permite acceder a esa cadena(recurso)
        {
            _connection = new SqlConnection(Properties.Resources.StrConnection);
        }

        //METODO PUBLICO -- SINGLETON --
        //me tiene que devolver la instancia, si devuelve null es porque todavia no la instanciamos
        //instanciamos con new
        //si la instancia esta la devuelve, sino la crea, solamente lo hace una vez

        public static DataHelper GetInstance()
        {
            if (_instance == null)
            {
                _instance = new DataHelper();
            }
            return _instance;
        }

        //METODO PARA EJECUTAR UN SP

        public DataTable ExecuteSPQuery(string sp)//puedo sobrecargar este metodo y mandarle parametros aparte del SP
        {
            DataTable dataTable = new DataTable();
            //trata de controlar errores en tiempo de ejecucion de tipo SQL
            try
            {
                //lo que puede fallar
                _connection.Open();

                var cmd = new SqlCommand(sp,_connection); //ejecuta el SP con nuestra conexion
                cmd.CommandType = CommandType.StoredProcedure; //el tipo de comando que le estoy mandando SP
                dataTable.Load(cmd.ExecuteReader());
                _connection.Close();
            }
            catch (SqlException)
            {
                //gestionar el error 
                dataTable=null;
            }
            
            return dataTable;
        }

        ///METODO PARA EJECUTAR UN SOLO STORE PROCEDURE
        public int ExecuteSPDML(string sp, List<ParametrosSQL>? parametros)//PARAMETROS SQL VIENE DE MI CLASEE
        {
            int rows;
            try
            {
                _connection.Open();
                var cmd = new SqlCommand(sp, _connection);
                cmd.CommandType = CommandType.StoredProcedure;
                if (parametros != null)
                {
                    foreach (var param in parametros)
                        cmd.Parameters.AddWithValue(param.Nombre, param.Valor);
                }
                rows = cmd.ExecuteNonQuery();
                _connection.Close();

            }
            catch (SqlException)
            {
                rows = 0;
            }
            return rows;

        }

        //pasa una lista de parametros para uno y otra lista para otro cuando se 
        //el objeto presupuesto lo tiene el repositorio que debe llamar varias veces a ejecutar el procedimiento con los parametros
        //FALTA QUE SE EJECUTEN LOS SP EN LA MISMA TRANSACCION
        //este metodo ejecute un sp asociado a una transaccion
        //abre la conexion pero la transaccion ya viene desde a fuera
        //temgo que pedirla  la transaccion la conexion

        //SIRVE PARA EJECUTAR VARIOS SP
        public int ExecuteSPDMLTransact(string sp, List<SqlParameter>? parametros, SqlTransaction transaction)//SQLPARAMETER VIENE DE ADO.NET
        {
            int rows;
            try
            {
                _connection.Open();
                var cmd = new SqlCommand(sp, _connection);
                cmd.CommandType = CommandType.StoredProcedure;
                if (parametros != null)
                {
                    foreach (var param in parametros)
                        cmd.Parameters.AddWithValue(param.ParameterName, param.Value);
                }
                rows = cmd.ExecuteNonQuery();
                _connection.Close();

            }
            catch (SqlException)
            {
                rows = 0;
            }
            return rows;
        }

        //la conexion es privada para accederla
        //no se puede usar get set porque se rompe el singleton
        // por lo que se tiene que hacer un
        //metodo publico para accederla
        //siempre va a ser una sola conexion porque
        //respeta el singleton
        public SqlConnection GetConnection()
        {
            return _connection;
        } 








    }
}
