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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btnAgregarList_Click(object sender, EventArgs e)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtPaterno.Text) ||
                string.IsNullOrWhiteSpace(txtMaterno.Text) ||
                string.IsNullOrWhiteSpace(txtDNI.Text))
            {
                MessageBox.Show("Por favor complete los campos obligatorios (Código, Nombre, Apellidos, DNI).",
                    "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Validar que el código no exista ya
            if (DatosGlobales.listaClientes.Buscar(txtCodigo.Text) != null)
            {
                MessageBox.Show("Ya existe un cliente con ese código.",
                    "Código duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Cliente nuevo = new Cliente(
            txtCodigo.Text,
            txtNombre.Text,
            txtPaterno.Text,
            txtMaterno.Text,
            txtDNI.Text,
            txtTele.Text,
            txtDirecci.Text
            );
            DatosGlobales.listaClientes.Insertar(nuevo);
            DatosGlobales.pilaHistorial.Push($"Cliente '{nuevo.nombre} {nuevo.paterno}' registrado ({DateTime.Now:HH:mm:ss})");

            MessageBox.Show("Cliente agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarCampos();
            ActualizarLista();

        }
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("Ingrese un código para buscar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var encontrado = DatosGlobales.listaClientes.Buscar(txtCodigo.Text);

            if (encontrado != null)
            {
                // Cargar datos en los textbox para posible edición
                txtCodigo.Text = encontrado.Dato.codigo;
                txtNombre.Text = encontrado.Dato.nombre;
                txtPaterno.Text = encontrado.Dato.paterno;
                txtMaterno.Text = encontrado.Dato.materno;
                txtDNI.Text = encontrado.Dato.dni;
                txtTele.Text = encontrado.Dato.telefono;
                txtDirecci.Text = encontrado.Dato.direccion;

                MessageBox.Show("Cliente encontrado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("No se encontró ningún cliente con ese código.", "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
       private void LimpiarCampos()
       {
         txtCodigo.Clear();
         txtNombre.Clear();
         txtPaterno.Clear();
         txtMaterno.Clear();
         txtDNI.Clear();
         txtTele.Clear();
         txtDirecci.Clear();
       }
        private void ActualizarLista()
        {
            lstCliente.Items.Clear();
            foreach (string item in DatosGlobales.listaClientes.ObtenerTodos())
            {
                lstCliente.Items.Add(item);
            }
        }
        private void Form2_Load(object sender, EventArgs e)
        {
            ActualizarLista();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("Ingrese el código del cliente a eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var cliente = DatosGlobales.listaClientes.Buscar(txtCodigo.Text);

            if (cliente == null)
            {
                MessageBox.Show("No se encontró ningún cliente con ese código.", "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"¿Está seguro de eliminar al cliente {cliente.Dato.nombre} {cliente.Dato.paterno} {cliente.Dato.materno}?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                string nombreEliminado = $"{cliente.Dato.nombre} {cliente.Dato.paterno}";
                DatosGlobales.listaClientes.Eliminar(txtCodigo.Text);
                //DatosGlobales.pilaHistorial.Push($"Cliente '{nombreEliminado}' eliminado ({DateTime.Now:HH:mm:ss})");

                MessageBox.Show("Cliente eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                ActualizarLista();
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("Primero busque un cliente para modificar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var encontrado = DatosGlobales.listaClientes.Buscar(txtCodigo.Text);

            if (encontrado == null)
            {
                MessageBox.Show("No se encontró ningún cliente con ese código.", "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtPaterno.Text) ||
                string.IsNullOrWhiteSpace(txtMaterno.Text) ||
                string.IsNullOrWhiteSpace(txtDNI.Text))
            {
                MessageBox.Show("Complete los campos obligatorios (Nombre, Apellidos, DNI).", "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"¿Desea guardar los cambios del cliente '{encontrado.Dato.nombre} {encontrado.Dato.paterno}'?",
                "Confirmar modificación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                // Actualizamos directamente los campos del objeto encontrado (referencia)
                encontrado.Dato.nombre = txtNombre.Text;
                encontrado.Dato.paterno = txtPaterno.Text;
                encontrado.Dato.materno = txtMaterno.Text;
                encontrado.Dato.dni = txtDNI.Text;
                encontrado.Dato.telefono = txtTele.Text;
                encontrado.Dato.direccion = txtDirecci.Text;
                // Nota: el código normalmente no se modifica (es la clave de búsqueda)

               // DatosGlobales.pilaHistorial.Push($"Cliente '{encontrado.Dato.nombre} {encontrado.Dato.paterno}' modificado ({DateTime.Now:HH:mm:ss})");

                MessageBox.Show("Cliente modificado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarCampos();
                ActualizarLista();
            }
        }
    }

}
