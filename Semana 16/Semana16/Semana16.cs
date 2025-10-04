using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Practica04
{
    internal class Program
    {
        class Grafo
        {
            private readonly Dictionary<string, List<(string destino, int costo)>> conexiones = new();
            private readonly HashSet<string> nodos = new();

            public void AgregarConexion(string origen, string destino, int costo)
            {
                if (!conexiones.ContainsKey(origen))
                    conexiones[origen] = new List<(string, int)>();

                conexiones[origen].Add((destino, costo));
                nodos.Add(origen);
                nodos.Add(destino);
            }

            private IEnumerable<(string destino, int costo)> Vecinos(string nodo)
            {
                return conexiones.TryGetValue(nodo, out var lista) ? lista : Array.Empty<(string, int)>();
            }

            public (int costo, List<string> ruta) Dijkstra(string inicio, string fin)
            {
                var distancias = nodos.ToDictionary(n => n, _ => int.MaxValue);
                var anteriores = new Dictionary<string, string>();
                var procesados = new HashSet<string>();

                distancias[inicio] = 0;

                while (procesados.Count < nodos.Count)
                {
                    string actual = distancias
                        .Where(x => !procesados.Contains(x.Key) && x.Value != int.MaxValue)
                        .OrderBy(x => x.Value)
                        .Select(x => x.Key)
                        .FirstOrDefault();

                    if (actual == null) break;
                    if (actual == fin) break;

                    procesados.Add(actual);

                    foreach (var (vecino, peso) in Vecinos(actual))
                    {
                        int nuevo = distancias[actual] + peso;
                        if (nuevo < distancias[vecino])
                        {
                            distancias[vecino] = nuevo;
                            anteriores[vecino] = actual;
                        }
                    }
                }

                if (distancias[fin] == int.MaxValue)
                    return (int.MaxValue, new List<string>());

                var ruta = new List<string>();
                string actualNodo = fin;

                while (actualNodo != inicio)
                {
                    ruta.Insert(0, actualNodo);
                    actualNodo = anteriores[actualNodo];
                }

                ruta.Insert(0, inicio);
                return (distancias[fin], ruta);
            }
        }

        class Nodo
        {
            public string Valor;
            public Nodo Izq, Der;
            public Nodo(string v) => Valor = v;
        }

        class Arbol
        {
            public Nodo Raiz;

            public void Insertar(string valor)
            {
                Raiz = InsertarRec(Raiz, valor);
            }

            private Nodo InsertarRec(Nodo nodo, string valor)
            {
                if (nodo == null)
                    return new Nodo(valor);

                if (string.Compare(valor, nodo.Valor, StringComparison.Ordinal) < 0)
                    nodo.Izq = InsertarRec(nodo.Izq, valor);
                else
                    nodo.Der = InsertarRec(nodo.Der, valor);

                return nodo;
            }

            public void InOrden(Nodo nodo)
            {
                if (nodo == null) return;
                InOrden(nodo.Izq);
                Console.Write($"{nodo.Valor} ");
                InOrden(nodo.Der);
            }
        }

        class Asistente
        {
            public string Sugerir(string consulta)
            {
                consulta = consulta.ToLower();
                if (consulta.Contains("vuelo") || consulta.Contains("ruta"))
                    return "Use el algoritmo de Dijkstra para calcular la ruta más corta.";
                if (consulta.Contains("árbol") || consulta.Contains("jerarqu"))
                    return "Use un árbol binario para representar jerarquías de datos.";
                return "Analice el problema y escoja la estructura más eficiente.";
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=== Práctica 04: Árboles y Grafos ===\n");

            var grafo = new Grafo();
            grafo.AgregarConexion("UIO", "GYE", 60);
            grafo.AgregarConexion("UIO", "CUE", 80);
            grafo.AgregarConexion("UIO", "MEC", 55);
            grafo.AgregarConexion("GYE", "CUE", 40);
            grafo.AgregarConexion("MEC", "LOH", 30);
            grafo.AgregarConexion("CUE", "LOH", 45);
            grafo.AgregarConexion("LOH", "SCY", 90);

            string origen = "UIO";
            string destino = "SCY";

            var tiempo = Stopwatch.StartNew();
            var (costo, ruta) = grafo.Dijkstra(origen, destino);
            tiempo.Stop();

            if (costo == int.MaxValue)
            {
                Console.WriteLine($"No existe una ruta disponible entre {origen} y {destino}.\n");
            }
            else
            {
                Console.WriteLine("Ruta más económica encontrada:");
                Console.WriteLine($"Trayecto: {string.Join(" -> ", ruta)}");
                Console.WriteLine($"Costo total: ${costo}");
                Console.WriteLine($"Tiempo de ejecución: {tiempo.ElapsedMilliseconds} ms\n");
            }

            var arbol = new Arbol();
            string[] valores = { "M", "C", "T", "A", "F", "P", "Z" };

            foreach (var v in valores)
                arbol.Insertar(v);

            Console.WriteLine("Recorrido InOrden del Árbol Binario:");
            arbol.InOrden(arbol.Raiz);
            Console.WriteLine("\n");

            var asistente = new Asistente();
            Console.WriteLine("Sugerencia del asistente:");
            Console.WriteLine(asistente.Sugerir("Encontrar la ruta más corta de vuelos entre ciudades."));
            Console.WriteLine("\nPrograma finalizado correctamente.");
        }
    }
}