using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace brickBust
{
    internal class Pudle : Spritsed
    {
        public int velocity;
        public int sped;
        public Pudle(int xx, int yy, int widd, int hidd,int sped)
        : base(xx, yy, widd, hidd)
        {

            this.sped = sped;
        }

        public override void Draw(Graphics gfx)
        {
            gfx.FillRectangle(Brushes.SkyBlue,pp.X,pp.Y,pp.Width,pp.Height);
        }
        public void Move(Keys key)
        {
           if(key == Keys.Right && pp.X + pp.Width < 1000)
           {
                velocity= sped;
           }
            if (key == Keys.Left && pp.X > 0)
            {
                velocity = - sped  ;
            }
        }
    }
}
