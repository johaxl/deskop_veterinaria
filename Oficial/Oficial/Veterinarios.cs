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
    public partial class Veterinarios : Form
    {
        public Veterinarios()
        {
            InitializeComponent();
            TablaVet.ReadOnly = true; // No permitir editar directamente en la tabla
        }
        // Variable para guardar el veterinario seleccionado
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        // Variable para guardar el veterinario seleccionado
        public Veterinario VPG { get; set; }


        // Método para cargar los veterinarios en el DataGridView
        private void CargarVeterinarios()
        {
            try
            {
                var v = new Veterinario();
                var data = v.ListarVeterinarios(); // Debes tener este método en tu clase Veterinario
                TablaVet.DataSource = data;

                // Cambiar encabezados de columnas
                TablaVet.Columns[0].HeaderText = "ID";
                TablaVet.Columns[1].HeaderText = "Cédula";
                TablaVet.Columns[2].HeaderText = "Nombre";
                TablaVet.Columns[3].HeaderText = "Apellido";
                TablaVet.Columns[4].HeaderText = "Dirección";
                TablaVet.Columns[5].HeaderText = "Teléfono";

                // Ajuste de ancho automático
                TablaVet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar veterinarios: {ex.Message}");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var cat = new NuevoVeterinario();
            cat.Show();
            this.Hide();
        }
        // Seleccionar veterinario al hacer clic en la tabla
        private void TablaVet_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (TablaVet.CurrentRow == null) return;

            int fila = TablaVet.CurrentRow.Index;

            VPG = new Veterinario
            {
                IdVeterinario = Convert.ToInt32(TablaVet.Rows[fila].Cells[0].Value),
                Cedula = TablaVet.Rows[fila].Cells[1].Value.ToString(),
                Nombre = TablaVet.Rows[fila].Cells[2].Value.ToString(),
                Apellido = TablaVet.Rows[fila].Cells[3].Value.ToString(),
                Direccion = TablaVet.Rows[fila].Cells[4].Value.ToString(),
                Telefono = TablaVet.Rows[fila].Cells[5].Value.ToString()
            };
        }

        private void Veterinarios_Load(object sender, EventArgs e)
        {
            CargarVeterinarios();
        }
        // Editar veterinario desde menú contextual
        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (VPG == null)
            {
                MessageBox.Show("Seleccione un veterinario para editar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var editar = new EditarVeterinario(VPG); // Debes crear este formulario similar a NuevoVeterinario
                editar.ShowDialog();
                CargarVeterinarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al editar: {ex.Message}");
            }
        }
        // Eliminar veterinario desde menú contextual

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (VPG == null)
            {
                MessageBox.Show("Seleccione un veterinario para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var r = MessageBox.Show($"¿Está seguro de eliminar al veterinario {VPG.Nombre}?",
                                    "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.No) return;

            try
            {
                VPG.EliminarVeterinario(VPG.IdVeterinario);

                MessageBox.Show("Veterinario eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refrescar lista y limpiar selección
                CargarVeterinarios();
                VPG = null;
            }
            catch (Exception ex)
            {
                // Si falla por relaciones mostramos advertencia
                MessageBox.Show("No se puede eliminar este veterinario porque tiene registros relacionados (consultas).",
                                "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var w = new Inicio();
            w.Show();
            this.Hide();
        }
    }
}
