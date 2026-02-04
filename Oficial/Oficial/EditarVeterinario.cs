using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Oficial.Entidades.Veterinarios;

namespace Oficial
{
    public partial class EditarVeterinario : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int IdVeterinario { get; set; }

        public EditarVeterinario()
        {
            InitializeComponent();
        }

        // Constructor que recibe el veterinario a editar
        public EditarVeterinario(Veterinario v)
        {
            InitializeComponent();

            IdVeterinario = v.IdVeterinario;
            txtCedula.Text = v.Cedula;
            txtNombre.Text = v.Nombre;
            txtApellido.Text = v.Apellido;
            txtDireccion.Text = v.Direccion;
            txtTelefono.Text = v.Telefono;
        }

        // Minimizar ventana
        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        // Cerrar aplicación
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Validar que la cédula tenga 10 dígitos numéricos
        private bool ValidarCedula(string cedula)
        {
            if (cedula.Length != 10)
                return false;

            foreach (char c in cedula)
            {
                if (!char.IsDigit(c))
                    return false;
            }
            return true;
        }

        // Botón Guardar cambios
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del veterinario.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                MessageBox.Show("Ingrese el apellido del veterinario.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCedula.Text))
            {
                MessageBox.Show("Ingrese la cédula del veterinario.");
                return;
            }

            if (!ValidarCedula(txtCedula.Text))
            {
                MessageBox.Show("Ingrese una cédula válida de 10 dígitos.");
                return;
            }

            // Crear objeto veterinario con los datos actualizados
            var v = new Veterinario
            {
                IdVeterinario = this.IdVeterinario,
                Cedula = txtCedula.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                Direccion = txtDireccion.Text.Trim(),
                Telefono = txtTelefono.Text.Trim()
            };

            try
            {
                v.ActualizarVeterinario(v);
                MessageBox.Show("Veterinario actualizado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar veterinario: " + ex.Message);
                return;
            }

            // Volver al formulario de veterinarios
            var w = new Veterinarios();
            w.Show();
            this.Hide();
        }

        // Botón Cancelar edición
        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
            var w = new Veterinarios();
            w.Show();
            this.Hide();
        }
    }
}
