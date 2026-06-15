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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            ActualizarLista();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            ActualizarLista();
        }
        private void ActualizarLista()
        {
            lstHistorial.Items.Clear();

            // Stack<T> ya recorre del tope hacia la base por defecto
            foreach (string operacion in DatosGlobales.pilaHistorial)
            {
                lstHistorial.Items.Add(operacion);
            }

            // Mostrar el tope actual
            if (DatosGlobales.pilaHistorial.Count > 0)
            {
                lblTope.Text = "Última operación: " + DatosGlobales.pilaHistorial.Peek();
            }
            else
            {
                lblTope.Text = "Sin operaciones registradas";
            }
        }

        private void btnDeshacer_Click(object sender, EventArgs e)
        {
            if (DatosGlobales.pilaHistorial.Count == 0)
            {
                MessageBox.Show("No hay operaciones para deshacer.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string operacion = DatosGlobales.pilaHistorial.Pop();

            MessageBox.Show($"Se deshizo: {operacion}",
                "Operación deshecha", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ActualizarLista();
        }
    }
}
