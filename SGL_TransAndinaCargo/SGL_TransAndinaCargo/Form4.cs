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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            ActualizarLista();
        }

        private void btnEncolar_Click(object sender, EventArgs e)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(txtCodigoP.Text) ||
                string.IsNullOrWhiteSpace(txtRemi.Text) ||
                string.IsNullOrWhiteSpace(txtDestinatario.Text) ||
                string.IsNullOrWhiteSpace(cmbDestino.Text) ||
                string.IsNullOrWhiteSpace(txtPeso.Text))
            {
                MessageBox.Show("Complete todos los campos.", "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtPeso.Text, out double peso) || peso <= 0)
            {
                MessageBox.Show("Ingrese un peso válido (número mayor a 0).", "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Paquete nuevo = new Paquete(
                txtCodigoP.Text,
                txtRemi.Text,
                txtDestinatario.Text,
                cmbDestino.Text,
                peso
            );

            DatosGlobales.colaDespacho.Enqueue(nuevo);
            DatosGlobales.pilaHistorial.Push($"Paquete '{nuevo.CodigoP}' encolado para despacho ({DateTime.Now:HH:mm:ss})");

            MessageBox.Show("Paquete encolado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LimpiarCampos();
            ActualizarLista();
        }

        private void btnDesencolar_Click(object sender, EventArgs e)
        {
            if (DatosGlobales.colaDespacho.Count == 0)
            {
                MessageBox.Show("No hay paquetes en cola para despachar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Paquete despachado = DatosGlobales.colaDespacho.Dequeue();

            DatosGlobales.pilaHistorial.Push($"Paquete '{despachado.CodigoP}' despachado ({DateTime.Now:HH:mm:ss})");

            MessageBox.Show($"Paquete despachado:\n{despachado}", "Despacho realizado", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ActualizarLista();
        }
        private void ActualizarLista()
        {
            lstCola.Items.Clear();

            // Queue<T> recorre del frente hacia atrás por defecto
            foreach (Paquete p in DatosGlobales.colaDespacho)
            {
                lstCola.Items.Add(p.ToString());
            }

            // Mostrar el frente (siguiente a despachar)
            if (DatosGlobales.colaDespacho.Count > 0)
            {
                label6.Text = "Siguiente a despachar: " + DatosGlobales.colaDespacho.Peek().CodigoP;
            }
            else
            {
                label6.Text = "Cola vacía";
            }

            label7.Text = "Paquetes en cola: " + DatosGlobales.colaDespacho.Count;
        }
        private void LimpiarCampos()
        {
            txtCodigoP.Clear();
            txtRemi.Clear();
            txtDestinatario.Clear();
            cmbDestino.SelectedIndex = -1;
            txtPeso.Clear();
        }
    }
}
