namespace atividade2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double a, b;
            a = Convert.ToDouble(txtDolar.Text);
            b = (a * 5.21);
            txtCotacao.Text = (b).ToString();
        }
    }
}
