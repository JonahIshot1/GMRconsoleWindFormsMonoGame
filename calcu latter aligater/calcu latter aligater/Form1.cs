using System.Runtime.ExceptionServices;
using System.Xml.Schema;

namespace calcu_latter_aligater
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Button[,] numbs = new Button[4, 4];
        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < 16; i++)
            {
                Button b1 = new Button();
                Controls.Add(b1);
                b1.Location = new Point((i / 4) * 100, (i % 4) * 100);
                numbs[i / 4, i % 4] = b1;
                if (i < 9)
                {
                    b1.Text = $"{i + 1}";
                }
                else if (i == 9)
                {
                    b1.Text = "0";

                }
                else if (i == 10)
                {
                    b1.Text = "+";

                }
                else if (i == 11)
                {
                    b1.Text = "*";
                }
                else if (i == 12)
                {
                    b1.Text = "/";

                }
                else if (i == 13)
                {
                    b1.Text = "-";
                }
                else if (i == 14)
                {
                    b1.Text = "=";

                }
                else if (i == 15)
                {
                    b1.Text = "Reset";
                }

                b1.Click += butonedPrased;
            }
        }
        string numbs1;
        string operation;
        string numbs2;
        bool fistOrSec = false;


        bool hasOperated = false;

        private void butonedPrased(object sender, EventArgs e)
        {
            Button butin = (Button)sender;

            // true sec
            if (butin.Text == "Reset")
            {
                numbs2 = "";
                numbs1 = "";
                operation = "";
                hasOperated = false;
                fistOrSec = false;

            }

            //false is firts

            if (fistOrSec == false)
            {
                for (int i = 0; i < 10; i++)
                {
                    if (butin.Text == $"{i}")
                    {
                        numbs1 = $"{numbs1}{i}";
                    }
                }
                if (numbs1.Length > 7 || butin.Text == "+" || butin.Text == "-"
                    || butin.Text == "*" || butin.Text == "/")
                {
                    fistOrSec = true;
                }
                textBox1.Text = numbs1;
            }
            if (hasOperated == false && fistOrSec == true)
            {
                if (butin.Text == "-")
                {
                    operation = "-";
                    textBox1.Text = operation;
                    hasOperated = true;
                }
                if (butin.Text == "*")
                {
                    operation = "*";
                    textBox1.Text = operation;
                    hasOperated = true;
                }
                if (butin.Text == "/")
                {
                    operation = "/";
                    textBox1.Text = operation;
                    hasOperated = true;
                }
                if (butin.Text == "+")
                {
                    operation = "+";
                    textBox1.Text = operation;
                    hasOperated = true;
                }
                textBox1.Text = operation;
            }
            else if (hasOperated == true && fistOrSec == true)
            {
                for (int i = 0; i < 10; i++)
                {
                    if (butin.Text == $"{i}")
                    {
                        numbs2 = $"{numbs2}{i}";
                    }
                }
                textBox1.Text = numbs2;

                if (butin.Text == "=")
                {
                    if (operation == "+")
                    {
                        int total = (int.Parse(numbs1) + int.Parse(numbs2));
                        textBox1.Text = total.ToString();
                        numbs1 = total.ToString();

                    }
                    else if (operation == "-")
                    {
                        int total = (int.Parse(numbs1) - int.Parse(numbs2));
                        textBox1.Text = total.ToString();
                        numbs1 = total.ToString();

                    }
                    else if (operation == "/")
                    {
                        int total = (int.Parse(numbs1) / int.Parse(numbs2));
                        textBox1.Text = total.ToString();
                        numbs1 = total.ToString();

                    }
                    else if (operation == "*")
                    {
                        int total = (int.Parse(numbs1) * int.Parse(numbs2));
                        textBox1.Text = total.ToString();
                        numbs1 = total.ToString(); 
                    }
                    hasOperated = false;
                    numbs2 = "";
                    hasOperated = false;
                    textBox1.Text = numbs1;

                    operation = "";
                }

            }





        }
    }

}