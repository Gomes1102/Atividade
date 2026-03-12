namespace Atividade4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnGerar_Click(object sender, EventArgs e)
        {
            int a,resultado,i;
           
            a=Convert.ToInt32(textNumero.Text);
            
            for( i = 1; i< 11; i++)
            {
                resultado = a * i;
               Multiplicador.Items.Add(($"{a}*{i}={resultado}"));
               
            }
        }
    }
}
