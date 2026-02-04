using Oficial.Entidades;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.ComponentModel;

namespace Oficial
{
    public partial class EditarMascota : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int NumMascota { get; set; }

        private Mascota mascota;

        public EditarMascota()
        {
            InitializeComponent();
        }

        // Constructor que recibe la mascota a editar
        public EditarMascota(Mascota m)
        {
            InitializeComponent();

            mascota = m;
            NumMascota = m.NumMascota;

            // 1. Cargar combos primero
            CargarClientes();
            CargarSexo();

            // 2. Asignar datos de la mascota
            txtNombre.Text = m.Nombre;
            txtEspecie.Text = m.Especie;
            txtRaza.Text = m.Raza;
            txtCaracteristicas.Text = m.Caracteristicas ?? string.Empty;

            // Sexo
            if (!string.IsNullOrEmpty(m.Sexo))
            {
                int index = cboSexo.Items.IndexOf(m.Sexo.Trim());
                if (index >= 0) cboSexo.SelectedIndex = index;
            }

            // Cliente
            if (m.NumCliente > 0)
                cboCliente.SelectedValue = m.NumCliente;

            // Fecha de nacimiento
            if (m.FechaNacimiento > DateTime.MinValue)
                dtFechaNacimiento.Value = m.FechaNacimiento;
            // Imagen
            if (!string.IsNullOrEmpty(m.Imagen))
            {
                try
                {
                    string carpetaImagenes = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "img\\mascotas");
                    string rutaCompleta = Path.Combine(carpetaImagenes, Path.GetFileName(m.Imagen));

                    if (File.Exists(rutaCompleta))
                    {
                        using (var stream = new FileStream(rutaCompleta, FileMode.Open, FileAccess.Read))
                        {
                            pictureBox1.Image = Image.FromStream(stream);
                        }
                        pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                        pictureBox1.Tag = Path.GetFileName(m.Imagen); // Guardar solo el nombre
                    }
                    else
                    {
                        pictureBox1.Image = null;
                        MessageBox.Show("No se encontró la imagen: " + rutaCompleta);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar la imagen: " + ex.Message);
                }
            }




        }

        // Cargar combo de clientes
        private void CargarClientes()
        {
            try
            {
                var cli = new Cliente();
                var lista = cli.ListarCli();

                cboCliente.DataSource = lista;
                cboCliente.DisplayMember = "NombreCompleto";
                cboCliente.ValueMember = "NumCliente";
                cboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message);
            }
        }

        // Cargar combo de sexo
        private void CargarSexo()
        {
            cboSexo.Items.Clear();
            cboSexo.Items.Add("Macho");
            cboSexo.Items.Add("Hembra");
            cboSexo.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        // Guardar cambios
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtEspecie.Text) ||
                string.IsNullOrWhiteSpace(txtRaza.Text) ||
                cboCliente.SelectedIndex == -1 ||
                cboSexo.SelectedIndex == -1)
            {
                MessageBox.Show("Complete todos los campos obligatorios.");
                return;
            }

            try
            {
                // Actualizar los datos de la mascota
                mascota.Nombre = txtNombre.Text.Trim();
                mascota.Especie = txtEspecie.Text.Trim();
                mascota.Raza = txtRaza.Text.Trim();
                mascota.Caracteristicas = txtCaracteristicas.Text.Trim();
                mascota.Sexo = cboSexo.Text;
                mascota.NumCliente = Convert.ToInt32(cboCliente.SelectedValue);
                mascota.FechaNacimiento = dtFechaNacimiento.Value;
                mascota.Imagen = pictureBox1.Tag?.ToString() ?? "";

                // Guardar cambios en la base de datos
                mascota.ActualizarMascota(mascota);

                MessageBox.Show("Mascota actualizada correctamente.");


                // Abrir formulario de listado de mascotas
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar la mascota: " + ex.Message);
            }
            var w = new Mascotas();
            w.Show();
            this.Hide();
        }

        // Botón para cancelar edición
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
            var w = new Mascotas();
        }

        // Botón para cargar foto

        private void btnImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Imágenes|*.jpg;*.jpeg;*.png";
            ofd.Title = "Seleccione una imagen";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string carpetaDestino = @"D:\PROYECTO\Oficial\Oficial\img\mascotas";

                if (!Directory.Exists(carpetaDestino))
                    Directory.CreateDirectory(carpetaDestino);

                string extension = Path.GetExtension(ofd.FileName);
                string nombreArchivo = Guid.NewGuid().ToString() + extension;
                string rutaFinal = Path.Combine(carpetaDestino, nombreArchivo);

                File.Copy(ofd.FileName, rutaFinal, true);

                using (var bmpTemp = new Bitmap(rutaFinal))
                {
                    pictureBox1.Image = new Bitmap(bmpTemp);
                }

                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                pictureBox1.Tag = @"img\mascotas\" + nombreArchivo;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var c = new Mascotas();
            c.Show();
            this.Hide();

        }
    }
}
