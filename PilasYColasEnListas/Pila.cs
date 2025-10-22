namespace Listas
{
    internal class Pila
    {

        private List<int> elementos = new List<int>();


        public void Apilar(int numero)
        {
            elementos.Add(numero);
        }


        public int Desapilar()
        {
            if (elementos.Count == 0)
            {
                Console.WriteLine("La pila está vacía.");
                return -1;
            }

            int ultimo = elementos[elementos.Count - 1];
            elementos.RemoveAt(elementos.Count - 1);
            return ultimo;
        }


        public int VerTope()
        {
            if (elementos.Count == 0)
            {
                Console.WriteLine("La pila está vacía.");
                return -1;
            }

            return elementos[elementos.Count - 1];
        }


        public void Mostrar()
        {
            Console.WriteLine("Contenido de la pila (de arriba a abajo):");

            for (int i = elementos.Count - 1; i >= 0; i--)
            {
                Console.WriteLine(elementos[i]);
            }
        }
    }
}

