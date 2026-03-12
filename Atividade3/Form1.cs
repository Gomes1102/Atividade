namespace Atividade3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double a, b, c;
            a = Convert.ToDouble(txtDistancia.Text);
            b = 0.50;
            c = 0.45;
            if (a>200)
            {
                a = a*b;
                txtDistancia.Text =(a).ToString();
            } 
            else
            {
                a = a * c;
                txtDistancia.Text = (a).ToString();
            }
        }
    }
}
