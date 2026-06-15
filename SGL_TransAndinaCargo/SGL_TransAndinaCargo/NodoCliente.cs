using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGL_TransAndinaCargo
{
    public class NodoCliente
    {
        public Cliente Dato;
        public NodoCliente Siguiente { get; set; }
        public NodoCliente Anterior { get; set; }
    }
}
