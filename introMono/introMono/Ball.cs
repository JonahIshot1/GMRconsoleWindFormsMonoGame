using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hudredsGame
{
    internal class Ball : Sprite
    {
        public int Value { get; private set; }
        public bool IsTouch;
        double angle = 0;





        public int Bounceball(Ball other)
        {
            int x1Center = X + Width / 2;
            int y1Center = Y + Height / 2;
            int x2Center = other.X + other.Width / 2;
            int y2Center = other.Y + other.Height / 2;

            int hypotomuse = (int)Math.Sqrt(Math.Pow(x1Center - x2Center, 2) + Math.Pow(y1Center - y2Center, 2));


            if (hypotomuse <= Height / 2 + other.Height/2)
            {
                double angle = Math.Atan2(y1Center - y2Center, x1Center - x2Center);
               Xsped = (int)(Math.Cos(angle) * 10);
               Ysped = (int)(Math.Sin(angle) * 10);

                other.Xsped = -Xsped;
                other.Ysped = -Ysped;
                if (IsTouch || other.IsTouch)
                {
                     return 2;   
                }
            }
            return 0;

        }

        public Ball(int x, int y, int width, int height, int xsped, int ysped, int value, bool isTouch)
            : base(x, y, width, height, xsped, ysped)
        {
            IsTouch = isTouch;
            Value = value;
        }
        

    }
}
