using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGL_TransAndinaCargo
{
    public class Grafo
    {
        public Dictionary<string, List<Conexion>> Ciudades { get; set; }

        public Grafo()
        {
            Ciudades = new Dictionary<string, List<Conexion>>();
        }

        public bool AgregarCiudad(string nombre)
        {
            if (Ciudades.ContainsKey(nombre))
                return false;

            Ciudades[nombre] = new List<Conexion>();
            return true;
        }

        public bool AgregarConexion(string origen, string destino, double distancia)
        {
            if (!Ciudades.ContainsKey(origen) || !Ciudades.ContainsKey(destino))
                return false;

            Ciudades[origen].Add(new Conexion(destino, distancia));
            Ciudades[destino].Add(new Conexion(origen, distancia));

            return true;
        }

        public List<string> BFS(string inicio)
        {
            List<string> resultado = new List<string>();
            if (!Ciudades.ContainsKey(inicio)) return resultado;

            HashSet<string> visitados = new HashSet<string>();
            Queue<string> cola = new Queue<string>();

            cola.Enqueue(inicio);
            visitados.Add(inicio);

            while (cola.Count > 0)
            {
                string actual = cola.Dequeue();
                resultado.Add(actual);

                foreach (Conexion conexion in Ciudades[actual])
                {
                    if (!visitados.Contains(conexion.Destino))
                    {
                        visitados.Add(conexion.Destino);
                        cola.Enqueue(conexion.Destino);
                    }
                }
            }

            return resultado;
        }

        public List<string> DFS(string inicio)
        {
            List<string> resultado = new List<string>();
            HashSet<string> visitados = new HashSet<string>();

            if (Ciudades.ContainsKey(inicio))
                DFSRecursivo(inicio, visitados, resultado);

            return resultado;
        }

        private void DFSRecursivo(string actual, HashSet<string> visitados, List<string> resultado)
        {
            visitados.Add(actual);
            resultado.Add(actual);

            foreach (Conexion conexion in Ciudades[actual])
            {
                if (!visitados.Contains(conexion.Destino))
                {
                    DFSRecursivo(conexion.Destino, visitados, resultado);
                }
            }
        }

        public (List<string> ruta, double distanciaTotal) RutaMasCorta(string origen, string destino)
        {
            if (!Ciudades.ContainsKey(origen) || !Ciudades.ContainsKey(destino))
                return (new List<string>(), -1);

            Dictionary<string, double> distancias = new Dictionary<string, double>();
            Dictionary<string, string> anteriores = new Dictionary<string, string>();
            HashSet<string> noVisitados = new HashSet<string>();

            foreach (string ciudad in Ciudades.Keys)
            {
                distancias[ciudad] = double.MaxValue;
                noVisitados.Add(ciudad);
            }
            distancias[origen] = 0;

            while (noVisitados.Count > 0)
            {
                string actual = null;
                double menorDistancia = double.MaxValue;

                foreach (string ciudad in noVisitados)
                {
                    if (distancias[ciudad] < menorDistancia)
                    {
                        menorDistancia = distancias[ciudad];
                        actual = ciudad;
                    }
                }

                if (actual == null) break;
                if (actual == destino) break;

                noVisitados.Remove(actual);

                foreach (Conexion conexion in Ciudades[actual])
                {
                    double nuevaDistancia = distancias[actual] + conexion.Distancia;
                    if (nuevaDistancia < distancias[conexion.Destino])
                    {
                        distancias[conexion.Destino] = nuevaDistancia;
                        anteriores[conexion.Destino] = actual;
                    }
                }
            }

            if (distancias[destino] == double.MaxValue)
                return (new List<string>(), -1);

            List<string> ruta = new List<string>();
            string paso = destino;

            while (paso != origen)
            {
                ruta.Insert(0, paso);
                paso = anteriores[paso];
            }
            ruta.Insert(0, origen);

            return (ruta, distancias[destino]);
        }
    }
}
