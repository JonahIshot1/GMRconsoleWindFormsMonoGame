using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinformsDrawingIntro
{
    internal class Ball
    {
        public int xx ;
        public int yy;
        public int x;
        public int y;
        public int spedx ;
        public int spedy;
        public Brush color;

        public Ball(int xval, int yval ,int x ,int y,int spedYy, int spedXx,Brush coooolor)
        {
            xx = xval;
            yy = yval;
            spedx = spedXx;
            spedy = spedYy;
            color = coooolor;
            this.x = x;
            this.y = y;
        }

        // Virtual = classes that inherit Ball can override Draw
        public virtual void Draw(Graphics gfx)
        {
            gfx.FillEllipse(color, xx, yy, x,y );
        }
        public void DrawSquare(Graphics gfx)
        {
            gfx.DrawRectangle(Pens.Cornsilk,xx,yy,x,y );
        }

        public void Update()
        {
            
            if (xx > 800-x)
            {

                spedx = -Math.Abs(spedx);

            }
            if (yy > 450-y)
            {
                spedy = -Math.Abs(spedy);

            }

            if (xx < 1)
            {
                spedx = Math.Abs(spedx);

            }
            if (yy < 1)
            {
                spedy = Math.Abs(spedy);


            }

            yy = yy + spedy;
            xx = xx + spedx;
        }
    }
}
