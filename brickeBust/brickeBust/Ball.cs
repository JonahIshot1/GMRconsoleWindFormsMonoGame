using brickBust;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace brickBust
{
    internal class Ball : Spritsed
    {
        public int xSped;
        public int ySped;
        public Ball( int xx, int yy,int widd, int hidd, int xSped, int ySped)
         : base(xx,yy,widd,hidd)
        {
            this.xSped = xSped;
            this.ySped = ySped;
            
        }
        public override void Draw(Graphics gfx)
        {
         
            gfx.FillEllipse(Brushes.HotPink, pp.X, pp.Y, pp.Width, pp.Height);
            gfx.DrawEllipse(Pens.LawnGreen, pp.X, pp.Y, pp.Width, pp.Height);
           
        }
        public override void Update ()
        {
            if( pp.X > 1000 - pp.Width)
            {

                xSped = -Math.Abs(xSped);

            }
            if (pp.Y < 0 )
            {
                ySped = Math.Abs(ySped);

            }

            if (pp.Y > 480)
            {
                MessageBox.Show("YOU SUCK IMAGINE LOSEING HAHA!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                ySped = 0;
                xSped = 0;
                Application.Exit();
            }
            if (pp.X < 1)
            {
                xSped = Math.Abs(xSped);


            }


            //if()
            //{
              
            //}

            pp.Y = pp.Y + ySped;
            pp.X = pp.X + xSped;
        }

    }
}
