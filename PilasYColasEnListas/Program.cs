namespace Listas
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Pila pila = new Pila();

            pila.Apilar(10);
            pila.Apilar(20);
            pila.Apilar(30);

            pila.Mostrar();

            Console.WriteLine($"\nElemento desapilado: {pila.Desapilar()}");

            Console.WriteLine($"Elemento en el tope: {pila.VerTope()}");


            pila.Mostrar();

            Cola cola = new Cola();

            cola.Encolar(1);
            cola.Encolar(2);
            cola.Encolar(3);

            cola.Mostrar();

            Console.WriteLine($"\nElemento desencolado: {cola.Desencolar()}");

            Console.WriteLine($"Primer elemento en la cola: {cola.VerPrimero()}");


            cola.Mostrar();
        }
    }
}
