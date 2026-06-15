using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGL_TransAndinaCargo
{
    public class Conexion
    {
        public string Destino { get; set; }
        public double Distancia { get; set; } // distancia o costo

        public Conexion(string destino, double distancia)
        {
            Destino = destino;
            Distancia = distancia;
        }
    }
}
