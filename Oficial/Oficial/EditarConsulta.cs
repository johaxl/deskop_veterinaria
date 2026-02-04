using Oficial.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using static Oficial.Entidades.Veterinarios;

namespace Oficial
{
    public partial class EditarConsulta : Form
    {
        private Consulta consulta;

        public EditarConsulta(Consulta c)
        {
            InitializeComponent();
            consulta = c;
        }

        private void EditarConsulta_Load(object sender, EventArgs e)
        {
            // Configurar combos
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMascota.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVeterinario.DropDownStyle = ComboBoxStyle.DropDownList;

            // Cargar datos en combos
            CargarClientes();
            CargarVeterinarios();
            CargarMascotasPorCliente(consulta.NumCliente);

            // Llenar campos con los datos de la consulta
            txtSintomas.Text = consulta.Sintomas;
            txtMotivo.Text = consulta.MotivoConsulta;
            txtTratamiento.Text = consulta.Tratamiento;

            cboCliente.SelectedValue = consulta.NumCliente;
            cboMascota.SelectedValue = consulta.NumMascota;
            cboVeterinario.SelectedValue = consulta.IdVeterinario;

            // Evento para recargar mascotas al cambiar cliente
            cboCliente.SelectedIndexChanged += cboCliente_SelectedIndexChanged;
        }

        private void CargarClientes()
        {
            try
            {
                var cli = new Cliente();
                cboCliente.DataSource = cli.ListarCli();
                cboCliente.DisplayMember = "NombreCompleto";
                cboCliente.ValueMember = "NumCliente";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message);
            }
        }

        private void CargarVeterinarios()
        {
            try
            {
                var vet = new Veterinario();
                cboVeterinario.DataSource = vet.ListarVeterinarios();
                cboVeterinario.DisplayMember = "NombreCompleto";
                cboVeterinario.ValueMember = "IdVeterinario";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar veterinarios: " + ex.Message);
            }
        }

        private void CargarMascotasPorCliente(int numCliente)
        {
            try
            {
                var mascota = new Mascota();
                var lista = mascota.BuscarPorCliente(numCliente);

                cboMascota.SelectedIndexChanged -= cboMascota_SelectedIndexChanged;

                if (lista.Count > 0)
                {
                    cboMascota.DataSource = lista;
                    cboMascota.DisplayMember = "NombreCompleto";
                    cboMascota.ValueMember = "NumMascota";
                }
                else
                {
                    cboMascota.DataSource = null;
                }

                cboMascota.SelectedIndexChanged += cboMascota_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar mascotas: " + ex.Message);
            }
        }

        private void cboCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCliente.SelectedValue != null && int.TryParse(cboCliente.SelectedValue.ToString(), out int numCliente))
            {
                CargarMascotasPorCliente(numCliente);
            }
            else
            {
                cboMascota.DataSource = null;
            }
        }

        private void cboMascota_SelectedIndexChanged(object sender, EventArgs e)
        {
            // No necesitamos lógica extra aquí, solo dejar como está
        }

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

            // Actualizar datos de la consulta
            consulta.NumCliente = Convert.ToInt32(cboCliente.SelectedValue);
            consulta.NumMascota = Convert.ToInt32(cboMascota.SelectedValue);
            consulta.IdVeterinario = Convert.ToInt32(cboVeterinario.SelectedValue);
            consulta.Sintomas = txtSintomas.Text.Trim();
            consulta.MotivoConsulta = txtMotivo.Text.Trim();
            consulta.Tratamiento = txtTratamiento.Text.Trim();
            consulta.FechaConsulta = DateTime.Now;

            try
            {
                consulta.ActualizarConsulta(consulta);
                MessageBox.Show("Consulta actualizada correctamente.");
                var c = new Concultas();
                c.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar la consulta: " + ex.Message);
            }
        }

        private void BtnRegresar_Click(object sender, EventArgs e)
        {
            var c = new Concultas();
            c.Show();
            this.Hide();
        }
    }
}
