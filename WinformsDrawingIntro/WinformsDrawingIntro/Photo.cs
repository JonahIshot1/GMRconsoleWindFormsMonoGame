using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinformsDrawingIntro
{
    internal class Photo : Ball
    {
        public Image iml; // Field = variable inside of a class, outside of a function
        
        public Photo(int xval, int yval, int x, int y, int spedYy, int spedXx, Brush coooolor, Image imi) 
            : base(xval, yval, x, y, spedYy, spedXx, coooolor)
        {
            //save imi into a variable (field)'
            iml = imi;
        }

        public override void Draw(Graphics gfx)
        {
            gfx.DrawImage(iml, xx, yy, x, y);

        }
        void drawthingy()
        {
           //iml
        }
    }
}
