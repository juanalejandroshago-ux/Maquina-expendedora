

namespace MaquinaExpendedoraEjer._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] nombres = { "Coca Cola", "Sabritas", "Refrescos", "Agua" };
            double[] precios = { 18, 15, 20, 12 };
            int[] existencias = { 10, 8, 5, 12 };
            Producto[] productos = new Producto[4];
            // Crear productos
            for (int i = 0; i < productos.Length; i++)
            {
                productos[i] = new Producto(nombres[i], precios[i], existencias[i]);
            }
            int opcion = 0;
            while (opcion != 4)
            {
                Console.WriteLine("Menu");
                Console.WriteLine("1. lista de productos");
                Console.WriteLine("2. Comprar producto");
                Console.WriteLine("3. Ingresar productos");
                Console.WriteLine("4.Terminar operacion");
                Console.Write("Seleccione una opcion: ");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Existencias\n");
                        for (int i = 0; i < productos.Length; i++)
                        {
                            Console.WriteLine((i + 1) + ".");
                            productos[i].MostrarProducto();
                        }
                        break;
                    case 2:
                        Console.Write("Seleccione producto (1-4): ");
                        int productoCompra = int.Parse(Console.ReadLine());
                        Console.Write("Cantidad a comprar: ");
                        int cantidadCompra = int.Parse(Console.ReadLine());
                        productos[productoCompra - 1].Comprar(cantidadCompra);
                        Console.WriteLine();
                        break;
                    case 3:
                        Console.Write("Seleccione producto (1-4): ");
                        int productoStock = int.Parse(Console.ReadLine());
                        Console.Write("Cantidad a agregar al stock: ");
                        int cantidadStock = int.Parse(Console.ReadLine());
                        productos[productoStock - 1].Ingreso(cantidadStock);
                        Console.WriteLine();
                        break;
                    case 4:
                        Console.WriteLine("terminado");
                        break;
                }
            }
        }
    }
}

