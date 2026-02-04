namespace Oficial
{
    partial class EditarMascota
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
            groupBox2 = new GroupBox();
            btnGuardar = new Button();
            button1 = new Button();
            btnImage = new Button();
            cboCliente = new ComboBox();
            pictureBox1 = new PictureBox();
            txtCaracteristicas = new TextBox();
            cboSexo = new ComboBox();
            label11 = new Label();
            label12 = new Label();
            dtFechaNacimiento = new DateTimePicker();
            txtRaza = new TextBox();
            label9 = new Label();
            txtEspecie = new TextBox();
            txtNombre = new TextBox();
            label8 = new Label();
            label10 = new Label();
            label7 = new Label();
            label6 = new Label();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.FromArgb(214, 239, 244);
            groupBox2.Controls.Add(btnGuardar);
            groupBox2.Controls.Add(button1);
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
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(0, 2);
            groupBox2.Margin = new Padding(3, 4, 3, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 4, 3, 4);
            groupBox2.Size = new Size(543, 431);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Datos de la Mascota";
            // 
            // btnGuardar
            // 
            btnGuardar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGuardar.BackColor = SystemColors.ButtonHighlight;
            btnGuardar.BackgroundImage = Properties.Resources.guardar;
            btnGuardar.BackgroundImageLayout = ImageLayout.Zoom;
            btnGuardar.Location = new Point(156, 326);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(59, 42);
            btnGuardar.TabIndex = 20;
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.BackColor = SystemColors.ButtonHighlight;
            button1.BackgroundImage = Properties.Resources.regresar;
            button1.BackgroundImageLayout = ImageLayout.Zoom;
            button1.Location = new Point(221, 326);
            button1.Name = "button1";
            button1.Size = new Size(57, 42);
            button1.TabIndex = 18;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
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
            // cboCliente
            // 
            cboCliente.FormattingEnabled = true;
            cboCliente.Location = new Point(128, 26);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new Size(151, 30);
            cboCliente.TabIndex = 16;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(285, 33);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(125, 152);
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            // 
            // txtCaracteristicas
            // 
            txtCaracteristicas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtCaracteristicas.Location = new Point(128, 272);
            txtCaracteristicas.Margin = new Padding(3, 4, 3, 4);
            txtCaracteristicas.Name = "txtCaracteristicas";
            txtCaracteristicas.Size = new Size(254, 26);
            txtCaracteristicas.TabIndex = 12;
            // 
            // cboSexo
            // 
            cboSexo.FormattingEnabled = true;
            cboSexo.Location = new Point(127, 158);
            cboSexo.Name = "cboSexo";
            cboSexo.Size = new Size(151, 30);
            cboSexo.TabIndex = 13;
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label11.AutoSize = true;
            label11.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(0, 0, 64);
            label11.Location = new Point(-2, 275);
            label11.Name = "label11";
            label11.Size = new Size(132, 23);
            label11.TabIndex = 0;
            label11.Text = "Características:";
            label11.TextAlign = ContentAlignment.TopCenter;
            // 
            // label12
            // 
            label12.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label12.AutoSize = true;
            label12.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.FromArgb(0, 0, 64);
            label12.Location = new Point(70, 162);
            label12.Name = "label12";
            label12.Size = new Size(54, 23);
            label12.TabIndex = 0;
            label12.Text = "Sexo:";
            label12.TextAlign = ContentAlignment.TopRight;
            // 
            // dtFechaNacimiento
            // 
            dtFechaNacimiento.Location = new Point(200, 233);
            dtFechaNacimiento.Margin = new Padding(3, 4, 3, 4);
            dtFechaNacimiento.Name = "dtFechaNacimiento";
            dtFechaNacimiento.Size = new Size(182, 26);
            dtFechaNacimiento.TabIndex = 1;
            // 
            // txtRaza
            // 
            txtRaza.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtRaza.Location = new Point(127, 122);
            txtRaza.Margin = new Padding(3, 4, 3, 4);
            txtRaza.Name = "txtRaza";
            txtRaza.Size = new Size(151, 26);
            txtRaza.TabIndex = 11;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label9.AutoSize = true;
            label9.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.FromArgb(0, 0, 64);
            label9.Location = new Point(5, 236);
            label9.Name = "label9";
            label9.Size = new Size(189, 23);
            label9.TabIndex = 0;
            label9.Text = "Fecha de Nacimiento: ";
            label9.TextAlign = ContentAlignment.TopCenter;
            // 
            // txtEspecie
            // 
            txtEspecie.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtEspecie.Location = new Point(127, 92);
            txtEspecie.Margin = new Padding(3, 4, 3, 4);
            txtEspecie.Name = "txtEspecie";
            txtEspecie.Size = new Size(151, 26);
            txtEspecie.TabIndex = 10;
            // 
            // txtNombre
            // 
            txtNombre.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtNombre.Location = new Point(127, 60);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(151, 26);
            txtNombre.TabIndex = 9;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label8.AutoSize = true;
            label8.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.FromArgb(0, 0, 64);
            label8.Location = new Point(47, 92);
            label8.Name = "label8";
            label8.Size = new Size(77, 23);
            label8.TabIndex = 0;
            label8.Text = "Especie:";
            label8.TextAlign = ContentAlignment.TopRight;
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label10.AutoSize = true;
            label10.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.FromArgb(0, 0, 64);
            label10.Location = new Point(71, 122);
            label10.Name = "label10";
            label10.Size = new Size(53, 23);
            label10.TabIndex = 0;
            label10.Text = "Raza:";
            label10.TextAlign = ContentAlignment.TopRight;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(0, 0, 64);
            label7.Location = new Point(47, 60);
            label7.Name = "label7";
            label7.Size = new Size(79, 23);
            label7.TabIndex = 0;
            label7.Text = "Nombre:";
            label7.TextAlign = ContentAlignment.TopRight;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(0, 0, 64);
            label6.Location = new Point(57, 33);
            label6.Name = "label6";
            label6.Size = new Size(73, 23);
            label6.TabIndex = 0;
            label6.Text = "Cliente:";
            label6.TextAlign = ContentAlignment.TopCenter;
            // 
            // EditarMascota
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(447, 429);
            Controls.Add(groupBox2);
            Name = "EditarMascota";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EditarMascota";
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private Button btnImage;
        private ComboBox cboCliente;
        private PictureBox pictureBox1;
        private TextBox txtCaracteristicas;
        private ComboBox cboSexo;
        private Label label11;
        private Label label12;
        private DateTimePicker dtFechaNacimiento;
        private TextBox txtRaza;
        private Label label9;
        private TextBox txtEspecie;
        private TextBox txtNombre;
        private Label label8;
        private Label label10;
        private Label label7;
        private Label label6;
        private Button button1;
        private Button btnGuardar;
    }
}