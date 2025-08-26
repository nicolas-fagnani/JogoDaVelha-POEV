namespace Projeto1_JogoVelha
{
    public partial class Form1 : Form
    {
        int cont = 0, Vx = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void buttonJogada_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;

            if (b.Text == "")
            {
                if (cont % 2 == 0)
                {
                    b.Text = "X";
                }
                else
                {
                    b.Text = "O";
                }

                ConfereVencedor();

                cont++;
            }
        }
        private void buttonReiniciar_Click(object sender, EventArgs e)
        {
            foreach (var control in Controls)
            {
                if (control is Button)
                {
                    var btn = (Button)control;

                    if (btn.Name != "button10")
                    {
                        btn.Text = "";
                    }
                }
            }

            cont = 0;
        }

        private void ConfereVencedor()
        {
            string jogador;

            if (cont % 2 == 0)
            {
                jogador = "X";
            }
            else
            {
                jogador = "O";
            }

            if (button1.Text != "" && button1.Text == button2.Text && button1.Text == button3.Text)
            {
                MessageBox.Show("Ganhador: " + jogador);
            }
            else if (button4.Text != "" && button4.Text == button5.Text && button4.Text == button6.Text)
            {
                MessageBox.Show("Ganhador: " + jogador);
            }
            else if (button7.Text != "" && button7.Text == button8.Text && button7.Text == button9.Text)
            {
                MessageBox.Show("Ganhador: " + jogador);
            }
            else if (button1.Text != "" && button1.Text == button4.Text && button1.Text == button7.Text)
            {
                MessageBox.Show("Ganhador: " + jogador);
            }
            else if (button2.Text != "" && button2.Text == button5.Text && button2.Text == button8.Text)
            {
                MessageBox.Show("Ganhador: " + jogador);
            }
            else if (button3.Text != "" && button3.Text == button6.Text && button3.Text == button9.Text)
            {
                MessageBox.Show("Ganhador: " + jogador);
            }
            else if (button1.Text != "" && button1.Text == button5.Text && button1.Text == button9.Text)
            {
                MessageBox.Show("Ganhador: " + jogador);
            }
            else if (button3.Text != "" && button3.Text == button5.Text && button3.Text == button7.Text)
            {
                MessageBox.Show("Ganhador: " + jogador);
            }
            else
            {
                if (cont >= 8)
                {
                    MessageBox.Show("Empate!");
                }
            }
        }

        private void buttonZerar_Click(object sender, EventArgs e)
        {
            if(label3.Text != "0")
            {
                label3.Text = "0";
            }
            if(label4.Text != "0")
            {
                label4.Text = "0";
            }
        }
    }
}
