using RepositorioFacturacionProductos.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositorioFacturacionProductos.Data
{
    public interface IArticuloRepositorio // INTERFAZ CLASE ABSTRACTA
    {
        //se interpreta que la interfaz es abstracta y publica no hace falta poner nada

        //creo metodos
        List<Articulo> GetAll(); // select toda la lista de productos

        Articulo GetById(int id); //select por id

        bool Save(Articulo articulo); //actualizar o insertar

        bool Delete(int id); //borra 
    }
}
