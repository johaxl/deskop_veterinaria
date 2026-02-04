namespace Oficial
{
    partial class Mascotas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tableLayoutPanel1 = new TableLayoutPanel();
            pictureBox = new PictureBox();
            label1 = new Label();
            label6 = new Label();
            label7 = new Label();
            label10 = new Label();
            label8 = new Label();
            btnGuardar = new Button();
            txtNombre = new TextBox();
            txtEspecie = new TextBox();
            label9 = new Label();
            txtRaza = new TextBox();
            dtFechaNacimiento = new DateTimePicker();
            label12 = new Label();
            label11 = new Label();
            cboSexo = new ComboBox();
            txtCaracteristicas = new TextBox();
            pictureBox1 = new PictureBox();
            cboCliente = new ComboBox();
            groupBox2 = new GroupBox();
            btnImage = new Button();
            btnCancelar = new Button();
            dataGridView1 = new DataGridView();
            TablaMas = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            editarToolStripMenuItem = new ToolStripMenuItem();
            eliminarToolStripMenuItem = new ToolStripMenuItem();
            button5 = new Button();
            cboClienteBuscar = new ComboBox();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TablaMas).BeginInit();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.Transparent;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22.3943653F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 77.60564F));
            tableLayoutPanel1.Controls.Add(pictureBox, 0, 0);
            tableLayoutPanel1.Controls.Add(label1, 1, 0);
            tableLayoutPanel1.Location = new Point(-3, 0);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(710, 133);
            tableLayoutPanel1.TabIndex = 0;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // pictureBox
            // 
            pictureBox.Image = Properties.Resources.icono;
            pictureBox.Location = new Point(3, 4);
            pictureBox.Margin = new Padding(3, 4, 3, 4);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(152, 125);
            pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox.TabIndex = 0;
            pictureBox.TabStop = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Trebuchet MS", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(161, 0);
            label1.Name = "label1";
            label1.Size = new Size(546, 133);
            label1.TabIndex = 1;
            label1.Text = "Registro de Mascotas";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(0, 0, 64);
            label6.Location = new Point(57, 32);
            label6.Name = "label6";
            label6.Size = new Size(73, 23);
            label6.TabIndex = 0;
            label6.Text = "Cliente:";
            label6.TextAlign = ContentAlignment.TopCenter;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(0, 0, 64);
            label7.Location = new Point(47, 59);
            label7.Name = "label7";
            label7.Size = new Size(79, 23);
            label7.TabIndex = 0;
            label7.Text = "Nombre:";
            label7.TextAlign = ContentAlignment.TopRight;
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label10.AutoSize = true;
            label10.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.FromArgb(0, 0, 64);
            label10.Location = new Point(71, 121);
            label10.Name = "label10";
            label10.Size = new Size(53, 23);
            label10.TabIndex = 0;
            label10.Text = "Raza:";
            label10.TextAlign = ContentAlignment.TopRight;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label8.AutoSize = true;
            label8.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.FromArgb(0, 0, 64);
            label8.Location = new Point(47, 91);
            label8.Name = "label8";
            label8.Size = new Size(77, 23);
            label8.TabIndex = 0;
            label8.Text = "Especie:";
            label8.TextAlign = ContentAlignment.TopRight;
            // 
            // btnGuardar
            // 
            btnGuardar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGuardar.BackColor = SystemColors.ButtonHighlight;
            btnGuardar.BackgroundImage = Properties.Resources.guardar;
            btnGuardar.BackgroundImageLayout = ImageLayout.Zoom;
            btnGuardar.Location = new Point(145, 328);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(59, 42);
            btnGuardar.TabIndex = 5;
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // txtNombre
            // 
            txtNombre.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtNombre.Location = new Point(127, 59);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(152, 26);
            txtNombre.TabIndex = 9;
            // 
            // txtEspecie
            // 
            txtEspecie.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtEspecie.Location = new Point(127, 91);
            txtEspecie.Margin = new Padding(3, 4, 3, 4);
            txtEspecie.Name = "txtEspecie";
            txtEspecie.Size = new Size(152, 26);
            txtEspecie.TabIndex = 10;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label9.AutoSize = true;
            label9.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.FromArgb(0, 0, 64);
            label9.Location = new Point(5, 235);
            label9.Name = "label9";
            label9.Size = new Size(189, 23);
            label9.TabIndex = 0;
            label9.Text = "Fecha de Nacimiento: ";
            label9.TextAlign = ContentAlignment.TopCenter;
            // 
            // txtRaza
            // 
            txtRaza.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtRaza.Location = new Point(127, 121);
            txtRaza.Margin = new Padding(3, 4, 3, 4);
            txtRaza.Name = "txtRaza";
            txtRaza.Size = new Size(152, 26);
            txtRaza.TabIndex = 11;
            // 
            // dtFechaNacimiento
            // 
            dtFechaNacimiento.Location = new Point(200, 233);
            dtFechaNacimiento.Margin = new Padding(3, 4, 3, 4);
            dtFechaNacimiento.Name = "dtFechaNacimiento";
            dtFechaNacimiento.Size = new Size(182, 26);
            dtFechaNacimiento.TabIndex = 1;
            // 
            // label12
            // 
            label12.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label12.AutoSize = true;
            label12.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.FromArgb(0, 0, 64);
            label12.Location = new Point(70, 161);
            label12.Name = "label12";
            label12.Size = new Size(54, 23);
            label12.TabIndex = 0;
            label12.Text = "Sexo:";
            label12.TextAlign = ContentAlignment.TopRight;
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label11.AutoSize = true;
            label11.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(0, 0, 64);
            label11.Location = new Point(-2, 274);
            label11.Name = "label11";
            label11.Size = new Size(132, 23);
            label11.TabIndex = 0;
            label11.Text = "Características:";
            label11.TextAlign = ContentAlignment.TopCenter;
            // 
            // cboSexo
            // 
            cboSexo.FormattingEnabled = true;
            cboSexo.Location = new Point(127, 158);
            cboSexo.Name = "cboSexo";
            cboSexo.Size = new Size(151, 30);
            cboSexo.TabIndex = 13;
            // 
            // txtCaracteristicas
            // 
            txtCaracteristicas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtCaracteristicas.Location = new Point(128, 271);
            txtCaracteristicas.Margin = new Padding(3, 4, 3, 4);
            txtCaracteristicas.Name = "txtCaracteristicas";
            txtCaracteristicas.Size = new Size(283, 26);
            txtCaracteristicas.TabIndex = 12;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(285, 32);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(125, 152);
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            // 
            // cboCliente
            // 
            cboCliente.FormattingEnabled = true;
            cboCliente.Location = new Point(128, 26);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(151, 30);
            cboCliente.TabIndex = 16;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.FromArgb(214, 239, 244);
            groupBox2.Controls.Add(btnImage);
            groupBox2.Controls.Add(cboCliente);
            groupBox2.Controls.Add(pictureBox1);
            groupBox2.Controls.Add(txtCaracteristicas);
            groupBox2.Controls.Add(cboSexo);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(dtFechaNacimiento);
            groupBox2.Controls.Add(txtRaza);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(txtEspecie);
            groupBox2.Controls.Add(txtNombre);
            groupBox2.Controls.Add(btnCancelar);
            groupBox2.Controls.Add(btnGuardar);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(0, 141);
            groupBox2.Margin = new Padding(3, 4, 3, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 4, 3, 4);
            groupBox2.Size = new Size(425, 387);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Datos de la Mascota";
            // 
            // btnImage
            // 
            btnImage.Location = new Point(298, 190);
            btnImage.Name = "btnImage";
            btnImage.Size = new Size(94, 29);
            btnImage.TabIndex = 17;
            btnImage.Text = "Foto";
            btnImage.UseVisualStyleBackColor = true;
            btnImage.Click += btnImage_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelar.BackColor = SystemColors.ButtonHighlight;
            btnCancelar.BackgroundImage = Properties.Resources.regresar;
            btnCancelar.BackgroundImageLayout = ImageLayout.Zoom;
            btnCancelar.Location = new Point(221, 328);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(57, 42);
            btnCancelar.TabIndex = 8;
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(799, 342);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(8, 8);
            dataGridView1.TabIndex = 4;
            // 
            // TablaMas
            // 
            TablaMas.BackgroundColor = SystemColors.ActiveCaption;
            TablaMas.BorderStyle = BorderStyle.None;
            TablaMas.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            TablaMas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            TablaMas.ContextMenuStrip = contextMenuStrip1;
            TablaMas.Cursor = Cursors.Hand;
            TablaMas.Location = new Point(430, 160);
            TablaMas.Name = "TablaMas";
            TablaMas.RowHeadersWidth = 51;
            TablaMas.Size = new Size(724, 462);
            TablaMas.TabIndex = 24;
            TablaMas.CellContentClick += TablaMas_CellContentClick;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { editarToolStripMenuItem, eliminarToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(133, 52);
            // 
            // editarToolStripMenuItem
            // 
            editarToolStripMenuItem.Name = "editarToolStripMenuItem";
            editarToolStripMenuItem.Size = new Size(132, 24);
            editarToolStripMenuItem.Text = "Editar";
            editarToolStripMenuItem.Click += editarToolStripMenuItem_Click;
            // 
            // eliminarToolStripMenuItem
            // 
            eliminarToolStripMenuItem.Name = "eliminarToolStripMenuItem";
            eliminarToolStripMenuItem.Size = new Size(132, 24);
            eliminarToolStripMenuItem.Text = "Eliminar";
            eliminarToolStripMenuItem.Click += eliminarToolStripMenuItem_Click;
            // 
            // button5
            // 
            button5.BackgroundImage = Properties.Resources.buscar;
            button5.BackgroundImageLayout = ImageLayout.Zoom;
            button5.Location = new Point(889, 122);
            button5.Margin = new Padding(3, 4, 3, 4);
            button5.Name = "button5";
            button5.Size = new Size(60, 31);
            button5.TabIndex = 0;
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // cboClienteBuscar
            // 
            cboClienteBuscar.FormattingEnabled = true;
            cboClienteBuscar.Location = new Point(955, 126);
            cboClienteBuscar.Name = "cboClienteBuscar";
            cboClienteBuscar.Size = new Size(151, 28);
            cboClienteBuscar.TabIndex = 18;
            // 
            // Mascotas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fondo1;
            ClientSize = new Size(1210, 710);
            Controls.Add(cboClienteBuscar);
            Controls.Add(button5);
            Controls.Add(TablaMas);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox2);
            Controls.Add(tableLayoutPanel1);
            Font = new Font("Trebuchet MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Mascotas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro de Mascotas";
            WindowState = FormWindowState.Maximized;
            Load += Mascotas_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)TablaMas).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private PictureBox pictureBox;
        private Label label1;
        private Label label6;
        private Label label7;
        private Label label10;
        private Label label8;
        private Button btnGuardar;
        private TextBox txtNombre;
        private TextBox txtEspecie;
        private Label label9;
        private TextBox txtRaza;
        private DateTimePicker dtFechaNacimiento;
        private Label label12;
        private Label label11;
        private ComboBox cboSexo;
        private TextBox txtCaracteristicas;
        private PictureBox pictureBox1;
        private ComboBox cboCliente;
        private GroupBox groupBox2;
        private Button button1;
        private TextBox textBox1;
        private DateTimePicker dateTimePicker1;
        private TextBox textBox5;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private Button btnImage;
        private DataGridView dataGridView1;
        private DataGridView TablaMas;
        private Button button5;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem editarToolStripMenuItem;
        private ToolStripMenuItem eliminarToolStripMenuItem;
        private Button btnCancelar;
        private ComboBox cboClienteBuscar;
    }
}