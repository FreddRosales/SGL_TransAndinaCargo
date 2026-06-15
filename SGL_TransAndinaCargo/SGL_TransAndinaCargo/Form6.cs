using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SGL_TransAndinaCargo
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            ActualizarTodo();
        }

        private void btnAgregarCiudad_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCiudad.Text))
            {
                MessageBox.Show("Ingrese el nombre de la ciudad.", "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool agregado = DatosGlobales.redRutas.AgregarCiudad(txtCiudad.Text);

            if (agregado)
            {
                DatosGlobales.pilaHistorial.Push($"Ciudad '{txtCiudad.Text}' agregada a la red ({DateTime.Now:HH:mm:ss})");
                MessageBox.Show("Ciudad agregada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCiudad.Clear();
                ActualizarTodo();
            }
            else
            {
                MessageBox.Show("Esa ciudad ya existe.", "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cmbOrigen.SelectedItem == null || cmbDestino.SelectedItem == null || string.IsNullOrWhiteSpace(txtDistancia.Text))
            {
                MessageBox.Show("Complete origen, destino y distancia.", "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string origen = cmbOrigen.SelectedItem.ToString();
            string destino = cmbDestino.SelectedItem.ToString();

            if (origen == destino)
            {
                MessageBox.Show("Origen y destino no pueden ser la misma ciudad.", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtDistancia.Text, out double distancia) || distancia <= 0)
            {
                MessageBox.Show("Ingrese una distancia válida.", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool agregado = DatosGlobales.redRutas.AgregarConexion(origen, destino, distancia);

            if (agregado)
            {
                DatosGlobales.pilaHistorial.Push($"Conexión '{origen}' <-> '{destino}' ({distancia} km) agregada ({DateTime.Now:HH:mm:ss})");
                MessageBox.Show("Conexión agregada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDistancia.Clear();
                ActualizarTodo();
            }
            else
            {
                MessageBox.Show("Error al agregar la conexión.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBFS_Click(object sender, EventArgs e)
        {
            if (cmbCiudadI.SelectedItem == null)
            {
                MessageBox.Show("Seleccione una ciudad de inicio.", "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string inicio = cmbCiudadI.SelectedItem.ToString();
            List<string> recorrido = DatosGlobales.redRutas.BFS(inicio);

            lstResultado.Items.Clear();
            lstResultado.Items.Add($"--- BFS desde '{inicio}' ---");
            foreach (string ciudad in recorrido)
            {
                lstResultado.Items.Add(ciudad);
            }
        }

        private void btnDFS_Click(object sender, EventArgs e)
        {
            if (cmbCiudadI.SelectedItem == null)
            {
                MessageBox.Show("Seleccione una ciudad de inicio.", "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string inicio = cmbCiudadI.SelectedItem.ToString();
            List<string> recorrido = DatosGlobales.redRutas.DFS(inicio);

            lstResultado.Items.Clear();
            lstResultado.Items.Add($"--- DFS desde '{inicio}' ---");
            foreach (string ciudad in recorrido)
            {
                lstResultado.Items.Add(ciudad);
            }
        }

        private void btnRutaCorta_Click(object sender, EventArgs e)
        {
            if (cmbCiudadI.SelectedItem == null || cmbCiudadD.SelectedItem == null)
            {
                MessageBox.Show("Seleccione ciudad de origen y destino.", "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string origen = cmbCiudadI.SelectedItem.ToString();
            string destino = cmbCiudadD.SelectedItem.ToString();

            var (ruta, distancia) = DatosGlobales.redRutas.RutaMasCorta(origen, destino);

            lstResultado.Items.Clear();

            if (ruta.Count == 0)
            {
                lstResultado.Items.Add($"No existe camino entre '{origen}' y '{destino}'.");
            }
            else
            {
                lstResultado.Items.Add($"--- Ruta más corta: {origen} -> {destino} ---");
                lstResultado.Items.Add("Camino: " + string.Join(" -> ", ruta));
                lstResultado.Items.Add($"Distancia total: {distancia} km");
            }
        }

        private void ActualizarTodo()
        {
            // Lista de ciudades
            lstCiudades.Items.Clear();
            cmbOrigen.Items.Clear();
            cmbDestino.Items.Clear();
            cmbCiudadI.Items.Clear();
            cmbCiudadD.Items.Clear();

            foreach (string ciudad in DatosGlobales.redRutas.Ciudades.Keys)
            {
                int conexiones = DatosGlobales.redRutas.Ciudades[ciudad].Count;
                lstCiudades.Items.Add($"{ciudad} ({conexiones} conexiones)");

                cmbOrigen.Items.Add(ciudad);
                cmbDestino.Items.Add(ciudad);
                cmbCiudadI.Items.Add(ciudad);
                cmbCiudadD.Items.Add(ciudad);
            }

            // Lista de conexiones (sin duplicar, ya que el grafo es bidireccional)
            lstConexion.Items.Clear();
            HashSet<string> mostradas = new HashSet<string>();

            foreach (string ciudad in DatosGlobales.redRutas.Ciudades.Keys)
            {
                foreach (Conexion c in DatosGlobales.redRutas.Ciudades[ciudad])
                {
                    // Evitar mostrar A<->B y B<->A como dos líneas distintas
                    string clave1 = ciudad + "|" + c.Destino;
                    string clave2 = c.Destino + "|" + ciudad;

                    if (!mostradas.Contains(clave1) && !mostradas.Contains(clave2))
                    {
                        lstConexion.Items.Add($"{ciudad} <-> {c.Destino} ({c.Distancia} km)");
                        mostradas.Add(clave1);
                    }
                }
            }
        }

        private void tabGrafo_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarTodo();
        }
    }
}
