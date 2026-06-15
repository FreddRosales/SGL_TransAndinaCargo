using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGL_TransAndinaCargo
{
    public class NodoRuta
    {
        public string Codigo { get; set; }
        public string Origen { get; set; }
        public string Destino { get; set; }
        public string TipoCosto { get; set; }
        public string Precio { get; set; }
        public NodoRuta Izquierda { get; set; }
        public NodoRuta Derecha { get; set; }

        public NodoRuta(string codigo, string origen, string destino, string tipoCosto,string precio)
        {
            Codigo = codigo;
            Origen = origen;
            Destino = destino;
            TipoCosto = tipoCosto;
            Precio = precio;
            Izquierda = null;
            Derecha = null;
        }
    }
}
