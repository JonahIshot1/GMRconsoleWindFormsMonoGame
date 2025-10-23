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
        public Brush brush;


        public void Update()
        {
            //angle += Math.PI / 200;
            //angle %= Math.PI * 2;
            //xsped = (int)(Math.Cos(angle) * 5);
            //ysped = (int)(Math.Sin(angle) * 5);
            X += Xsped;
            Y += Ysped;
        }
        public void check(Point thingy)
        {


            if (X + Width > thingy.X)
            {
                Xsped = -Math.Abs(Xsped);
            }
            if (Y + Height > thingy.Y)
            {
                Ysped = -Math.Abs(Ysped);
            }
            if (X < 0)
            {
                Xsped = Math.Abs(Xsped);
            }
            if (Y < 0)
            {
                Ysped = Math.Abs(Ysped);
            }
        }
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

        public Ball(int x, int y, int width, int height, int xsped, int ysped, int value, bool isTouch, Brush brush)
            : base(x, y, width, height, xsped, ysped)
        {
            IsTouch = isTouch;
            Value = value;
            this.brush = brush;
        }

    }
}
