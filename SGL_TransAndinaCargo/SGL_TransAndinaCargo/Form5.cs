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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void btnInsertarCata_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigoCata.Text) ||
                cmbOrigen.SelectedItem == null ||
                cmbDestino.SelectedItem == null ||
                cmbCosto.SelectedItem == null)
            {
                MessageBox.Show("Complete todos los campos.", "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DatosGlobales.catalogoRutas.Buscar(DatosGlobales.catalogoRutas.Raiz, txtCodigoCata.Text) != null)
            {
                MessageBox.Show("Ya existe una ruta con ese código.", "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NodoRuta nuevo = new NodoRuta(
            txtCodigoCata.Text,
            cmbOrigen.SelectedItem.ToString(),
            cmbDestino.SelectedItem.ToString(),
            cmbCosto.SelectedItem.ToString(),        // guarda "Distancia Corta/Mediana/Larga"
            ObtenerPrecio(cmbCosto.SelectedItem.ToString()) // guarda "S/ 20.00 / 40.00 / 60.00"
            );

            DatosGlobales.catalogoRutas.Raiz = DatosGlobales.catalogoRutas.Agregar(DatosGlobales.catalogoRutas.Raiz, nuevo);
            DatosGlobales.pilaHistorial.Push($"Ruta '{nuevo.Codigo}' ({nuevo.Origen} -> {nuevo.Destino}) agregada ({DateTime.Now:HH:mm:ss})");

            MessageBox.Show("Ruta agregada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarCampos();
        }

        private void btnBuscarCata_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigoCata.Text))
            {
                MessageBox.Show("Ingrese el código de ruta a buscar.", "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NodoRuta encontrado = DatosGlobales.catalogoRutas.Buscar(DatosGlobales.catalogoRutas.Raiz, txtCodigoCata.Text);

            if (encontrado != null)
            {
                txtCodigoCata.Text = encontrado.Codigo;
                cmbOrigen.SelectedItem = encontrado.Origen;
                cmbDestino.SelectedItem = encontrado.Destino;
                cmbCosto.SelectedItem = encontrado.TipoCosto;
                lblCosto.Text = "Precio: " + encontrado.Precio;

                MessageBox.Show("Ruta encontrada.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("No se encontró ninguna ruta con ese código.", "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminarCata_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigoCata.Text))
            {
                MessageBox.Show("Ingrese el código de ruta a eliminar.", "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NodoRuta encontrado = DatosGlobales.catalogoRutas.Buscar(DatosGlobales.catalogoRutas.Raiz, txtCodigoCata.Text);

            if (encontrado == null)
            {
                MessageBox.Show("No se encontró ninguna ruta con ese código.", "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"¿Está seguro de eliminar la ruta '{encontrado.Codigo}' ({encontrado.Origen} -> {encontrado.Destino})?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                string codigoEliminado = encontrado.Codigo;
                DatosGlobales.catalogoRutas.Raiz = DatosGlobales.catalogoRutas.Eliminar(DatosGlobales.catalogoRutas.Raiz, txtCodigoCata.Text);
                DatosGlobales.pilaHistorial.Push($"Ruta '{codigoEliminado}' eliminada del catálogo ({DateTime.Now:HH:mm:ss})");

                MessageBox.Show("Ruta eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
            }
        }

        private void btnVerArbol_Click(object sender, EventArgs e)
        {
            lstResultado.Items.Clear();
            lstResultado.Items.Add("--- Estructura del Árbol ---");
            DatosGlobales.catalogoRutas.VerArbol(DatosGlobales.catalogoRutas.Raiz, 0, lstResultado);
        }

        private void btnMostrarNi_Click(object sender, EventArgs e)
        {
            lstResultado.Items.Clear();
            lstResultado.Items.Add("--- Recorrido por Niveles (BFS) ---");
            DatosGlobales.catalogoRutas.MostrarNiveles(DatosGlobales.catalogoRutas.Raiz, lstResultado);
        }

        private void btnMostrarRamas_Click(object sender, EventArgs e)
        {
            lstResultado.Items.Clear();
            lstResultado.Items.Add("--- Ramas (hojas del árbol) ---");
            DatosGlobales.catalogoRutas.MostrarRamas(DatosGlobales.catalogoRutas.Raiz, lstResultado);
        }

        private void LimpiarCampos()
        {
            txtCodigoCata.Clear();
            cmbOrigen.SelectedIndex = -1;
            cmbDestino.SelectedIndex = -1;
            cmbCosto.SelectedIndex = -1;
        }
        private void cmbCosto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCosto.SelectedItem == null)
            {
                lblCosto.Text = "Precio: -";
                return;
            }

            switch (cmbCosto.SelectedItem.ToString())
            {
                case "Distancia Corta":
                    lblCosto.Text = "Precio: S/ 20.00";
                    break;
                case "Distancia Mediana":
                    lblCosto.Text = "Precio: S/ 40.00";
                    break;
                case "Distancia Larga":
                    lblCosto.Text = "Precio: S/ 60.00";
                    break;
                default:
                    lblCosto.Text = "Precio: -";
                    break;
            }
        }

        private string ObtenerPrecio(string tipoCosto)
        {
            switch (tipoCosto)
            {
                case "Distancia Corta": return " 20.00";
                case "Distancia Mediana": return " 40.00";
                case "Distancia Larga": return " 60.00";
                default: return " 0.00";
            }
        }
    }
}
