using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace brickBust
{
    abstract class Spritsed
    {
        public Rectangle pp ;

        public Spritsed(int x, int y, int wid, int hid)
        {
            pp = new Rectangle(x,y,wid,hid); 
        }


        public virtual Enu Intersects(Spritsed ll)
        {



            if (pp.IntersectsWith(ll.pp))
            {         
                int leftOverlap = pp.X - ll.pp.X;
                int rightOverlap = (ll.pp.X + ll.pp.Width) - pp.X;
                int topOverlap = pp.Y - ll.pp.Y;
                int bottomOverlap =( ll.pp.Y + ll.pp.Height) - pp.Y;
                int l = Math.Min(Math.Abs(leftOverlap), Math.Abs(bottomOverlap));
                int k = Math.Min(Math.Abs(topOverlap), Math.Abs(rightOverlap));
                int a = Math.Min(l, k);
                if (a == Math.Abs(leftOverlap))
                {
                    return Enu.LEFT;
                }
                if (a == Math.Abs(topOverlap) )
                {
                    return Enu.UP;
                }
                if ( a == Math.Abs(rightOverlap))
                {
                    return Enu.RIGHT;
                }
                if (a == Math.Abs(bottomOverlap))
                {
                    return Enu.DOWN;
                }

            }
            return Enu.None;







            /*
                        if (ll.xx >= ff.xx && ll.xx <= ff.xx + ff.x && ll.yy >= ff.yy && ll.yy <= ff.yy + ff.y)
                        {
                            ff.spedx = ff.spedx * -1;
                            ff.spedy = ff.spedy * -1;
                            ll.spedx = ll.spedx * -1;
                            ll.spedy = ll.spedy * -1;
                        }
                        if (ll.xx + ll.x >= ff.xx && ll.xx + ll.x <= ff.xx + ff.x && ll.yy >= ff.yy && ll.yy <= ff.yy + ff.y)
                        {
                            ff.spedx = ff.spedx * -1;
                            ff.spedy = ff.spedy * -1;
                            ll.spedx = ll.spedx * -1;
                            ll.spedy = ll.spedy * -1;
                        }

                        if (other.y >= x && other.y <= x + x && other.y + other.wid >= y && other.y <= y + wid)
                        {
                            xSped *= -1;
                            ySped *= -1;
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
                    }
            */
        }
        //write an intersects function that takes in another sprite!

        public abstract void Draw(Graphics gfx);

        public virtual void Update()
        {
            
        }
    }

}
