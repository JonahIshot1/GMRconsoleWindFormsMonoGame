using System.Reflection;

namespace wind_forms_intro
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }
        int i = 0;
        
        private void button1_Click(object sender, EventArgs e)
        {
            i++;
            label1.Text = $"amount of lady that have ben seduced:{i}";
            if(i > 50)
            {

                panel1.Hide();
            }
            if (timer1.Enabled == false)
            {
                    timer1.Start();
                timer1.Interval= 1000;
            }
            Bitmap dogy = Properties.Resources.larizzers_jena;

            //var a = Image.FromStream(Properties.Resources.ResourceManager.geto("sexy wemon"));
            pictureBox2.Image = dogy;
            pictureBox2.Visible = true;
            i++;
            //new Bitmap()
            if (i>10)
            {
                i = 0;
                timer1.Interval= timer1.Interval-100;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (i > 0)
            {
                i--;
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