using Busqueda;

class Program
{
    static void Main(string[] args)
    {
        grafo g = new grafo(4);
        g.AddEdge(0, 1);
        g.AddEdge(0, 2);
        g.AddEdge(1, 2);
        g.AddEdge(2, 0);
        g.AddEdge(2, 3);
        g.AddEdge(3, 3);
        Console.WriteLine("================RECORRIDO DFS=================");
        Console.Write("Ingrese el vértice inicial(0 - 3): ");
        int inicio=Convert.ToInt32(Console.ReadLine());
        Console.Write("\nRecorrido DFS: ");
        g.DFS(inicio);
        Console.WriteLine("\n\nRecorrido finalizado. ");
        Console.ReadKey();
    }
}
