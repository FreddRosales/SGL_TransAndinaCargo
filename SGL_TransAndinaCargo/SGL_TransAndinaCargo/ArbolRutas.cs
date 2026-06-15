using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SGL_TransAndinaCargo
{
    public class ArbolRutas
    {
        public NodoRuta Raiz { get; set; }

        public ArbolRutas()
        {
            Raiz = null;
        }

        // Agregar (BST ordenado por Codigo)
        public NodoRuta Agregar(NodoRuta arbol, NodoRuta nuevo)
        {
            if (arbol == null)
            {
                return nuevo;
            }
            else if (string.Compare(nuevo.Codigo, arbol.Codigo) < 0)
            {
                arbol.Izquierda = Agregar(arbol.Izquierda, nuevo);
            }
            else if (string.Compare(nuevo.Codigo, arbol.Codigo) > 0)
            {
                arbol.Derecha = Agregar(arbol.Derecha, nuevo);
            }
            return arbol;
        }

        // Buscar por Codigo
        public NodoRuta Buscar(NodoRuta arbol, string codigo)
        {
            if (arbol == null) return null;

            if (string.Compare(codigo, arbol.Codigo) < 0)
                return Buscar(arbol.Izquierda, codigo);
            else if (string.Compare(codigo, arbol.Codigo) > 0)
                return Buscar(arbol.Derecha, codigo);
            else
                return arbol;
        }

        // Eliminar por Codigo
        public NodoRuta Eliminar(NodoRuta arbol, string codigo)
        {
            if (arbol == null) return null;

            if (string.Compare(codigo, arbol.Codigo) < 0)
            {
                arbol.Izquierda = Eliminar(arbol.Izquierda, codigo);
            }
            else if (string.Compare(codigo, arbol.Codigo) > 0)
            {
                arbol.Derecha = Eliminar(arbol.Derecha, codigo);
            }
            else
            {
                if (arbol.Izquierda == null)
                    return arbol.Derecha;
                if (arbol.Derecha == null)
                    return arbol.Izquierda;

                // Nodo con dos hijos: buscar el menor de la derecha
                NodoRuta temp = Minimo(arbol.Derecha);
                arbol.Codigo = temp.Codigo;
                arbol.Origen = temp.Origen;
                arbol.Destino = temp.Destino;
                arbol.TipoCosto = temp.TipoCosto;
                arbol.Precio = temp.Precio;

                arbol.Derecha = Eliminar(arbol.Derecha, temp.Codigo);
            }
            return arbol;
        }

        private NodoRuta Minimo(NodoRuta arbol)
        {
            while (arbol.Izquierda != null)
                arbol = arbol.Izquierda;
            return arbol;
        }

        // VerArbol: recorrido visual (Derecha, raíz, Izquierda con sangría)
        public void VerArbol(NodoRuta arbol, int nivel, ListBox listbox)
        {
            if (arbol == null) return;

            VerArbol(arbol.Derecha, nivel + 1, listbox);

            string espacios = "";
            for (int i = 0; i < nivel; i++)
            {
                espacios += "  ";
            }
            listbox.Items.Add(espacios + arbol.Codigo + " | " + arbol.Origen + " -> " + arbol.Destino + " | S/" + arbol.Precio);

            VerArbol(arbol.Izquierda, nivel + 1, listbox);
        }

        // MostrarNiveles (BFS)
        public void MostrarNiveles(NodoRuta arbol, ListBox listbox)
        {
            if (arbol == null) return;

            Queue<NodoRuta> cola = new Queue<NodoRuta>();
            cola.Enqueue(arbol);
            int nivel = 1;

            while (cola.Count > 0)
            {
                int cantidad = cola.Count;
                listbox.Items.Add("Nivel " + nivel + ":");

                for (int i = 0; i < cantidad; i++)
                {
                    NodoRuta actual = cola.Dequeue();
                    listbox.Items.Add("  " + actual.Codigo + " (" + actual.Origen + " -> " + actual.Destino + ")");

                    if (actual.Izquierda != null)
                        cola.Enqueue(actual.Izquierda);
                    if (actual.Derecha != null)
                        cola.Enqueue(actual.Derecha);
                }
                nivel++;
            }
        }

        // MostrarRamas (solo hojas)
        public void MostrarRamas(NodoRuta arbol, ListBox listbox)
        {
            if (arbol == null) return;

            if (arbol.Izquierda == null && arbol.Derecha == null)
            {
                listbox.Items.Add(arbol.Codigo + " (" + arbol.Origen + " -> " + arbol.Destino + ")");
                return;
            }

            MostrarRamas(arbol.Izquierda, listbox);
            MostrarRamas(arbol.Derecha, listbox);
        }
    }
}
