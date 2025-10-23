using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace AimTrainer
{
    internal class Sproote
    {
        public Vector2 Position;
        public Vector2 Sped;
        public Texture2D Texure;
        public Color Color;
        public bool touche;
        public Sproote(Vector2 pos, Vector2 sped, Texture2D texture, Color color,bool touch)
        {
            Position = pos;
            Sped = sped;
           
            Texure = texture;
            Color = color;
            touche = touch;
        }
        public void Draw(SpriteBatch batch)
        {
            batch.Draw(Texure,Position,null,Color,MathHelper.ToRadians(0),Vector2.Zero,new Vector2(2f,2f),SpriteEffects.None,0);
        }
     
        public void Update(Vector2 bounds,MouseState state )
        {
            // some of the bounce logic is being funny unlike edden (HAHAHAHHAHAHAHAHA)
            if (Position.X + (Texure.Width)  > bounds.X)
            {
                Sped.X = -Math.Abs(Sped.X);
            }
            if (Position.Y + (Texure.Height)  > bounds.Y)
            {
                Sped.Y = -Math.Abs(Sped.Y);
            }
            if (Position.Y < 0)
            {
                Sped.Y = Math.Abs(Sped.Y);
            }
            if (Position.X < 0)
            {
                Sped.X = Math.Abs(Sped.X);
            }

            Position.X += Sped.X;
            Position.Y += Sped.Y;

        }
    }
}
