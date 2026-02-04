using Oficial.Entidades;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using static Oficial.Entidades.Veterinarios;
using System.ComponentModel;

namespace Oficial
{
    public partial class Concultas : Form
    {
        public Concultas()
        {
            InitializeComponent();
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Concultas PG { get; set; }

        private void Concultas_Load(object sender, EventArgs e)
        {
            CargarClientes();
            CargarVeterinarios();
            CargarConsultas();

            // Configurar cboMascota
            cboMascota.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMascota.SelectedIndexChanged += cboMascota_SelectedIndexChanged;

            // Configurar cboCliente
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCliente.SelectedIndexChanged += cboCliente_SelectedIndexChanged;

            // Configurar cboVeterinario
            cboVeterinario.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        // Cargar clientes en combo
        private void CargarClientes()
        {
            try
            {
                var cli = new Cliente();
                var lista = cli.ListarCli();

                cboCliente.DataSource = lista;
                cboCliente.DisplayMember = "NombreCompleto";
                cboCliente.ValueMember = "NumCliente";
                cboCliente.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message);
            }
        }

        // Cargar veterinarios en combo
        private void CargarVeterinarios()
        {
            try
            {
                var vet = new Veterinario();
                var lista = vet.ListarVeterinarios();

                cboVeterinario.DataSource = lista;
                cboVeterinario.DisplayMember = "NombreCompleto";
                cboVeterinario.ValueMember = "IdVeterinario";
                cboVeterinario.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar veterinarios: " + ex.Message);
            }
        }

        // Evento cuando cambia el cliente
        private void cboCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Evitar disparos inesperados
            if (cboCliente.SelectedIndex == -1 || cboCliente.SelectedValue == null)
            {
                cboMascota.DataSource = null;
                return;
            }

            if (!int.TryParse(cboCliente.SelectedValue.ToString(), out int numCliente))
            {
                cboMascota.DataSource = null;
                return;
            }

            var mascota = new Mascota();
            var listaMascotas = mascota.BuscarPorCliente(numCliente);

            // Desconectar evento antes de asignar DataSource
            cboMascota.SelectedIndexChanged -= cboMascota_SelectedIndexChanged;

            if (listaMascotas.Count > 0)
            {
                cboMascota.DataSource = listaMascotas;
                cboMascota.DisplayMember = "NombreCompleto";
                cboMascota.ValueMember = "NumMascota";
                cboMascota.SelectedIndex = 0;
            }
            else
            {
                cboMascota.DataSource = null;
            }

            // Reconectar evento
            cboMascota.SelectedIndexChanged += cboMascota_SelectedIndexChanged;
        }

        // Evento del combo de mascotas (puedes agregar lógica si la necesitas)
        private void cboMascota_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Aquí puedes manejar algo cuando cambie la mascota, si quieres
        }

        // Guardar consulta
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            // Validaciones
            if (cboCliente.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            if (cboMascota.SelectedValue == null)
            {
                MessageBox.Show("Seleccione una mascota.");
                return;
            }

            if (cboVeterinario.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un veterinario.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSintomas.Text))
            {
                MessageBox.Show("Ingrese los síntomas.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMotivo.Text))
            {
                MessageBox.Show("Ingrese el motivo de la consulta.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTratamiento.Text))
            {
                MessageBox.Show("Ingrese el tratamiento.");
                return;
            }

            var consulta = new Consulta
            {
                NumCliente = Convert.ToInt32(cboCliente.SelectedValue),
                NumMascota = Convert.ToInt32(cboMascota.SelectedValue),
                IdVeterinario = Convert.ToInt32(cboVeterinario.SelectedValue),
                Sintomas = txtSintomas.Text.Trim(),
                MotivoConsulta = txtMotivo.Text.Trim(),
                Tratamiento = txtTratamiento.Text.Trim(),
                FechaConsulta = DateTime.Now
            };

            try
            {
                consulta.CrearConsulta(consulta);
                MessageBox.Show("Consulta registrada correctamente.");
                var c = new Concultas();
                c.Show();
                this.Hide();

                // Limpiar campos
                cboCliente.SelectedIndex = -1;
                cboMascota.DataSource = null;
                cboVeterinario.SelectedIndex = -1;
                txtSintomas.Clear();
                txtMotivo.Clear();
                txtTratamiento.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar consulta: " + ex.Message);
            }
        }

        private void CargarConsultas()
        {
            try
            {
                var consulta = new Consulta();
                var listaReducida = consulta.ListarConsultasConNombres();


                TablaCons.DataSource = listaReducida;

                // Ajustar nombres de columnas
                TablaCons.Columns["IdConsulta"].HeaderText = "ID";
                TablaCons.Columns["NombreCliente"].HeaderText = "Cliente";
                TablaCons.Columns["NombreMascota"].HeaderText = "Mascota";
                TablaCons.Columns["NombreVeterinario"].HeaderText = "Veterinario";
                TablaCons.Columns["Fecha"].HeaderText = "Fecha";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar consultas: " + ex.Message);
            }
        }



        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void TablaCons_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Verificar que haya una fila seleccionada
            if (TablaCons.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una consulta para eliminar.");
                return;
            }

            // Obtener el ID de la consulta de la fila seleccionada
            int idConsulta = Convert.ToInt32(TablaCons.CurrentRow.Cells["IdConsulta"].Value);

            // Confirmar eliminación
            var resultado = MessageBox.Show(
                "¿Está seguro de que desea eliminar esta consulta?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    var consulta = new Consulta();
                    consulta.EliminarConsulta(idConsulta);

                    MessageBox.Show("Consulta eliminada correctamente.");

                    // Recargar DataGridView
                    var lista = consulta.ListarConsultasConNombres();
                    TablaCons.DataSource = lista;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar la consulta: " + ex.Message);
                }
            }

        }

        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                // Verificar que hay una fila seleccionada
                if (TablaCons.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione una consulta para editar.");
                    return;
                }

                // Obtener el Id de la consulta seleccionada
                int idConsulta = Convert.ToInt32(TablaCons.CurrentRow.Cells["IdConsulta"].Value);

                // Obtener la consulta completa desde la base
                var consulta = new Consulta();
                var c = consulta.ObtenerPorId(idConsulta);

                if (c == null)
                {
                    MessageBox.Show("No se pudo cargar la consulta seleccionada.");
                    return;
                }

                // Abrir el formulario de edición y pasarle la consulta
                var editarForm = new EditarConsulta(c);
                editarForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                var er = new Log();
                er.EscribirError("Error: " + ex.Message);
            }

        }

        private void BtnRegresar_Click(object sender, EventArgs e)
        {
            var c = new Inicio();
            c.Show();
            this.Hide();
        }
    }
}
