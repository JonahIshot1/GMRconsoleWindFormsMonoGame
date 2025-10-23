using System;
using System.Drawing;
using System.Web;
using Timer = System.Windows.Forms.Timer;

namespace typingIsfire
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        string sent;
        string Score;
        int errors;
        int lenngth;
        string prevtext = "";
        int curLength;
        string file ;
        string[] parsed;
        int ran;
        Random random;
        string[] scores;       
        bool hasimput = false;
        bool hasHap = false;
        private void Form1_Load(object sender, EventArgs e)
        {
            file = File.ReadAllText(@"..\..\..\sentances.txt");
             parsed = file.Split("\r\n");
            lenngth = parsed.Length;
            random = new Random();
            random.Next(0,lenngth);
            ran = random.Next(0, lenngth);
            sent = $"{parsed[ran]}";
            textBox1.Text = sent;
            errors = 0;
            textBox2.Text = $"{errors}";
            textBox3.Text = "";
            curLength = sent.Length;
            panel2.Dock = DockStyle.Fill;

            Score = File.ReadAllText(@"..\..\..\sorcess.txt");

            scores = Score.Split("\r\n");

            label1.Text = $"High scores \n" +
                $"___________ \n" +
                $"1. {scores[0]} wpm \n" +
                $"2. {scores[1]} wpm\n" +
                $"3. {scores[2]} wpm\n" +
                $"4. {scores[3]} wpm\n" +
                $"5. {scores[4]} wpm";

        }
        bool pastrong = true;
        bool hasSart= false;
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (hasSart == false)
            {
                timer1.Start();
                hasSart = true;
            }
            BackColor = Color.Green;
            int lengthh = textBox3.Text.Length;

            if (lengthh != 0 && lengthh <= curLength && textBox3.Text[lengthh - 1] != sent[lengthh - 1] && textBox3.Text != sent)
            {
                BackColor = Color.Red;
                if (pastrong == true)
                {
                    errors++;
                }

                textBox2.Text = $"{errors}";
                pastrong = false;

            }
            else
            {
                prevtext = textBox3.Text;
                pastrong = true;
            }

            if (lengthh >= curLength)
            {
                textBox3.Text = prevtext;

            }

            if (textBox3.Text == sent)
            {
                string[] word = sent.Split(' ');

                float num = word.Length / (sec / 60f);
                int num2 = (int)num;

                int wpm = (num2);
                MessageBox.Show($"{wpm}wpm with {errors} errors");


                //for (int i = 10; i > -1; i--)
                //{

                //}

                //Step 1: find location to place new score
                //Step 2: make room for new score (go backwards)

                for (int i = 0; i < 5; i++)
                {
                    if (wpm > int.Parse(scores[i]))
                    {
                        for (int l = 4; l > i; l--)
                        {
                            scores[l] = scores[l - 1];
                        }
                        scores[i] = wpm.ToString();
                        break;

                    }

                }


            

            File.WriteAllLines(@"..\..\..\sorcess.txt", scores);

            label1.Text = $"High scores \n" +
                            $"___________ \n" +
                            $"1. {scores[0]} wpm \n" +
                            $"2. {scores[1]} wpm\n" +
                            $"3. {scores[2]} wpm\n" +
                            $"4. {scores[3]} wpm\n" +
                            $"5. {scores[4]} wpm";

                    }
            
        }
        int sec;
        private void timer1_Tick(object sender, EventArgs e)
        {
            sec++;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox3.Text = "";

            sec= 0;
            hasSart= false;
            ran = random.Next(0, lenngth);
            sent = $"{parsed[ran]}";
            pastrong= true;
            textBox1.Text = sent;
            errors = 0;
            curLength = sent.Length;
            textBox2.Text = $"{errors}";
            hasimput= false;


        }

        private void button2_Click(object sender, EventArgs e)
        {
            panel1.Dock = DockStyle.Fill;
            panel2.Hide();
            panel1.Show();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            panel2.Show();
            panel2.Dock = DockStyle.Fill;
            panel1.Hide();
        }
    }
    }
