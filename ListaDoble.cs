using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista_Doble
{
    public class ListaDoble
    {
        // Puntero al inicio de la lista
        private NodoDoble cabeza;

        // Puntero al final de la lista (esencial para el recorrido hacia atrás)
        private NodoDoble cola;

        public ListaDoble()
        {
            cabeza = null;
            cola = null;
        }

        /// <summary>
        /// Inserta un nuevo nodo al final de la lista.
        /// </summary>
        /// <param name="dato">El valor entero a insertar.</param>
        public void InsertarFinal(int dato)
        {
            // 1. Crear el nuevo nodo
            NodoDoble nuevo = new NodoDoble(dato);

            // 2. Caso: Lista vacía
            if (cabeza == null)
            {
                cabeza = nuevo;
                cola = nuevo;
                return;
            }

            // 3. Caso: Lista no vacía (insertar al final)
            // El anterior del nuevo nodo es el nodo actual de la cola.
            nuevo.Anterior = cola;

            // El siguiente del nodo actual de la cola es el nuevo nodo.
            cola.Siguiente = nuevo;

            // El nuevo nodo se convierte en la nueva cola.
            cola = nuevo;
        }

        /// <summary>
        /// Recorre la lista de la Cabeza (Inicio) a la Cola (Fin).
        /// </summary>
        /// <returns>Una lista de strings con los datos de los nodos en orden.</returns>
        public List<string> RecorrerAdelante()
        {
            List<string> resultado = new List<string>();
            NodoDoble actual = cabeza;

            while (actual != null)
            {
                resultado.Add(actual.Dato.ToString());
                actual = actual.Siguiente;
            }

            if (resultado.Count == 0)
            {
                resultado.Add("La lista está vacía.");
            }

            return resultado;
        }

        /// <summary>
        /// Recorre la lista de la Cola (Fin) a la Cabeza (Inicio).
        /// </summary>
        /// <returns>Una lista de strings con los datos de los nodos en orden inverso.</returns>
        public List<string> RecorrerAtras()
        {
            List<string> resultado = new List<string>();
            NodoDoble actual = cola; // Empezamos desde la cola

            while (actual != null)
            {
                resultado.Add(actual.Dato.ToString());
                actual = actual.Anterior; // Nos movemos al nodo anterior
            }

            if (resultado.Count == 0)
            {
                resultado.Add("La lista está vacía.");
            }

            return resultado;
        }
    }
}
