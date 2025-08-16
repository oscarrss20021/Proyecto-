namespace Calculadora2
{
    public partial class Form1 : Form
    {


        private double valor1;
        private double valor2;
        private double resultado;

        private int operacion;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //numero1
            tbDisplay.Text = tbDisplay.Text + "1";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //numero2
            tbDisplay.Text = tbDisplay.Text + "2";

        }

        private void button3_Click(object sender, EventArgs e)
        {
            //numero3
            tbDisplay.Text = tbDisplay.Text + "3";

        }

        private void button10_Click(object sender, EventArgs e)
        {
            //boton suma
            operacion = 1;
            valor1 = Convert.ToDouble(tbDisplay.Text);
            tbDisplay.Text = "";


        }

        private void button4_Click(object sender, EventArgs e)
        {
            //numero4
            tbDisplay.Text = tbDisplay.Text + "4";

        }

        private void button5_Click(object sender, EventArgs e)
        {
            //numero5
            tbDisplay.Text = tbDisplay.Text + "5";

        }

        private void button6_Click(object sender, EventArgs e)
        {
            //numero6
            tbDisplay.Text = tbDisplay.Text + "6";

        }

        private void button11_Click(object sender, EventArgs e)
        {
            //boton resta
            operacion = 2;
            valor2 = Convert.ToDouble(tbDisplay.Text);
            tbDisplay.Text = "";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            //numero7
            tbDisplay.Text = tbDisplay.Text + "7";

        }

        private void button8_Click(object sender, EventArgs e)
        {
            //numero8
            tbDisplay.Text = tbDisplay.Text + "8";

        }

        private void button9_Click(object sender, EventArgs e)
        {
            //numero9
            tbDisplay.Text = tbDisplay.Text + "9";

        }

        private void button12_Click(object sender, EventArgs e)
        {
            //boton division
            operacion = 4;
            valor1 = Convert.ToDouble(tbDisplay.Text);
            tbDisplay.Text = "";
        }

        private void button15_Click(object sender, EventArgs e)
        {
            //boton borrar
        }

        private void button14_Click(object sender, EventArgs e)
        {
            //boton limpiar
            tbDisplay.Text = "";
        }

        private void button13_Click(object sender, EventArgs e)
        {
            //boton multi
            operacion = 3;
            valor1 = Convert.ToDouble(tbDisplay.Text);
            tbDisplay.Text = "";
        }

        private void button16_Click(object sender, EventArgs e)
        {
            //boton apagar
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            //barra display

        }

        private void btn0_Click(object sender, EventArgs e)
        {
            //numero 0
            tbDisplay.Text = tbDisplay.Text + "0";

        }

        private void btnPunto_Click(object sender, EventArgs e)
        {
            //boton punto
            tbDisplay.Text=tbDisplay.Text + ".";
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            //boton igual
            valor2 = Convert.ToDouble(tbDisplay.Text);
            switch (operacion)
            {

                case 1:
                    resultado = valor1 + valor2;
                    break;
                case 2:
                    resultado = valor1 - valor2;
                    break;
                case 3:
                    resultado = valor1 * valor2;
                    break;
                case 4:
                    
                    resultado = valor1/ valor2;
                    break;

            }
            


            tbDisplay.Text =resultado.ToString();
        }
    }
}
