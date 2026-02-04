using Oficial.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Oficial
{
    public partial class EditarCliente : Form
    {
        public EditarCliente()
        {
            InitializeComponent();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int NumCliente { get; set; }

        public EditarCliente(Cliente p)
        {
            InitializeComponent();
            NumCliente = p.NumCliente;

            NumClie.Text = NumCliente.ToString();

            txtnomcli.Text = p.Nombre;
            txtapecli.Text = p.Apellido;
            txtcedcli.Text = p.Cedula;
            txttelcli.Text = p.Telefono;
            txtdircli.Text = p.Direccion;

        }
        private bool ValidarTelefono(string telefono)
        {
            // Quitar espacios por si acaso
            telefono = telefono.Trim();

            // Verificar que todos sean dígitos
            foreach (char c in telefono)
            {
                if (!char.IsDigit(c))
                    return false;
            }

            // Celular (10 dígitos, empieza con 09)
            if (telefono.Length == 10 && telefono.StartsWith("09"))
                return true;

            // Teléfono convencional
            if (telefono.Length == 9 &&
                (telefono.StartsWith("02") ||
                 telefono.StartsWith("03") ||
                 telefono.StartsWith("04") ||
                 telefono.StartsWith("05") ||
                 telefono.StartsWith("06") ||
                 telefono.StartsWith("07")))
                return true;

            return false;
        }

        private bool ValidarCedula(string cedula)
        {
            // Ejemplo de validación: longitud específica y caracteres numéricos
            if (cedula.Length != 10) // Suponiendo que la cédula debe tener 10 dígitos
            {
                return false;
            }

            // Verificar que todos los caracteres sean dígitos
            foreach (char c in cedula)
            {
                if (!char.IsDigit(c))
                {
                    return false;
                }
            }

            return true;
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtnomcli.Text) ||
                string.IsNullOrWhiteSpace(txtapecli.Text) ||
                string.IsNullOrWhiteSpace(txtcedcli.Text) ||
                string.IsNullOrWhiteSpace(txttelcli.Text) ||
                string.IsNullOrWhiteSpace(txtdircli.Text))

            {
                MessageBox.Show("Complete todos los campos obligatorios.");
                return;
            }

            if (!ValidarCedula(txtcedcli.Text))
            {
                MessageBox.Show("Ingrese una cédula válida.");
                return;
            }
            if (!ValidarTelefono(txttelcli.Text))
            {
                MessageBox.Show("Ingrese un número de teléfono válido.");
                return;
            }


            try
            {
                var c = new Cliente
                {
                    NumCliente = this.NumCliente,
                    Nombre = txtnomcli.Text.Trim(),
                    Apellido = txtapecli.Text.Trim(),
                    Cedula = txtcedcli.Text.Trim(),
                    Telefono = txttelcli.Text.Trim(),
                    Direccion = txtdircli.Text.Trim()
                };

                c.ActualizarCli(c);

                MessageBox.Show("Cliente actualizado correctamente.");
                this.Close(); // cerrar edición
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar el cliente: " + ex.Message);
                var log = new Log();
                log.EscribirLog(ex.Message);
            }
            // Abrir el formulario de clientes y cerrar el actual
            var w = new Clientes();
            w.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var c = new Clientes();
            c.Show();
            this.Hide();
        }
    }
}
