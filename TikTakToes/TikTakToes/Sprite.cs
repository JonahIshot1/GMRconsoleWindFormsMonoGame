using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TikTakToes
{

    internal class Sprite
    {
        Vector2 pos;
        Vector2 size;
        public Texture2D texture;
        public Sprite(Vector2 poss,Vector2 sizee,Texture2D text) 
        {
            pos = poss;
            size = sizee;
            texture = text;
        }
        Rectangle GetRectangle()
        {
            Rectangle rectangle = new Rectangle();
            rectangle.X = (int)pos.X;
            rectangle.Y = (int)pos.Y;
            rectangle.Width = (int)size.X;
            rectangle.Height = (int)size.Y;
            return rectangle;
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(texture,GetRectangle(),Color.White);
        }
         
    }
}
