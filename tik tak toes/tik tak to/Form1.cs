using System.Security.Cryptography.X509Certificates;

namespace tik_tak_to
{

    public partial class Form1 : Form
    {
        bool player = false;
        // true is O
        int pp = 0;
        void win(string thing)
        {


            for (int i = 0; i < 3; i++)
            {
                if (toes[1, i].Text == thing && toes[0, i].Text == thing && toes[2, i].Text == thing)
                {
                    MessageBox.Show($"{thing} won");
                    pp++;
                }
            }
            for (int i = 0; i < 3; i++)
            {
                if (toes[i, 0].Text == thing && toes[i, 1].Text == thing && toes[i, 2].Text == thing)
                {
                    MessageBox.Show($"{thing} won");
                    pp++;
                }
            }
            if (toes[0, 0].Text == thing && toes[1, 1].Text == thing && toes[2, 2].Text == thing)
            {
                MessageBox.Show($"{thing} won");
                pp++;
            }
            if (toes[0, 2].Text == thing && toes[1, 1].Text == thing && toes[2, 0].Text == thing)
            {
                MessageBox.Show($"{thing} won");
                pp++;
            }
        }
        // false is X
        int clix = 0;
        public Form1()
        {
            InitializeComponent();
        }
        Button[,] toes = new Button[3, 3];
        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < 9; i++)
            {
                Button b1 = new Button();
                Controls.Add(b1);
                b1.Location = new Point((i / 3) * 100, (i % 3) * 100);
                toes[i / 3, i % 3] = b1;
                b1.Text = "_";
                b1.Click += butonedPrased;
                //button.Tag = new Point((i / 3) * 200, (i % 3) * 200);
            }
        }

        private void butonedPrased(object sender, EventArgs e)
        {
            Button butin = (Button)sender;
            if (player == false && butin.Text == "_")
            {
                butin.Text = "X";
                player = true;
                clix++;
            }
            else if (butin.Text == "_")
            {
                butin.Text = "O";
                player = false;
                clix++;
            }
            win("X");
            win("O");
            if (clix == 9 && pp == 0)
            {

                    MessageBox.Show("tie");

            }





        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void reset_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 3; i++)
            {
                for (int l = 0; l < 3; l++)
                {
                    toes[i, l].Text = "_";
                }

            }
            clix = 0;
            pp = 0;
             
        }
    }
}