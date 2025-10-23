using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace brickBust
{
    internal class Brick : Spritsed
    {
        bool hasBusted;
        public Brick(int xx, int yy, int widd,int hidd)
           : base( xx,yy,widd,hidd)
        {

            hasBusted = false;
        }

        
        public override void Draw (Graphics gfx)
        {
            if (hasBusted == false)
            {
                gfx.FillRectangle(Brushes.SaddleBrown, pp.X, pp.Y, pp.Width, pp.Height);
                gfx.DrawRectangle(Pens.Black, pp.X, pp.Y, pp.Width, pp.Height);
            }
        }
        public override void Update()
        {

            //if()
            {
                
            }
        }

    }
}
