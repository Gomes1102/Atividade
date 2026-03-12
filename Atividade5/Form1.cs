namespace Atividade5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pessoa cadastro = new pessoa();
            Lista_De_Pessoas.Items.Add(cadastro);
            
        }
    }
}
