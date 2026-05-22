using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace MaquinaExpendedoraEjer._2
{

    internal class Producto
    {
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
