using Oficial.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace Oficial
{
    public partial class Clientes : Form
    {
        public Clientes()
        {
            InitializeComponent();
            TablaCli.ReadOnly = true;

            // ASEGURA QUE EL LOAD SE EJECUTE
            this.Load += Clientes_Load;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Cliente CPG { get; set; }


        private bool ValidarTelefono(string telefono)
        {
            telefono = telefono.Trim();

            foreach (char c in telefono)
                if (!char.IsDigit(c))
                    return false;

            if (telefono.Length == 10 && telefono.StartsWith("09"))
                return true;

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
            if (cedula.Length != 10) return false;

            foreach (char c in cedula)
                if (!char.IsDigit(c))
                    return false;

            return true;
        }


        private void Clientes_Load(object sender, EventArgs e)
        {
            ConfigurarTabla();
            CargarClientes();
        }

        private void ConfigurarTabla()
        {
            TablaCli.AutoGenerateColumns = false;
            TablaCli.Columns.Clear();

            TablaCli.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NumCliente",
                HeaderText = "ID"
            });

            TablaCli.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nombre",
                HeaderText = "Nombre"
            });

            TablaCli.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Apellido",
                HeaderText = "Apellido"
            });

            TablaCli.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Cedula",
                HeaderText = "Cédula"
            });

            TablaCli.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Telefono",
                HeaderText = "Teléfono"
            });

            TablaCli.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Direccion",
                HeaderText = "Dirección"
            });
        }

        private void CargarClientes()
        {
            try
            {
                var cli = new Cliente();
                var lista = cli.ListarCli();

                TablaCli.DataSource = null;
                TablaCli.DataSource = lista;
                TablaCli.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message);
            }
        }


        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtnomcli.Text) ||
                string.IsNullOrWhiteSpace(txtapecli.Text) ||
                string.IsNullOrWhiteSpace(txtcedcli.Text))
            {
                MessageBox.Show("Complete los campos obligatorios");
                return;
            }

            if (!ValidarCedula(txtcedcli.Text))
            {
                MessageBox.Show("Cédula inválida");
                return;
            }

            if (!ValidarTelefono(txttelcli.Text))
            {
                MessageBox.Show("Teléfono inválido");
                return;
            }

            var c = new Cliente
            {
                Nombre = txtnomcli.Text.Trim(),
                Apellido = txtapecli.Text.Trim(),
                Cedula = txtcedcli.Text.Trim(),
                Telefono = txttelcli.Text.Trim(),
                Direccion = txtdircli.Text.Trim()
            };

            c.CrearCli(c);

            txtnomcli.Clear();
            txtapecli.Clear();
            txtcedcli.Clear();
            txttelcli.Clear();
            txtdircli.Clear();

            MessageBox.Show("Cliente registrado correctamente");
            CargarClientes();
        }


        private void button5_Click(object sender, EventArgs e)
        {
            string cedula = txtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(cedula))
            {
                MessageBox.Show("Ingrese una cédula");
                return;
            }

            if (!ValidarCedula(cedula))
            {
                MessageBox.Show("La cédula debe tener 10 dígitos");
                return;
            }

            var cli = new Cliente { Cedula = cedula };
            var data = cli.BuscarCli(cli);

            if (data.Count == 0)
            {
                MessageBox.Show("No existe ningún cliente con esa cédula");
                CargarClientes();
                return;
            }

            TablaCli.DataSource = null;
            TablaCli.DataSource = data;
            TablaCli.Refresh();

            txtBuscar.Clear();
        }


        private void TablaCli_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (TablaCli.CurrentRow == null) return;

            var row = TablaCli.CurrentRow;

            CPG = new Cliente
            {
                NumCliente = Convert.ToInt32(row.Cells[0].Value),
                Nombre = row.Cells[1].Value?.ToString(),
                Apellido = row.Cells[2].Value?.ToString(),
                Cedula = row.Cells[3].Value?.ToString(),
                Telefono = row.Cells[4].Value?.ToString(),
                Direccion = row.Cells[5].Value?.ToString()
            };
        }


        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (TablaCli.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un cliente");
                return;
            }

            int id = Convert.ToInt32(TablaCli.CurrentRow.Cells[0].Value);

            var r = MessageBox.Show("¿Eliminar cliente?",
                                    "Confirmar",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Warning);

            if (r == DialogResult.No) return;

            var cli = new Cliente { NumCliente = id };
            cli.DeleteCli(cli);

            MessageBox.Show("Cliente eliminado");
            CargarClientes();
        }



        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (TablaCli.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un cliente");
                return;
            }

            var cliente = (Cliente)TablaCli.CurrentRow.DataBoundItem;

            var f = new EditarCliente(cliente);
            f.Show();
            this.Hide();
        }


        private void BtnRegresar_Click(object sender, EventArgs e)
        {
            var i = new Inicio();
            i.Show();
            this.Hide();
        }
    }
}
