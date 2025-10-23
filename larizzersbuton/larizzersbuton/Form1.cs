using System.Windows.Forms.VisualStyles;

namespace larizzersbuton
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }
        int i = 0;
        int l = 0;
        Image jena = Image.FromFile(@"..\..\..\Jenna baby.png");
        private void button1_Click(object sender, EventArgs e)
        {
            i++;
            label1.Text = $"amount of lady that have ben seduced:{i}";
            if (i > 50)
            {

                
            }
            if (timer1.Enabled == false)
            {
                timer1.Start();
                timer1.Interval = 1000;
            }


            //var a = Image.FromStream(Properties.Resources.ResourceManager.geto("sexy wemon"));

            l++;
            pictureBox1.Image = jena;
            pictureBox1.Show();
            //new Bitmap()
            if (l > 10 && timer1.Interval > 99)
            {
                l = 0;
                timer1.Interval = timer1.Interval - 100;

            }
            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (i > 0)
            {
                i--;
                l--;
                label1.Text = $"amount of lady that have ben seduced:{i}";
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}