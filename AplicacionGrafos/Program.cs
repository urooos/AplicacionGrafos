using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AplicacionGrafos
{
    class Grafo
    {
        private Dictionary<int, List<int>> listaAdyacencia;

        public Grafo()
        {
            listaAdyacencia = new Dictionary<int, List<int>>();
        }

        // Agregar un vértice (si no existe)
        public void AgregarVertice(int vertice)
        {
            if (!listaAdyacencia.ContainsKey(vertice))
            {
                listaAdyacencia[vertice] = new List<int>();
            }
        }

        // Agregar una arista no dirigida
        public void AgregarArista(int origen, int destino)
        {
            AgregarVertice(origen);
            AgregarVertice(destino);

            listaAdyacencia[origen].Add(destino);
            listaAdyacencia[destino].Add(origen); // Para grafo no dirigido
        }

        // Recorrido BFS (Búsqueda en Anchura)
        public void BFS(int inicio)
        {
            HashSet<int> visitados = new HashSet<int>();
            Queue<int> cola = new Queue<int>();

            visitados.Add(inicio);
            cola.Enqueue(inicio);

            Console.Write("Recorrido BFS: ");
            while (cola.Count > 0)
            {
                int vertice = cola.Dequeue();
                Console.Write(vertice + " ");

                foreach (int vecino in listaAdyacencia[vertice])
                {
                    if (!visitados.Contains(vecino))
                    {
                        visitados.Add(vecino);
                        cola.Enqueue(vecino);
                    }
                }
            }
            Console.WriteLine();
        }

        // Recorrido DFS (Búsqueda en Profundidad) - versión recursiva
        public void DFS(int inicio)
        {
            HashSet<int> visitados = new HashSet<int>();
            Console.Write("Recorrido DFS: ");
            DFSRecursivo(inicio, visitados);
            Console.WriteLine();
        }

        private void DFSRecursivo(int vertice, HashSet<int> visitados)
        {
            visitados.Add(vertice);
            Console.Write(vertice + " ");

            foreach (int vecino in listaAdyacencia[vertice])
            {
                if (!visitados.Contains(vecino))
                {
                    DFSRecursivo(vecino, visitados);
                }
            }
        }

        // Camino más corto usando BFS (devuelve la lista de vértices del camino)
        public List<int> CaminoMasCorto(int inicio, int destino)
        {
            if (!listaAdyacencia.ContainsKey(inicio) || !listaAdyacencia.ContainsKey(destino))
                return null;

            Dictionary<int, int> padre = new Dictionary<int, int>();
            HashSet<int> visitados = new HashSet<int>();
            Queue<int> cola = new Queue<int>();

            visitados.Add(inicio);
            cola.Enqueue(inicio);
            padre[inicio] = -1;

            while (cola.Count > 0)
            {
                int actual = cola.Dequeue();

                if (actual == destino)
                {
                    // Reconstruir el camino
                    List<int> camino = new List<int>();
                    int nodo = destino;
                    while (nodo != -1)
                    {
                        camino.Add(nodo);
                        nodo = padre[nodo];
                    }
                    camino.Reverse();
                    return camino;
                }

                foreach (int vecino in listaAdyacencia[actual])
                {
                    if (!visitados.Contains(vecino))
                    {
                        visitados.Add(vecino);
                        cola.Enqueue(vecino);
                        padre[vecino] = actual;
                    }
                }
            }

            return null; // No hay camino
        }

        // Mostrar el grafo
        public void MostrarGrafo()
        {
            Console.WriteLine("Representación del grafo (lista de adyacencia):");
            foreach (var par in listaAdyacencia)
            {
                Console.Write(par.Key + " -> ");
                Console.WriteLine(string.Join(" ", par.Value));
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Grafo grafo = new Grafo();

            // Ejemplo de grafo: ciudades conectadas
            grafo.AgregarArista(0, 1); // Madrid - Barcelona
            grafo.AgregarArista(0, 2); // Madrid - Sevilla
            grafo.AgregarArista(1, 3); // Barcelona - Valencia
            grafo.AgregarArista(2, 3); // Sevilla - Valencia
            grafo.AgregarArista(2, 4); // Sevilla - Málaga
            grafo.AgregarArista(3, 4); // Valencia - Málaga

            grafo.MostrarGrafo();

            Console.WriteLine("\nDesde vértice 0:");
            grafo.BFS(0);
            grafo.DFS(0);

            Console.WriteLine("\nCamino más corto de 0 a 4:");
            List<int> camino = grafo.CaminoMasCorto(0, 4);
            if (camino != null)
                Console.WriteLine(string.Join(" -> ", camino));
            else
                Console.WriteLine("No existe camino.");

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
