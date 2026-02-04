using Oficial.Entidades;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.ComponentModel;

namespace Oficial
{
    public partial class Mascotas : Form
    {
        public Mascotas()
        {
            InitializeComponent();
            TablaMas.ReadOnly = true;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Entidades.Mascota MPG { get; set; }
        private void Mascotas_Load(object sender, EventArgs e)
        {
            CargarClientes();
            CargarSexo();
            CargarMascotas();
            CargarMascotas();
            CargarClientesBuscar();

            // NO permitir escribir
            cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSexo.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void CargarClientes()
        {
            var cli = new Cliente();
            var lista = cli.ListarCli();

            cboCliente.DataSource = lista;
            cboCliente.DisplayMember = "NombreCompleto"; // Debe existir en Cliente
            cboCliente.ValueMember = "NumCliente";
            cboCliente.SelectedIndex = -1;
        }

        private void CargarSexo()
        {
            cboSexo.Items.Clear();
            cboSexo.Items.Add("Macho");
            cboSexo.Items.Add("Hembra");
            cboSexo.SelectedIndex = -1;
        }

        public void CargarMascotas()
        {
            var m = new Entidades.Mascota();
            var lista = m.ListarMascotas();

            // Creamos una lista anónima para mostrar el nombre del cliente en lugar del ID
            var listaParaTabla = lista.Select(x => new
            {
                x.NumMascota,
                x.Nombre,
                x.Especie,
                x.Raza,
                x.Sexo,
                FechaNacimiento = x.FechaNacimiento.ToString("dd/MM/yyyy"),
                Cliente = new Cliente().ObtenerNombrePorId(x.NumCliente), // Aquí obtenemos el nombre completo
            }).ToList();

            TablaMas.DataSource = listaParaTabla;

            // Encabezados
            TablaMas.Columns[0].HeaderText = "ID";
            TablaMas.Columns[1].HeaderText = "Nombre";
            TablaMas.Columns[2].HeaderText = "Especie";
            TablaMas.Columns[3].HeaderText = "Raza";
            TablaMas.Columns[4].HeaderText = "Sexo";
            TablaMas.Columns[5].HeaderText = "Fecha Nac.";
            TablaMas.Columns[6].HeaderText = "Cliente";

            // Ajuste opcional para ancho de columnas
            TablaMas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // VALIDACIONES
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre de la mascota");
                return;
            }

            if (dtFechaNacimiento.Value.Date > DateTime.Now.Date)
            {
                MessageBox.Show("La fecha de nacimiento no puede ser futura");
                return;
            }

            if (cboCliente.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un cliente");
                return;
            }

            if (cboSexo.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione el sexo");
                return;
            }

            if (pictureBox1.Tag == null)
            {
                MessageBox.Show("Seleccione una imagen");
                return;
            }

            var m = new Entidades.Mascota
            {
                Nombre = txtNombre.Text.Trim(),
                Especie = txtEspecie.Text.Trim(),
                Raza = txtRaza.Text.Trim(),
                Caracteristicas = txtCaracteristicas.Text.Trim(),
                FechaNacimiento = dtFechaNacimiento.Value.Date,
                Sexo = cboSexo.Text,
                Imagen = pictureBox1.Tag.ToString(), // RUTA RELATIVA
                NumCliente = Convert.ToInt32(cboCliente.SelectedValue)
            };

            try
            {
                m.CrearMascota(m);
                MessageBox.Show("Mascota registrada correctamente");
                Limpiar();
                CargarMascotas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Limpiar()
        {
            txtNombre.Clear();
            txtEspecie.Clear();
            txtRaza.Clear();
            txtCaracteristicas.Clear();
            cboSexo.SelectedIndex = -1;
            cboCliente.SelectedIndex = -1;
            pictureBox1.Image = null;
            pictureBox1.Tag = null;
        }
        private void CargarClientesBuscar()
        {
            try
            {
                var cli = new Cliente();
                var lista = cli.ListarCli();

                cboClienteBuscar.DataSource = lista;
                cboClienteBuscar.DisplayMember = "NombreCompleto"; // Nombre completo del cliente
                cboClienteBuscar.ValueMember = "NumCliente";
                cboClienteBuscar.SelectedIndex = -1; // Para que no seleccione nada por defecto
                cboClienteBuscar.DropDownStyle = ComboBoxStyle.DropDownList;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes para buscar: " + ex.Message);
            }
        }

        private void btnImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Imágenes|*.jpg;*.jpeg;*.png";
            ofd.Title = "Seleccione una imagen";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string carpetaDestino = @"D:\PROYECTO\Oficial\Oficial\img\mascotas"; // cAMBIAR RUTA

                if (!Directory.Exists(carpetaDestino))
                {
                    Directory.CreateDirectory(carpetaDestino);
                }

                string extension = Path.GetExtension(ofd.FileName);
                string nombreArchivo = Guid.NewGuid().ToString() + extension;
                string rutaFinal = Path.Combine(carpetaDestino, nombreArchivo);

                // Copiar imagen
                File.Copy(ofd.FileName, rutaFinal, true);

                // Cargar sin bloquear archivo
                using (var bmpTemp = new Bitmap(rutaFinal))
                {
                    pictureBox1.Image = new Bitmap(bmpTemp);
                }

                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;

                // GUARDAR RUTA RELATIVA
                pictureBox1.Tag = @"img\mascotas\" + nombreArchivo;
            }

        }

        private void TablaMas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (TablaMas.CurrentRow == null)
                return;

            int fila = TablaMas.CurrentRow.Index;

            MPG = new Entidades.Mascota
            {
                NumMascota = Convert.ToInt32(TablaMas.Rows[fila].Cells[0].Value),
                Nombre = TablaMas.Rows[fila].Cells[1].Value.ToString(),
                Especie = TablaMas.Rows[fila].Cells[2].Value.ToString(),
                Raza = TablaMas.Rows[fila].Cells[3].Value.ToString(),
                Sexo = TablaMas.Rows[fila].Cells[4].Value.ToString(),
            };

        }

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                // Verificar que haya una fila seleccionada
                if (TablaMas.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione una mascota antes de eliminar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int fila = TablaMas.CurrentRow.Index;
                int idMascota = Convert.ToInt32(TablaMas.Rows[fila].Cells[0].Value);

                // Confirmación de eliminación
                var r = MessageBox.Show(
                    "¿Está seguro de eliminar esta mascota?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (r == DialogResult.No)
                    return;

                // Intentar eliminar y capturar fallo por relaciones
                try
                {
                    var m = new Entidades.Mascota();
                    m.EliminarMascota(idMascota);

                    MessageBox.Show("Mascota eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Refrescar tabla y limpiar campos
                    CargarMascotas();
                    Limpiar();
                }
                catch (Exception ex)
                {
                    // Suponemos que cualquier error es por relaciones (consultas u otra tabla)
                    MessageBox.Show("No se puede eliminar la mascota porque tiene registros relacionados (consultas).",
                                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        Entidades.Mascota mascota;

        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (MPG == null)
                {
                    throw new Exception("No se han seleccionado ninguna Mascota");
                }
                else
                {
                    var c = new EditarMascota(MPG);
                    c.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                var er = new Log();
                er.EscribirError("Error: " + ex.Message);
            }


        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                List<Mascota> lista = new List<Mascota>();

                // Validar si se seleccionó un cliente
                if (cboClienteBuscar.SelectedIndex != -1)
                {
                    int numCliente = Convert.ToInt32(cboClienteBuscar.SelectedValue);

                    // Usar el método BuscarPorCliente de la clase Mascota
                    lista = new Mascota().BuscarPorCliente(numCliente);
                }
                else
                {
                    // Si no se seleccionó cliente, listar todas
                    lista = new Mascota().ListarMascotas();
                }

                // Convertir lista para mostrar el nombre del cliente en lugar del ID
                var listaParaTabla = lista.Select(x => new
                {
                    x.NumMascota,
                    x.Nombre,
                    x.Especie,
                    x.Raza,
                    x.Sexo,
                    FechaNacimiento = x.FechaNacimiento.ToString("dd/MM/yyyy"),
                    Cliente = new Cliente().ObtenerNombrePorId(x.NumCliente)
                }).ToList();

                // Actualizar DataGridView
                TablaMas.DataSource = listaParaTabla;

                // Encabezados opcionales
                TablaMas.Columns[0].HeaderText = "ID";
                TablaMas.Columns[1].HeaderText = "Nombre";
                TablaMas.Columns[2].HeaderText = "Especie";
                TablaMas.Columns[3].HeaderText = "Raza";
                TablaMas.Columns[4].HeaderText = "Sexo";
                TablaMas.Columns[5].HeaderText = "Fecha Nac.";
                TablaMas.Columns[6].HeaderText = "Cliente";

                TablaMas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar mascotas: " + ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            var c = new Inicio();
            c.Show();
            this.Hide();
        }
    }
}
