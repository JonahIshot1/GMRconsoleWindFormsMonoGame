using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JonahIsOnBusinesAndPlatforms
{
    internal class Block
    {
        public Texture2D Texture;
        public Rectangle Hitbox;
        public float scale;
        public Color Color;
        
        public Block(Texture2D texture,Vector2 pos,Color col) 
        { 
            Texture= texture;
            scale = .1f;
            Hitbox = new Rectangle(pos.ToPoint(), new Point((int)(texture.Width * scale), (int)(Texture.Height * scale)));
            Color = col;
        }
        
        public void Draw (SpriteBatch batch )
        {
            
            batch.Draw(Texture, Hitbox.Location.ToVector2() , null,Color ,MathHelper.ToRadians(0), Vector2.Zero, new Vector2(scale, scale), SpriteEffects.None, 0);
        }
       
        
        
    }
}
