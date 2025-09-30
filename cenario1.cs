using System;
using System.IO;

class FloydWarshall
{
    static void Main()
    {
        string caminhoArq = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\referencias\graph1.txt");
        string[] linhas = File.ReadAllLines(caminhoArq);

        string[] primeiraLinha = linhas[0].Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        int numVertices = int.Parse(primeiraLinha[0]);
        int numArestas = int.Parse(primeiraLinha[1]);

        int[,] dist = new int[numVertices + 1, numVertices + 1];
        int[,] R = new int[numVertices + 1, numVertices + 1];
        const int INF = 999999;

        for (int i = 1; i <= numVertices; i++)
        {
            for (int j = 1; j <= numVertices; j++)
            {
                if (i == j) dist[i, j] = 0;
                else dist[i, j] = INF;

                R[i, j] = j; 
            }
        }


        for (int i = 1; i <= numArestas; i++)
        {
            string[] partes = linhas[i].Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            int u = int.Parse(partes[0]);
            int v = int.Parse(partes[1]);
            int custo = int.Parse(partes[2]);

            dist[u, v] = custo;
            dist[v, u] = custo;
        }

        for (int k = 1; k <= numVertices; k++)
        {
            for (int i = 1; i <= numVertices; i++)
            {
                for (int j = 1; j <= numVertices; j++)
                {
                    if (dist[i, k] + dist[k, j] < dist[i, j])
                    {
                        dist[i, j] = dist[i, k] + dist[k, j];
                        R[i, j] = R[i, k]; 
                    }
                }
            }
        }

        int central = -1;
        int menorSoma = INF;

        for (int i = 1; i <= numVertices; i++)
        {
            int soma = 0;
            for (int j = 1; j <= numVertices; j++)
            {
                soma += dist[i, j];
            }

            if (soma < menorSoma)
            {
                menorSoma = soma;
                central = i;
            }
        }

        Console.WriteLine($"Estação central: {central}");
        Console.WriteLine("Vetor de distâncias a partir da estação central:");

        for (int j = 1; j <= numVertices; j++)
        {
            Console.Write(dist[central, j] + " ");
        }
        Console.WriteLine();

        int maxDist = -1;
        int verticeMaisDistante = -1;
        for (int j = 1; j <= numVertices; j++)
        {
            if (dist[central, j] > maxDist && dist[central, j] < INF)
            {
                maxDist = dist[central, j];
                verticeMaisDistante = j;
            }
        }
        Console.WriteLine($"Mais distante: vértice {verticeMaisDistante} com distância {maxDist}");
        Console.WriteLine("\nMatriz de distâncias mínimas:");
        for (int i = 1; i <= numVertices; i++)
        {
            for (int j = 1; j <= numVertices; j++)
            {
                Console.Write(dist[i, j].ToString().PadLeft(4));
            }
            Console.WriteLine();
        }
    }
}
