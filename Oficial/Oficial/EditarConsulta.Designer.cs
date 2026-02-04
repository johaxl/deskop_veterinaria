namespace Oficial
{
    partial class EditarConsulta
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
            BtnGuardar = new Button();
            label8 = new Label();
            label6 = new Label();
            txtSintomas = new TextBox();
            BtnRegresar = new Button();
            txtMotivo = new TextBox();
            txtTratamiento = new TextBox();
            label7 = new Label();
            groupBox1 = new GroupBox();
            cboMascota = new ComboBox();
            cboVeterinario = new ComboBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            cboCliente = new ComboBox();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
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
            groupBox2.Location = new Point(131, 202);
            groupBox2.Margin = new Padding(3, 4, 3, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 4, 3, 4);
            groupBox2.Size = new Size(535, 305);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            // 
            // BtnGuardar
            // 
            BtnGuardar.BackColor = Color.White;
            BtnGuardar.BackgroundImage = Properties.Resources.guardar;
            BtnGuardar.BackgroundImageLayout = ImageLayout.Stretch;
            BtnGuardar.Location = new Point(209, 215);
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
            label8.Location = new Point(51, 165);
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
            label6.Location = new Point(75, 38);
            label6.Name = "label6";
            label6.Size = new Size(88, 23);
            label6.TabIndex = 0;
            label6.Text = "Sintomas:";
            label6.TextAlign = ContentAlignment.TopRight;
            // 
            // txtSintomas
            // 
            txtSintomas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtSintomas.Location = new Point(169, 36);
            txtSintomas.Margin = new Padding(3, 4, 3, 4);
            txtSintomas.Multiline = true;
            txtSintomas.Name = "txtSintomas";
            txtSintomas.Size = new Size(257, 38);
            txtSintomas.TabIndex = 3;
            // 
            // BtnRegresar
            // 
            BtnRegresar.BackColor = Color.White;
            BtnRegresar.BackgroundImage = Properties.Resources.regresar;
            BtnRegresar.BackgroundImageLayout = ImageLayout.Stretch;
            BtnRegresar.Location = new Point(285, 215);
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
            txtMotivo.Location = new Point(169, 152);
            txtMotivo.Margin = new Padding(3, 4, 3, 4);
            txtMotivo.Multiline = true;
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(257, 36);
            txtMotivo.TabIndex = 4;
            // 
            // txtTratamiento
            // 
            txtTratamiento.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtTratamiento.Location = new Point(169, 82);
            txtTratamiento.Margin = new Padding(3, 4, 3, 4);
            txtTratamiento.Multiline = true;
            txtTratamiento.Name = "txtTratamiento";
            txtTratamiento.Size = new Size(257, 52);
            txtTratamiento.TabIndex = 5;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Font = new Font("Trebuchet MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(-6, 88);
            label7.Name = "label7";
            label7.Size = new Size(169, 23);
            label7.TabIndex = 1;
            label7.Text = "Motivo de Consulta:";
            label7.TextAlign = ContentAlignment.TopRight;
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
            groupBox1.Location = new Point(131, 13);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(537, 161);
            groupBox1.TabIndex = 3;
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
            label5.Location = new Point(58, 55);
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
            label4.Location = new Point(318, 13);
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
            label3.Location = new Point(0, 13);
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
            // EditarConsulta
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fondo1;
            ClientSize = new Size(805, 520);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "EditarConsulta";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EditarConsulta";
            Load += EditarConsulta_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private Button BtnGuardar;
        private Label label8;
        private Label label6;
        private TextBox txtSintomas;
        private Button BtnRegresar;
        private TextBox txtMotivo;
        private TextBox txtTratamiento;
        private Label label7;
        private GroupBox groupBox1;
        private ComboBox cboMascota;
        private ComboBox cboVeterinario;
        private Label label5;
        private Label label4;
        private Label label3;
        private ComboBox cboCliente;
    }
}