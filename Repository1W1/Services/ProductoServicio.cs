using RepositorioFacturacionProductos.Data;
using RepositorioFacturacionProductos.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RepositorioFacturacionProductos.Services
    //capa de servicios que llama al metodo que esta implementado la interfaz, implementa helper, DAO, ETC
    //el program lo consume
{
    public class ProductoServicio
    {
        private IArticuloRepositorio _repository;

        public ProductoServicio()
        {
            _repository = new ArticuloRepositorio();
        }

        public List<Articulo> GetProducts()
        {
            return _repository.GetAll();
        }
    }
}
