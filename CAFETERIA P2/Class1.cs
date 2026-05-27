using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAFETERIA_P2
{
    internal class Bebida
    {
        //Atributos
        protected string Nombre;
        protected string Tamano;
        protected double Precio;

        //propiedades 
        public string nombre
        {
            get { return Nombre; }
            set { Nombre = value; }
        }

        public string tamano
        {
            get { return Tamano; }
            set { Tamano = value; }
        }

        public double precio
        {
            get { return Precio; }
            set
            {
                if (value > 0)
                {
                    Precio = value;
                }
                else
                {
                    Precio = -1;
                }
            }
        }


        //Constructor 
        public Bebida(string nombre, string tamano, double precio)
        {
            this.Nombre = nombre;
            this.Tamano = tamano;
            this.Precio = precio;
        }


        //constructor vacio
        public Bebida()
        {
            Nombre = "";
            Tamano = "";
            Precio = 0.00f;

        }



        //Metodo Preparar
        public virtual string Preparar()
        {
            return "Preparando un: " + Nombre + " de tamaño: " + Tamano;
        }

        /*Metodo AplicarDescuento

        public void AplicarDescuento(double porcentaje)
        {
            double descuento = Precio * (porcentaje / 100);
            Precio = Precio - descuento;

        }*/

        /*Metodo MostrarDescripcion
        public virtual string MostrarDescripcion()
        {
            return "Esto es un " + nombre + " de tamaño " + tamano + " con un costo de $" + precio;
        }*/
    }
}
