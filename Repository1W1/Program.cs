//// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using RepositorioFacturacionProductos.Domain;
using RepositorioFacturacionProductos.Services;

ProductoServicio oProductService = new ProductoServicio();

List<Articulo> lstProducts = oProductService.GetProducts(); //aca consumo el servicio

if(lstProducts.Count > 0)
{
    foreach(Articulo product in lstProducts)
    {
        Console.WriteLine(product);
    }

}
else
{
    Console.WriteLine("No hay productos");
}

//secuencia de pasos

//el servicio tenia un get products (llamar los productos)
//llamaba a la implementacion de interfaz repository 
//que hace un getall
//el getall esta en una interfaz que cuando se implementa
// va una lista que los mapea y los devuelve
//la lista los trae de la instancia del helper con el singleton