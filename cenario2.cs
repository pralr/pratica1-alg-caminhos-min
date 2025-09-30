using System;
using System.Collections.Generic;
using System.IO;

class BellmanFord
{
    static void Main()
    {
        string caminhoArq = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\referencias\graph2.txt");
        string[] linhas = File.ReadAllLines(caminhoArq);

        string[] cabecalho = linhas[0].Split('\t', ' ');
        int numVertices = int.Parse(cabecalho[0]);
        int numArestas = int.Parse(cabecalho[1]);

        List<(int u, int v, int w)> arestas = new List<(int, int, int)>();

        for (int i = 1; i <= numArestas; i++)
        {
            string[] partes = linhas[i].Split('\t', ' ');
            int u = int.Parse(partes[0]);
            int v = int.Parse(partes[1]);
            int w = int.Parse(partes[2]);
            arestas.Add((u, v, w));
        }

        int[] dist = new int[numVertices];
        int[] anterior = new int[numVertices];


        for (int i = 0; i < numVertices; i++)
        {
            dist[i] = int.MaxValue;
            anterior[i] = -1;
        }

        dist[0] = 0;

        for (int k = 0; k < numVertices - 1; k++)
        {
            foreach (var (u, v, w) in arestas)
            {
                if (dist[u] != int.MaxValue && dist[v] > dist[u] + w)
                {
                    dist[v] = dist[u] + w;
                    anterior[v] = u;
                }
            }
        }

        int destino = 6;
        List<int> caminho = new List<int>();
        int atual = destino;
        while (atual != -1)
        {
            caminho.Insert(0, atual);
            atual = anterior[atual];
        }

        Console.WriteLine("Caminho mínimo do vértice 0 até o vértice 6:");
        Console.WriteLine(string.Join(" -> ", caminho));

        Console.WriteLine($"Custo total: {dist[destino]}");
    }
}
