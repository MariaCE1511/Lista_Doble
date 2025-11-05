using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista_Doble
{
    // Define la estructura de un nodo para la lista doblemente enlazada.
    public class NodoDoble
    {
        // Dato almacenado en el nodo (usamos int para simplificar)
        public int Dato { get; set; }

        // Referencia al siguiente nodo en la lista
        public NodoDoble Siguiente { get; set; }

        // Referencia al nodo anterior en la lista
        public NodoDoble Anterior { get; set; }

        // Constructor que inicializa el nodo con un valor y establece las referencias a null.
        public NodoDoble(int dato)
        {
            Dato = dato;
            Siguiente = null;
            Anterior = null;
        }
    }
}
