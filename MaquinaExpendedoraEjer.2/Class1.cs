using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace MaquinaExpendedoraEjer._2
{

    internal class Producto
    {
        // use string para el nombre del producto ya que es cadena, double para el precio porque se van a necesitar hacer operaciones matematicas
        // y int para la cantidad en inventario ya que son cantidades enteras
        //para el encapsulamiento se usan atributos privados para proteger los datos y metodos publicos para acceder a ellos como el inventario 
        //y asi modificar o solo leer los valores.
        // Atributos
        private string nombre;
        private double precio;
        private int inventario;
        // Constructor
        public Producto(string nombre, double precio, int cantidad)
        {
            this.nombre = nombre;
            this.precio = precio;
            this.inventario = cantidad;
        }
        //vender
        public void Comprar(int cantidad)
        {
            if (cantidad <= inventario)
            {
                double venta = 0;
                Console.WriteLine("Productos vendidos: " + nombre + " Cantidad: " + cantidad);
                venta = precio * cantidad;
                Console.WriteLine($"Total de la venta:" + venta);
                inventario -= cantidad;
            }
            else
            {
                Console.WriteLine("Producto insufuciente:" + nombre);
            }
        }
        public void Ingreso(int cantidad)
        {
            inventario += cantidad;
            Console.WriteLine("Productos ingresados: " + nombre + " Cantidad: " + cantidad);
        }
        public void MostrarProducto()
        {
            Console.WriteLine("Producto: " + nombre);
            Console.WriteLine("Precio: $" + precio);
            Console.WriteLine("Existencia: " + inventario);
        }
    }
}
