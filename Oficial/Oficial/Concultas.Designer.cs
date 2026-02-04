namespace Oficial
{
    partial class Concultas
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
            pictureBox1 = new PictureBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            cboMascota = new ComboBox();
            cboVeterinario = new ComboBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            cboCliente = new ComboBox();
            groupBox2 = new GroupBox();
            BtnGuardar = new Button();
            label8 = new Label();
            label6 = new Label();
            txtSintomas = new TextBox();
            BtnRegresar = new Button();
            txtMotivo = new TextBox();
            txtTratamiento = new TextBox();
            label7 = new Label();
            TablaCons = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            editarToolStripMenuItem = new ToolStripMenuItem();
            eliminarToolStripMenuItem = new ToolStripMenuItem();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)TablaCons).BeginInit();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.BackColor = Color.Transparent;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20.469799F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 79.5302048F));
            tableLayoutPanel1.Controls.Add(pictureBox1, 0, 0);
            tableLayoutPanel1.Controls.Add(label1, 1, 0);
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1210, 133);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox1.Image = Properties.Resources.icono;
            pictureBox1.Location = new Point(3, 4);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(241, 125);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Trebuchet MS", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(250, 0);
            label1.Name = "label1";
            label1.Size = new Size(957, 133);
            label1.TabIndex = 1;
            label1.Text = "Registro de Consultas";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.Click += label1_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(214, 239, 244);
            groupBox1.Controls.Add(cboMascota);
            groupBox1.Controls.Add(cboVeterinario);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(cboCliente);
            groupBox1.Location = new Point(3, 153);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(537, 161);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            // 
            // cboMascota
            // 
            cboMascota.FormattingEnabled = true;
            cboMascota.Location = new Point(154, 52);
            cboMascota.Name = "cboMascota";
            cboMascota.Size = new Size(158, 28);
            cboMascota.TabIndex = 12;
            // 
            // cboVeterinario
            // 
            cboVeterinario.FormattingEnabled = true;
            cboVeterinario.Location = new Point(368, 10);
            cboVeterinario.Name = "cboVeterinario";
            cboVeterinario.Size = new Size(149, 28);
            cboVeterinario.TabIndex = 12;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(58, 54);
            label5.Name = "label5";
            label5.Size = new Size(81, 23);
            label5.TabIndex = 0;
            label5.Text = "Mascota:";
            label5.TextAlign = ContentAlignment.TopRight;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(318, 12);
            label4.Name = "label4";
            label4.Size = new Size(44, 23);
            label4.TabIndex = 2;
            label4.Text = "Vet.";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(0, 12);
            label3.Name = "label3";
            label3.Size = new Size(148, 23);
            label3.TabIndex = 0;
            label3.Text = "Nom.Propietario:";
            label3.TextAlign = ContentAlignment.TopRight;
            // 
            // cboCliente
            // 
            cboCliente.FormattingEnabled = true;
            cboCliente.Location = new Point(154, 10);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(158, 28);
            cboCliente.TabIndex = 11;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.FromArgb(214, 239, 244);
            groupBox2.Controls.Add(BtnGuardar);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(txtSintomas);
            groupBox2.Controls.Add(BtnRegresar);
            groupBox2.Controls.Add(txtMotivo);
            groupBox2.Controls.Add(txtTratamiento);
            groupBox2.Controls.Add(label7);
            groupBox2.Location = new Point(6, 327);
            groupBox2.Margin = new Padding(3, 4, 3, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 4, 3, 4);
            groupBox2.Size = new Size(535, 305);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            // 
            // BtnGuardar
            // 
            BtnGuardar.BackColor = Color.White;
            BtnGuardar.BackgroundImage = Properties.Resources.guardar;
            BtnGuardar.BackgroundImageLayout = ImageLayout.Stretch;
            BtnGuardar.Location = new Point(218, 253);
            BtnGuardar.Margin = new Padding(3, 4, 3, 4);
            BtnGuardar.Name = "BtnGuardar";
            BtnGuardar.Size = new Size(55, 44);
            BtnGuardar.TabIndex = 10;
            BtnGuardar.UseVisualStyleBackColor = false;
            BtnGuardar.Click += BtnGuardar_Click;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label8.AutoSize = true;
            label8.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(51, 164);
            label8.Name = "label8";
            label8.Size = new Size(112, 23);
            label8.TabIndex = 2;
            label8.Text = "Tratamiento:";
            label8.TextAlign = ContentAlignment.TopRight;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(75, 37);
            label6.Name = "label6";
            label6.Size = new Size(88, 23);
            label6.TabIndex = 0;
            label6.Text = "Sintomas:";
            label6.TextAlign = ContentAlignment.TopRight;
            // 
            // txtSintomas
            // 
            txtSintomas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtSintomas.Location = new Point(171, 22);
            txtSintomas.Margin = new Padding(3, 4, 3, 4);
            txtSintomas.Multiline = true;
            txtSintomas.Name = "txtSintomas";
            txtSintomas.Size = new Size(329, 55);
            txtSintomas.TabIndex = 3;
            // 
            // BtnRegresar
            // 
            BtnRegresar.BackColor = Color.White;
            BtnRegresar.BackgroundImage = Properties.Resources.regresar;
            BtnRegresar.BackgroundImageLayout = ImageLayout.Stretch;
            BtnRegresar.Location = new Point(288, 253);
            BtnRegresar.Margin = new Padding(3, 4, 3, 4);
            BtnRegresar.Name = "BtnRegresar";
            BtnRegresar.Size = new Size(57, 44);
            BtnRegresar.TabIndex = 9;
            BtnRegresar.UseVisualStyleBackColor = false;
            BtnRegresar.Click += BtnRegresar_Click;
            // 
            // txtMotivo
            // 
            txtMotivo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtMotivo.Location = new Point(169, 85);
            txtMotivo.Margin = new Padding(3, 4, 3, 4);
            txtMotivo.Multiline = true;
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(331, 64);
            txtMotivo.TabIndex = 4;
            // 
            // txtTratamiento
            // 
            txtTratamiento.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtTratamiento.Location = new Point(169, 162);
            txtTratamiento.Margin = new Padding(3, 4, 3, 4);
            txtTratamiento.Multiline = true;
            txtTratamiento.Name = "txtTratamiento";
            txtTratamiento.Size = new Size(331, 71);
            txtTratamiento.TabIndex = 5;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(-6, 87);
            label7.Name = "label7";
            label7.Size = new Size(169, 23);
            label7.TabIndex = 1;
            label7.Text = "Motivo de Consulta:";
            label7.TextAlign = ContentAlignment.TopRight;
            // 
            // TablaCons
            // 
            TablaCons.BackgroundColor = SystemColors.ActiveCaption;
            TablaCons.BorderStyle = BorderStyle.None;
            TablaCons.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            TablaCons.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            TablaCons.ContextMenuStrip = contextMenuStrip1;
            TablaCons.Cursor = Cursors.Hand;
            TablaCons.Location = new Point(547, 163);
            TablaCons.Name = "TablaCons";
            TablaCons.RowHeadersWidth = 51;
            TablaCons.Size = new Size(613, 458);
            TablaCons.TabIndex = 24;
            TablaCons.CellContentClick += TablaCons_CellContentClick;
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
            // Concultas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fondo1;
            ClientSize = new Size(1210, 508);
            Controls.Add(TablaCons);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(tableLayoutPanel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Concultas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Concultas";
            WindowState = FormWindowState.Maximized;
            Load += Concultas_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)TablaCons).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private PictureBox pictureBox1;
        private Label label1;
        private GroupBox groupBox1;
        private Label label3;
        private Label label5;
        private GroupBox groupBox2;
        private Label label6;
        private TextBox txtTratamiento;
        private TextBox txtMotivo;
        private Label label7;
        private Label label8;
        private TextBox txtSintomas;
        private Button BtnRegresar;
        private Button BtnGuardar;
        private ComboBox cboVeterinario;
        private ComboBox cboCliente;
        private Label label4;
        private ComboBox cboMascota;
        private DataGridView TablaCons;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem editarToolStripMenuItem;
        private ToolStripMenuItem eliminarToolStripMenuItem;
    }
}