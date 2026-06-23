using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;

namespace Busqueda
{
    internal class grafo
    {
        private int V;
        private List<int>[] adj;
        public grafo(int v)
        {
            V = v;
            adj = new List<int>[V];
            for (int i=0; i<V; i++)
            {
                adj[i] = new List<int>();
            }
        }
        public void AddEdge(int v, int w)
        {
            adj [v].Add(w);
        }
        private void DFSUtil(int v, bool[] visitado)
        {
            visitado[v] = true;
            Console.Write(v + " ");
            foreach (int vecino in adj[v])
            {
                if (!visitado[vecino])
                {
                    DFSUtil(vecino, visitado);
                }
            }
        }
        public void DFS(int verticeinicio)
        {
            bool[] visitado = new bool[V];
            DFSUtil (verticeinicio, visitado);
        }
    }
}
