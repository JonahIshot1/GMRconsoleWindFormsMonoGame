using Microsoft.VisualBasic.FileIO;
using System.Diagnostics.Contracts;
using System.Security.Cryptography.X509Certificates;

namespace WinformsDrawingIntro
{
    public partial class Form1 : Form
    {

        Bitmap bitmap;
        Graphics gfx;


        public Form1()
        {
            InitializeComponent();
        }
        Ball ff;
        Photo ll;
        Image jenny;
        //Point velocity;
        private void Form1_Load(object sender, EventArgs e)

        {

            jenny = Image.FromFile("..\\..\\..\\jennny bear.jpg");
            // velocity = new Point(sped, sped);
            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            gfx = Graphics.FromImage(bitmap);
            //800 , 450

            //gfx.FillEllipse(Brushes.Red, 0, 0, 3, 50);
           ff =  new Ball (69,292,69,110,3,4,Brushes.Salmon);
            ll = new Photo(567, 8, 320, 90, 3, 3, Brushes.MediumPurple,jenny);

            timer1.Start();


         
        }   

        void doThing()
        {
        }
        void doThing(int a)
        {

        }
        void doThing(int a, int b)
        {
            doThing();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            gfx.Clear(Color.Wheat);
            ff.Draw(gfx);
            ff.Update();


            ll.Draw(gfx);

            ll.DrawSquare(gfx);
            ll.Update();

            if (ll.xx >= ff.xx && ll.xx  <= ff.xx+ff.x && ll.yy >= ff.yy && ll.yy  <= ff.yy +ff.y)
            {
                ff.spedx = ff.spedx * -1;
                ff.spedy = ff.spedy * -1;
                ll.spedx = ll.spedx * -1;
                ll.spedy = ll.spedy * -1;
            }
            if (ll.xx + ll.x >= ff.xx && ll.xx+ll.x <= ff.xx + ff.x && ll.yy >= ff.yy && ll.yy <= ff.yy + ff.y)
            {
                ff.spedx = ff.spedx * -1 ;
                ff.spedy = ff.spedy * -1 ;
                ll.spedx = ll.spedx * -1;
                ll.spedy = ll.spedy * -1;
            }

            if (ll.xx >= ff.xx && ll.xx <= ff.xx + ff.x && ll.yy + ll.y >= ff.yy && ll.yy <= ff.yy + ff.y)
            {
                ff.spedx = ff.spedx * -1;
                ff.spedy = ff.spedy * -1;
                ll.spedx = ll.spedx * -1;
                ll.spedy = ll.spedy * -1;
            }
            if (ll.xx + ll.x >= ff.xx && ll.xx + ll.x <= ff.xx + ff.x && ll.yy + ll.y >= ff.yy && ll.yy <= ff.yy + ff.y)
            {
                ff.spedx = ff.spedx * -1;
                ff.spedy = ff.spedy * -1;
                ll.spedx = ll.spedx * -1;
                ll.spedy = ll.spedy * -1;
            }

            Canvas.Image = bitmap;
            
        }

        private void Canvas_Click(object sender, EventArgs e)
        {

        }
    }
}