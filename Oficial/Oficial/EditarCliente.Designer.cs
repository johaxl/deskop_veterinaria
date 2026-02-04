namespace Oficial
{
    partial class EditarCliente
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
            groupBox1 = new GroupBox();
            button1 = new Button();
            button2 = new Button();
            NumClie = new Label();
            txtdircli = new TextBox();
            label8 = new Label();
            BtnRegresar = new Button();
            txttelcli = new TextBox();
            label7 = new Label();
            label6 = new Label();
            txtcedcli = new TextBox();
            BtnGuardar = new Button();
            label4 = new Label();
            txtapecli = new TextBox();
            label3 = new Label();
            txtnomcli = new TextBox();
            label2 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(214, 239, 244);
            groupBox1.BackgroundImageLayout = ImageLayout.Center;
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(NumClie);
            groupBox1.Controls.Add(txtdircli);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(BtnRegresar);
            groupBox1.Controls.Add(txttelcli);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtcedcli);
            groupBox1.Controls.Add(BtnGuardar);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtapecli);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtnomcli);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(0, -1);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(366, 412);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del Cliente";
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.None;
            button1.BackColor = SystemColors.ButtonHighlight;
            button1.BackgroundImage = Properties.Resources.regresar;
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.Location = new Point(193, 328);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(52, 44);
            button1.TabIndex = 25;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.None;
            button2.BackColor = SystemColors.ButtonHighlight;
            button2.BackgroundImage = Properties.Resources.guardar;
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.Location = new Point(120, 328);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Size = new Size(52, 44);
            button2.TabIndex = 24;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // NumClie
            // 
            NumClie.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            NumClie.AutoSize = true;
            NumClie.Location = new Point(120, 50);
            NumClie.Name = "NumClie";
            NumClie.Size = new Size(0, 20);
            NumClie.TabIndex = 23;
            // 
            // txtdircli
            // 
            txtdircli.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            txtdircli.Location = new Point(85, 245);
            txtdircli.Margin = new Padding(3, 4, 3, 4);
            txtdircli.Multiline = true;
            txtdircli.Name = "txtdircli";
            txtdircli.Size = new Size(214, 66);
            txtdircli.TabIndex = 13;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label8.AutoSize = true;
            label8.Location = new Point(6, 249);
            label8.Name = "label8";
            label8.Size = new Size(78, 20);
            label8.TabIndex = 12;
            label8.Text = "Dirección:";
            // 
            // BtnRegresar
            // 
            BtnRegresar.Anchor = AnchorStyles.None;
            BtnRegresar.BackColor = SystemColors.ButtonHighlight;
            BtnRegresar.BackgroundImage = Properties.Resources.regresar;
            BtnRegresar.BackgroundImageLayout = ImageLayout.Stretch;
            BtnRegresar.Location = new Point(261, 464);
            BtnRegresar.Margin = new Padding(3, 4, 3, 4);
            BtnRegresar.Name = "BtnRegresar";
            BtnRegresar.Size = new Size(52, 44);
            BtnRegresar.TabIndex = 22;
            BtnRegresar.UseVisualStyleBackColor = false;
            // 
            // txttelcli
            // 
            txttelcli.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            txttelcli.Location = new Point(85, 203);
            txttelcli.Margin = new Padding(3, 4, 3, 4);
            txttelcli.Name = "txttelcli";
            txttelcli.Size = new Size(214, 27);
            txttelcli.TabIndex = 11;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label7.AutoSize = true;
            label7.Location = new Point(14, 207);
            label7.Name = "label7";
            label7.Size = new Size(74, 20);
            label7.TabIndex = 10;
            label7.Text = "Teléfono:";
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label6.AutoSize = true;
            label6.Location = new Point(14, 50);
            label6.Name = "label6";
            label6.Size = new Size(100, 20);
            label6.TabIndex = 8;
            label6.Text = "Num.Cliente:";
            // 
            // txtcedcli
            // 
            txtcedcli.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            txtcedcli.Location = new Point(85, 162);
            txtcedcli.Margin = new Padding(3, 4, 3, 4);
            txtcedcli.Name = "txtcedcli";
            txtcedcli.Size = new Size(214, 27);
            txtcedcli.TabIndex = 5;
            // 
            // BtnGuardar
            // 
            BtnGuardar.Anchor = AnchorStyles.None;
            BtnGuardar.BackColor = SystemColors.ButtonHighlight;
            BtnGuardar.BackgroundImage = Properties.Resources.guardar;
            BtnGuardar.BackgroundImageLayout = ImageLayout.Stretch;
            BtnGuardar.Location = new Point(188, 464);
            BtnGuardar.Margin = new Padding(3, 4, 3, 4);
            BtnGuardar.Name = "BtnGuardar";
            BtnGuardar.Size = new Size(52, 44);
            BtnGuardar.TabIndex = 19;
            BtnGuardar.UseVisualStyleBackColor = false;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label4.AutoSize = true;
            label4.Location = new Point(14, 166);
            label4.Name = "label4";
            label4.Size = new Size(60, 20);
            label4.TabIndex = 4;
            label4.Text = "Cédula:";
            // 
            // txtapecli
            // 
            txtapecli.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            txtapecli.Location = new Point(84, 120);
            txtapecli.Margin = new Padding(3, 4, 3, 4);
            txtapecli.Name = "txtapecli";
            txtapecli.Size = new Size(215, 27);
            txtapecli.TabIndex = 3;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label3.AutoSize = true;
            label3.Location = new Point(13, 124);
            label3.Name = "label3";
            label3.Size = new Size(71, 20);
            label3.TabIndex = 2;
            label3.Text = "Apellido:";
            // 
            // txtnomcli
            // 
            txtnomcli.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            txtnomcli.Location = new Point(85, 85);
            txtnomcli.Margin = new Padding(3, 4, 3, 4);
            txtnomcli.Name = "txtnomcli";
            txtnomcli.Size = new Size(214, 27);
            txtnomcli.TabIndex = 1;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Location = new Point(14, 89);
            label2.Name = "label2";
            label2.Size = new Size(71, 20);
            label2.TabIndex = 0;
            label2.Text = "Nombre:";
            // 
            // EditarCliente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(361, 405);
            Controls.Add(groupBox1);
            Name = "EditarCliente";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EditarCliente";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label NumClie;
        private TextBox txtdircli;
        private Label label8;
        private Button BtnRegresar;
        private TextBox txttelcli;
        private Label label7;
        private Label label6;
        private TextBox txtcedcli;
        private Button BtnGuardar;
        private Label label4;
        private TextBox txtapecli;
        private Label label3;
        private TextBox txtnomcli;
        private Label label2;
        private Button button1;
        private Button button2;
    }
}