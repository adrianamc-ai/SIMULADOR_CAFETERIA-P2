using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAFETERIA_P2
{
    internal class BebidaFria:Bebida
    {
        private int CantidadHielo;

        public int cantidadHielo
        {
            get { return CantidadHielo; }
            set { CantidadHielo = value; }
        }


        //Constructor parametrizado

        public BebidaFria(string nombre, string tamano, double precio, int cantidadHielo) : base(nombre, tamano, precio)
        {
            CantidadHielo = cantidadHielo;
        }

        public override string Preparar()
        {
            return "Estamos preparando un: " + Nombre + " Helado " + " de tamaño " + Tamano + " Precio: $ " + precio +  " temperatura: " + CantidadHielo + " centigrados";
            
        }


    }
}
