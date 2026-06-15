using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGL_TransAndinaCargo
{
    public class ListaClientes
    {
        private NodoCliente cabecera = null;
        private NodoCliente ultimo = null;

        // Insertar al final
        public void Insertar(Cliente valor)
        {
            NodoCliente nuevo = new NodoCliente();
            nuevo.Dato = valor;

            if (cabecera == null) // primera vez
            {
                cabecera = nuevo;
                cabecera.Siguiente = null;
                cabecera.Anterior = null;
                ultimo = cabecera;
            }
            else
            {
                ultimo.Siguiente = nuevo;
                nuevo.Siguiente = null;
                nuevo.Anterior = ultimo;
                ultimo = nuevo;
            }
        }

        // Buscar por código
        public NodoCliente Buscar(string codigo)
        {
            NodoCliente actual = cabecera;
            while (actual != null)
            {
                if (actual.Dato.codigo == codigo)
                    return actual;
                actual = actual.Siguiente;
            }
            return null;
        }

        // Eliminar por código
        public bool Eliminar(string codigo)
        {
            NodoCliente actual = cabecera;

            while (actual != null)
            {
                if (actual.Dato.codigo == codigo)
                {
                    // Caso 1: es el único nodo
                    if (actual == cabecera && actual == ultimo)
                    {
                        cabecera = null;
                        ultimo = null;
                    }
                    // Caso 2: es la cabecera
                    else if (actual == cabecera)
                    {
                        cabecera = actual.Siguiente;
                        cabecera.Anterior = null;
                    }
                    // Caso 3: es el último
                    else if (actual == ultimo)
                    {
                        ultimo = actual.Anterior;
                        ultimo.Siguiente = null;
                    }
                    // Caso 4: está en medio
                    else
                    {
                        actual.Anterior.Siguiente = actual.Siguiente;
                        actual.Siguiente.Anterior = actual.Anterior;
                    }
                    return true;
                }
                actual = actual.Siguiente;
            }
            return false; // no encontrado
        }

        // Recorrido hacia adelante (de cabecera a último)
        public List<string> ObtenerTodos()
        {
            List<string> resultado = new List<string>();
            NodoCliente actual = cabecera;
            while (actual != null)
            {
                resultado.Add(actual.Dato.ToString());
                actual = actual.Siguiente;
            }
            return resultado;
        }

        // Recorrido hacia atrás (de último a cabecera) — aprovecha el "doble"
        public List<string> ObtenerTodosInverso()
        {
            List<string> resultado = new List<string>();
            NodoCliente actual = ultimo;
            while (actual != null)
            {
                resultado.Add(actual.Dato.ToString());
                actual = actual.Anterior;
            }
            return resultado;
        }
    }
}
