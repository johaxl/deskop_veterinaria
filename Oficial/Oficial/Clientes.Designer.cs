namespace Oficial;

partial class Clientes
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
        tableLayoutPanel2 = new TableLayoutPanel();
        txtBuscar = new TextBox();
        button5 = new Button();
        TablaCli = new DataGridView();
        contextMenuStrip1 = new ContextMenuStrip(components);
        editarToolStripMenuItem = new ToolStripMenuItem();
        eliminarToolStripMenuItem = new ToolStripMenuItem();
        tableLayoutPanel1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        groupBox1.SuspendLayout();
        tableLayoutPanel2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)TablaCli).BeginInit();
        contextMenuStrip1.SuspendLayout();
        SuspendLayout();
        // 
        // tableLayoutPanel1
        // 
        tableLayoutPanel1.BackColor = Color.Transparent;
        tableLayoutPanel1.ColumnCount = 2;
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 947F));
        tableLayoutPanel1.Controls.Add(pictureBox1, 0, 0);
        tableLayoutPanel1.Controls.Add(label1, 1, 0);
        tableLayoutPanel1.Location = new Point(0, 16);
        tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
        tableLayoutPanel1.Name = "tableLayoutPanel1";
        tableLayoutPanel1.RowCount = 1;
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tableLayoutPanel1.Size = new Size(1182, 133);
        tableLayoutPanel1.TabIndex = 0;
        // 
        // pictureBox1
        // 
        pictureBox1.Image = Properties.Resources.icono;
        pictureBox1.Location = new Point(3, 4);
        pictureBox1.Margin = new Padding(3, 4, 3, 4);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new Size(227, 125);
        pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        pictureBox1.TabIndex = 0;
        pictureBox1.TabStop = false;
        // 
        // label1
        // 
        label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        label1.AutoSize = true;
        label1.Font = new Font("Trebuchet MS", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label1.ForeColor = SystemColors.ActiveCaptionText;
        label1.Location = new Point(238, 0);
        label1.Name = "label1";
        label1.Size = new Size(941, 133);
        label1.TabIndex = 1;
        label1.Text = "Registro de Clientes";
        label1.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // groupBox1
        // 
        groupBox1.BackColor = Color.FromArgb(214, 239, 244);
        groupBox1.BackgroundImageLayout = ImageLayout.Center;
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
        groupBox1.Location = new Point(0, 224);
        groupBox1.Margin = new Padding(3, 4, 3, 4);
        groupBox1.Name = "groupBox1";
        groupBox1.Padding = new Padding(3, 4, 3, 4);
        groupBox1.Size = new Size(357, 396);
        groupBox1.TabIndex = 1;
        groupBox1.TabStop = false;
        groupBox1.Text = "Datos del Cliente";
        // 
        // txtdircli
        // 
        txtdircli.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        txtdircli.Location = new Point(85, 244);
        txtdircli.Margin = new Padding(3, 4, 3, 4);
        txtdircli.Multiline = true;
        txtdircli.Name = "txtdircli";
        txtdircli.Size = new Size(214, 44);
        txtdircli.TabIndex = 13;
        // 
        // label8
        // 
        label8.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        label8.AutoSize = true;
        label8.Location = new Point(6, 248);
        label8.Name = "label8";
        label8.Size = new Size(78, 20);
        label8.TabIndex = 12;
        label8.Text = "Direccion:";
        // 
        // BtnRegresar
        // 
        BtnRegresar.Anchor = AnchorStyles.None;
        BtnRegresar.BackColor = SystemColors.ButtonHighlight;
        BtnRegresar.BackgroundImage = Properties.Resources.regresar;
        BtnRegresar.BackgroundImageLayout = ImageLayout.Stretch;
        BtnRegresar.Location = new Point(178, 308);
        BtnRegresar.Margin = new Padding(3, 4, 3, 4);
        BtnRegresar.Name = "BtnRegresar";
        BtnRegresar.Size = new Size(52, 44);
        BtnRegresar.TabIndex = 22;
        BtnRegresar.UseVisualStyleBackColor = false;
        BtnRegresar.Click += BtnRegresar_Click;
        // 
        // txttelcli
        // 
        txttelcli.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        txttelcli.Location = new Point(85, 202);
        txttelcli.Margin = new Padding(3, 4, 3, 4);
        txttelcli.Name = "txttelcli";
        txttelcli.Size = new Size(214, 27);
        txttelcli.TabIndex = 11;
        // 
        // label7
        // 
        label7.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        label7.AutoSize = true;
        label7.Location = new Point(14, 206);
        label7.Name = "label7";
        label7.Size = new Size(74, 20);
        label7.TabIndex = 10;
        label7.Text = "Telefono:";
        // 
        // label6
        // 
        label6.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        label6.AutoSize = true;
        label6.Location = new Point(14, 49);
        label6.Name = "label6";
        label6.Size = new Size(100, 20);
        label6.TabIndex = 8;
        label6.Text = "Num.Cliente:";
        // 
        // txtcedcli
        // 
        txtcedcli.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        txtcedcli.Location = new Point(85, 161);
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
        BtnGuardar.Location = new Point(105, 308);
        BtnGuardar.Margin = new Padding(3, 4, 3, 4);
        BtnGuardar.Name = "BtnGuardar";
        BtnGuardar.Size = new Size(52, 44);
        BtnGuardar.TabIndex = 19;
        BtnGuardar.UseVisualStyleBackColor = false;
        BtnGuardar.Click += BtnGuardar_Click;
        // 
        // label4
        // 
        label4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        label4.AutoSize = true;
        label4.Location = new Point(14, 165);
        label4.Name = "label4";
        label4.Size = new Size(60, 20);
        label4.TabIndex = 4;
        label4.Text = "Cédula:";
        // 
        // txtapecli
        // 
        txtapecli.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        txtapecli.Location = new Point(84, 119);
        txtapecli.Margin = new Padding(3, 4, 3, 4);
        txtapecli.Name = "txtapecli";
        txtapecli.Size = new Size(215, 27);
        txtapecli.TabIndex = 3;
        // 
        // label3
        // 
        label3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        label3.AutoSize = true;
        label3.Location = new Point(13, 123);
        label3.Name = "label3";
        label3.Size = new Size(71, 20);
        label3.TabIndex = 2;
        label3.Text = "Apellido:";
        // 
        // txtnomcli
        // 
        txtnomcli.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        txtnomcli.Location = new Point(85, 84);
        txtnomcli.Margin = new Padding(3, 4, 3, 4);
        txtnomcli.Name = "txtnomcli";
        txtnomcli.Size = new Size(214, 27);
        txtnomcli.TabIndex = 1;
        // 
        // label2
        // 
        label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        label2.AutoSize = true;
        label2.Location = new Point(14, 88);
        label2.Name = "label2";
        label2.Size = new Size(71, 20);
        label2.TabIndex = 0;
        label2.Text = "Nombre:";
        // 
        // tableLayoutPanel2
        // 
        tableLayoutPanel2.BackColor = Color.Transparent;
        tableLayoutPanel2.ColumnCount = 2;
        tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.3109541F));
        tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 85.68905F));
        tableLayoutPanel2.Controls.Add(txtBuscar, 1, 0);
        tableLayoutPanel2.Controls.Add(button5, 0, 0);
        tableLayoutPanel2.Location = new Point(6, 157);
        tableLayoutPanel2.Margin = new Padding(3, 4, 3, 4);
        tableLayoutPanel2.Name = "tableLayoutPanel2";
        tableLayoutPanel2.RowCount = 1;
        tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tableLayoutPanel2.Size = new Size(351, 59);
        tableLayoutPanel2.TabIndex = 3;
        // 
        // txtBuscar
        // 
        txtBuscar.Location = new Point(53, 4);
        txtBuscar.Margin = new Padding(3, 4, 3, 4);
        txtBuscar.Multiline = true;
        txtBuscar.Name = "txtBuscar";
        txtBuscar.Size = new Size(160, 31);
        txtBuscar.TabIndex = 1;
        // 
        // button5
        // 
        button5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        button5.BackgroundImage = Properties.Resources.buscar;
        button5.BackgroundImageLayout = ImageLayout.Zoom;
        button5.Location = new Point(3, 4);
        button5.Margin = new Padding(3, 4, 3, 4);
        button5.Name = "button5";
        button5.Size = new Size(44, 51);
        button5.TabIndex = 0;
        button5.UseVisualStyleBackColor = true;
        button5.Click += button5_Click;
        // 
        // TablaCli
        // 
        TablaCli.BackgroundColor = SystemColors.ActiveCaption;
        TablaCli.BorderStyle = BorderStyle.None;
        TablaCli.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        TablaCli.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        TablaCli.ContextMenuStrip = contextMenuStrip1;
        TablaCli.Cursor = Cursors.Hand;
        TablaCli.Location = new Point(368, 162);
        TablaCli.Name = "TablaCli";
        TablaCli.RowHeadersWidth = 51;
        TablaCli.Size = new Size(1228, 555);
        TablaCli.TabIndex = 23;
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
        // Clientes
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackgroundImage = Properties.Resources.fondo1;
        ClientSize = new Size(1210, 508);
        Controls.Add(TablaCli);
        Controls.Add(tableLayoutPanel2);
        Controls.Add(groupBox1);
        Controls.Add(tableLayoutPanel1);
        Margin = new Padding(3, 4, 3, 4);
        Name = "Clientes";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Inicio";
        WindowState = FormWindowState.Maximized;
        tableLayoutPanel1.ResumeLayout(false);
        tableLayoutPanel1.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        groupBox1.ResumeLayout(false);
        groupBox1.PerformLayout();
        tableLayoutPanel2.ResumeLayout(false);
        tableLayoutPanel2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)TablaCli).EndInit();
        contextMenuStrip1.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel tableLayoutPanel1;
    private PictureBox pictureBox1;
    private Label label1;
    private GroupBox groupBox1;
    private TextBox txtapecli;
    private Label label3;
    private TextBox txtnomcli;
    private Label label2;
    private Label label6;
    private TextBox txtcedcli;
    private Label label4;
    private TextBox txtdircli;
    private Label label8;
    private TextBox txttelcli;
    private Label label7;
    private TableLayoutPanel tableLayoutPanel2;
    private Button button5;
    private TextBox txtBuscar;
    private Button BtnRegresar;
    private Button BtnGuardar;
    private DataGridView TablaCli;
    private ContextMenuStrip contextMenuStrip1;
    private ToolStripMenuItem editarToolStripMenuItem;
    private ToolStripMenuItem eliminarToolStripMenuItem;
}