using System.Text.RegularExpressions;

namespace CAFETERIA_P2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            //lista generica basada en superclase 

            List<Bebida> pedido = new List<Bebida>();
            pedido.Add(new BebidaCaliente(    "Café Americano",        "Grande",     45,     90));
            pedido.Add(new BebidaFria(       "Frappé de Capuchino",   "Mediano",     60,      5));
            pedido.Add(new BebidaCaliente(   "Chocolate",              "Mediano",     50,     60));
            pedido.Add(new BebidaFria(           "Té de limón",        "Grande",     35,     10));
            pedido.Add(new BebidaCaliente(     "Atole de Fresa",       "Chico",      55,     92));
            // pedido        tipo                  nombre               tamaño      precio    temp         

            Console.WriteLine("----------------------------------------- TICKET DE COMPRA -------------------------------------------------\n");

            foreach (Bebida bebida in pedido)
            {
                Console.WriteLine("\n");
                Console.WriteLine(bebida.Preparar());//polimorfismo


                //Regla de Negocio(Advertencia de Temperatura):
                if (bebida is BebidaCaliente bebidaCaliente)
                {
                    if (bebidaCaliente.temperatura > 88)
                    {
                        Console.WriteLine(" [!] ADVERTENCIA: ¡Cuidado, bebida muy caliente!");
                    }
                }

            }

            double costoTotal = 0;
            foreach (Bebida bebida in pedido)
            {
                costoTotal = costoTotal + bebida.precio;
            }

            
            Console.WriteLine("------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("\n Total a pagar: $" + costoTotal);




            /*Bebida 1
            Console.Write("Ingresa la Bebida 1: ");
            string nombre1 = Console.ReadLine();

            Console.Write("Ingresa el tamaño: ");
            string tamano1 = Console.ReadLine();

            Console.Write("Ingresa el precio: ");
            double precio1 = Convert.ToDouble(Console.ReadLine());

            Bebida bebida1 = new Bebida(nombre1, tamano1, precio1);

            //Bebida 2
            Console.Write("Ingresa la Bebida 2: ");
            string nombre2 = Console.ReadLine();

            Console.Write("Ingresa el tamaño: ");
            string tamano2 = Console.ReadLine();

            Console.Write("Ingresa el precio: ");
            double precio2 = Convert.ToDouble(Console.ReadLine());

            Bebida bebida2 = new Bebida(nombre2, tamano2, precio2);

            //Bebida 3
            Console.Write("Ingresa la Bebida 3: ");
            string nombre3 = Console.ReadLine();

            Console.Write("Ingresa el tamaño: ");
            string tamano3 = Console.ReadLine();

            Console.Write("Ingresa el precio: ");
            double precio3 = Convert.ToDouble(Console.ReadLine());

            Bebida bebida3 = new Bebida(nombre3, tamano3, precio3);

            Console.WriteLine("Aplicando un 15% de descuento a la Bebida 1 \n");
            bebida1.AplicarDescuento(15);

            Console.WriteLine("Resumen del Pedido\n");

            // bebida 1
            bebida1.Preparar();
            bebida1.MostrarDescripcion();

            //bebida 2
            bebida2.Preparar();
            bebida2.MostrarDescripcion();

            //bebida 3
            bebida3.Preparar();
            bebida3.MostrarDescripcion();
            */

        }
    }
}
