using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAFETERIA_P2
{
    internal class BebidaCaliente:Bebida
    {
        private int Temperatura;

        public int temperatura
        {
            get {  return Temperatura; }
            set { Temperatura = value; }
        }

        //Constructor parametrizado
        public BebidaCaliente(string nombre, string tamano, double precio, int temperatura):base(nombre,tamano,precio)
        {
            Temperatura=temperatura;
        }


        public override string Preparar()
        {
            return "Estamos preparando un: " + Nombre + " caliente " + " de tamaño " + Tamano + " precio: $" + precio +  " temperatura: " + Temperatura + " centigrados ";
            
        }

    }
}
