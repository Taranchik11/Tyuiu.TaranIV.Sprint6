using Tyuiu.TaranIV.Sprint6.Task0.V10.Lib;

namespace Tyuiu.TaranIV.Sprint6.Task0.V10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            int x = 2;
            double result;
            result = ds.Calculate(x);
            textBoxResult_TaranIV.Text = result.ToString("F3");
        }


        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void textBoxCondition_TaranIV_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            
        }
    }
}
