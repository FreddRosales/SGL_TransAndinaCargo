using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGL_TransAndinaCargo
{
    public class DatosGlobales
    {
        public static ListaClientes listaClientes = new ListaClientes();
        public static Queue<Paquete> colaDespacho = new Queue<Paquete>();
        public static Stack<string> pilaHistorial = new Stack<string>();
        public static ArbolRutas catalogoRutas = new ArbolRutas();
        public static Grafo redRutas = new Grafo();
    }
}
