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
    public partial class NuevoVeterinario : Form
    {
        public NuevoVeterinario()
        {
            InitializeComponent();

            // Asociar el evento KeyPress para cédula y teléfono
            txtCedula.KeyPress += TxtCedula_KeyPress;
            txtTelefono.KeyPress += TxtTelefono_KeyPress;
        }

        // Validar que la cédula solo permita números
        private void TxtCedula_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
                MessageBox.Show("Solo se permiten números en la cédula", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Validar que el teléfono solo permita números
        private void TxtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
                MessageBox.Show("Solo se permiten números en el teléfono", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // VALIDACIONES

            // Cédula obligatoria y 10 dígitos
            if (string.IsNullOrWhiteSpace(txtCedula.Text))
            {
                MessageBox.Show("Ingrese la cédula del veterinario", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCedula.Focus();
                return;
            }
            if (txtCedula.Text.Length != 10)
            {
                MessageBox.Show("La cédula debe tener exactamente 10 dígitos", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCedula.Focus();
                return;
            }

            // Nombre obligatorio
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del veterinario", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            // Apellido obligatorio
            if (string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                MessageBox.Show("Ingrese el apellido del veterinario", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtApellido.Focus();
                return;
            }

            // Teléfono opcional, solo números
            if (!string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                if (!long.TryParse(txtTelefono.Text, out _))
                {
                    MessageBox.Show("El teléfono debe contener solo números", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTelefono.Focus();
                    return;
                }
            }

            // Crear objeto Veterinario
            var v = new Veterinario
            {
                Cedula = txtCedula.Text.Trim(),
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                Direccion = txtDireccion.Text.Trim(),
                Telefono = txtTelefono.Text.Trim()
            };

            try
            {
                v.CrearVeterinario(v);
                MessageBox.Show("Veterinario registrado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar veterinario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // Abrir el formulario de clientes y cerrar el actual
            var w = new Veterinarios();
            w.Show();
            this.Hide();
        }

        // Método para limpiar los campos del formulario
        private void Limpiar()
        {
            txtCedula.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtDireccion.Clear();
            txtTelefono.Clear();
            txtCedula.Focus();
        }

        private void NuevoVeterinario_Load(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
            var w = new Veterinarios();
            w.Show();
            this.Hide();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
        }
    }
}
