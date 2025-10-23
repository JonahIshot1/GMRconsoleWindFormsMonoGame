using Microsoft.VisualBasic.FileIO;
using System.Drawing;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;

namespace brickBust
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        Bitmap bitmap;
        int ballLeft = 10;
        Graphics gfx;
        Ball bal = new Ball(37, 450,11, 11, 3, -3);
        List<Brick> pp = new List<Brick>();
        Pudle pad = new Pudle(400,450,200,14,5); 
        private void Form1_Load(object sender, EventArgs e)
        {

            Spritsed bob;
            


            bitmap = new Bitmap(Canvas.Width, Canvas.Height);
            gfx = Graphics.FromImage(bitmap);
            for (int i = 0; i < 10; i++)
            {
                pp.Add(new Brick(100*i,50,100,50));
               pp[i].Draw(gfx);
            }
           

            Canvas.Image = bitmap;
        }

        private void interval_Tick(object sender, EventArgs e)
        {

        //    if(if u own tthe 69090 ti fouders ediotom golden version peo max mobile plus size porbtable airplanre moodule device with 69m fans and 14 kilobytes of vram unsued dadta with a dad eah reseistor sold seportly)

 
            gfx.Clear(Color.OrangeRed);
            bal.Update();
            bal.Draw(gfx);
            

            for (int i = 0; i < pp.Count; i++)
            {
                pp[i].Draw(gfx);
            }

            pad.Draw(gfx);
            Canvas.Image = bitmap;
            pad.pp.X+= pad.velocity;

            if (pad.pp.X < 0 || pad.pp.X > 1000 - pad.pp.Width)
            {
                pad.velocity = 0;
            }

            textBox1.Text = $"bricks left {ballLeft}";
            if(ballLeft==0)
            {
                while (true)
                {
                    MessageBox.Show("you are not a failure this time");
                }

            }
            for (int i =0; i < pp.Count; i ++)
            {
                if (bal.Intersects(pp[i]) == Enu.UP)
                {
                    bal.ySped =- Math.Abs(bal.ySped) ;
                    pp.RemoveAt(i);
                    
                    pad.pp.Width -= 10;
                    if(bal.xSped < 0)
                    {
                        bal.xSped-= 1;
                    }
                    if (bal.xSped > 0)
                    {
                        bal.xSped += 1;
                    }
                    if (bal.ySped < 0)
                    {
                        bal.ySped -= 1;
                    }
                    if (bal.ySped > 0)
                    {
                        bal.ySped += 1;
                    }
                    pad.sped += 1;
                    ballLeft -= 1;
                    break;
                }
                if (bal.Intersects(pp[i]) == Enu.LEFT)
                {
                    bal.xSped =- Math.Abs(bal.xSped);
                    pp.RemoveAt(i);
   
                    pad.pp.Width -= 10;
                    if (bal.xSped < 0)
                    {
                        bal.xSped -= 1;
                    }
                    if (bal.xSped > 0)
                    {
                        bal.xSped += 1;
                    }
                    if (bal.ySped < 0)
                    {
                        bal.ySped -= 1;
                    }
                    if (bal.ySped > 0)
                    {
                        bal.ySped += 1;
                    }
                    pad.sped += 1;
                    ballLeft -= 1;
                    break;
                }
                if (bal.Intersects(pp[i]) == Enu.RIGHT)
                {
                    bal.xSped = Math.Abs(bal.xSped);
                    pp.RemoveAt(i);
              
                    pad.pp.Width -= 10;
                    if (bal.xSped < 0)
                    {
                        bal.xSped -= 1;
                    }
                    if (bal.xSped > 0)
                    {
                        bal.xSped += 1;
                    }
                    if (bal.ySped < 0)
                    {
                        bal.ySped -= 1;
                    }
                    if (bal.ySped > 0)
                    {
                        bal.ySped += 1;
                    }
                    pad.sped += 1;
                    ballLeft -= 1;
                    break;
                }
                if (bal.Intersects(pp[i]) == Enu.DOWN)
                {
                    bal.ySped = Math.Abs(bal.ySped);
                    pp.RemoveAt(i);
          
                    pad.pp.Width -= 10;

                    if(bal.xSped < 0)
                    {
                        bal.xSped-= 1;
                    }
                    if (bal.xSped > 0)
                    {
                        bal.xSped += 1;
                    }
                    if (bal.ySped < 0)
                    {
                        bal.ySped -= 1;
                    }
                    if (bal.ySped > 0)
                    {
                        bal.ySped += 1;
                    }
                    pad.sped += 1;
                    ballLeft -= 1;
                    break;

                }

            }





            //if (bal.x > pad.x && bal.x < pad.x + pad.wid && bal.y > pad.y && bal.y < pad.y + pad.hid)
            //{
            //    bal.ySped *= -1;
            //}
            if( bal.Intersects(pad) == Enu.UP || bal.Intersects(pad) == Enu.DOWN)
            {
                bal.ySped *= -1;
            }
            if (bal.Intersects(pad) == Enu.LEFT || bal.Intersects(pad) == Enu.RIGHT)
            {
                bal.xSped *= -1;
            }

        }
        bool keyR = false;
        bool keyL = false;

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Right&& pad.velocity != -pad.sped && pad.pp.X < 1000 - pad.pp.Width)
            {
                pad.Move(Keys.Right);
            }
            if (e.KeyCode == Keys.Left && pad.velocity != pad.sped && pad.pp.X > 0) 
            {
                pad.Move(Keys.Left);
            }

            if (e.KeyCode == Keys.Right)
            {
                keyR= true;
            }
            if(e.KeyCode == Keys.Left)
            { 
                keyL= true;
            }
            pad.Draw(gfx);



        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Right)
            {
                keyR= false;
            }
            if (e.KeyCode == Keys.Left)
            {
                keyL= false;
            }
            if (pad.velocity == pad.sped && e.KeyCode == Keys.Right && keyL == true)
            {
                pad.velocity = -pad.sped;
                return;
            }

            if (pad.velocity == -pad.sped && e.KeyCode == Keys.Left && keyR == true)
            {
                pad.velocity = pad.sped;
                return;
            }
            if (pad.velocity == pad.sped && e.KeyCode == Keys.Right)
            {
                pad.velocity = 0;
            }
            if (pad.velocity == -pad.sped && e.KeyCode == Keys.Left)
            {
                pad.velocity = 0;
            }

            

            

            
        }


    }
}