namespace Atividade
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double a,b;
            a = Convert.ToDouble(textbox1.Text);
            b= (a* 9 / 5) +32;
            textBox2.Text=(b).ToString();



        }
    }
}
