using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace hudredsGame
{
    internal abstract class Sprite
    {
        public int Y;
        public int X;
        public int Width;
        public int Height;
        public int Ysped;
        public int Xsped;        


        public Sprite (int x,int y,int width,int height,int xsped ,int ysped)
        {
           this.X= x;
           this.Y= y;
           this.Width = width;
           this.Height = height;
           this.Ysped = ysped;
           this.Xsped = xsped;

        }
        
    }
}
