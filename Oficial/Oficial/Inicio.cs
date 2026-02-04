namespace Oficial
{
    public partial class Inicio : Form
    {
        public Inicio()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var cat = new Clientes();
            cat.Show();
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            var cat = new Clientes();
            cat.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var cat = new Mascotas();
            cat.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var cat = new Concultas();
            cat.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var cat = new Veterinarios();
            cat.Show();
            this.Hide();
        }
    }
}
