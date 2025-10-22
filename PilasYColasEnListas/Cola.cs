using System;
using System.Collections.Generic;
using System;
using System.Collections.Generic;

namespace Listas
{
    internal class Cola
    {
        private List<int> elementos = new List<int>();

           public void Encolar(int numero)
        {
            elementos.Add(numero);
        }

        public int Desencolar()
        {
            if (elementos.Count == 0)
            {
                Console.WriteLine("La cola está vacía.");
                return -1;
            }

            int primero = elementos[0];
            elementos.RemoveAt(0);
            return primero;
        }

        public int VerPrimero()
        {
            if (elementos.Count == 0)
            {
                Console.WriteLine("La cola está vacía.");
                return -1;
            }

            return elementos[0];
        }

        public void Mostrar()
        {
            Console.WriteLine("Contenido de la cola (de primero a último):");

            foreach (int n in elementos)
            {
                Console.WriteLine(n);
            }
        }
    }
}

