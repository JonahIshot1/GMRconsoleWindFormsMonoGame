using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Reflection.Metadata.Ecma335;
using System.Threading;
using System.Timers;

namespace JonahIsOnBusinesAndPlatforms
{
    internal class Man
    {
        public int ActFrame;
        public Rectangle Hitbox;
        public Vector2 Speed;
        public Texture2D[] Frames;
        private TimeSpan elapsedtime;
        private TimeSpan targetTime = TimeSpan.FromMilliseconds(60);
        private bool isJump;
        private bool touched;
        public Vector2 Scale;

        public Man(int actFrame, Vector2 pos, Vector2 scale, Texture2D[] frames)
        {
            ActFrame = actFrame;
            Hitbox = new Rectangle(pos.ToPoint(), new Point((int)(frames[ActFrame].Width * scale.X), (int)(frames[actFrame].Height * scale.Y)));
            Speed = new Vector2(0, 0);
            Frames = frames;
            isJump = false;
            Scale = scale;
        }
        public void Draw(SpriteBatch batch)
        {
            batch.Draw(Frames[ActFrame], Hitbox.Location.ToVector2(), null, Color.MediumBlue, 0, Vector2.Zero, Scale, SpriteEffects.None, 0);
        }


        void RecieveInput(KeyboardState board)
        {
            if (board.IsKeyDown(Keys.D) || board.IsKeyDown(Keys.Right))
            {
                Speed.X = 7;
            }
            else if (board.IsKeyDown(Keys.A) || board.IsKeyDown(Keys.Left))
            {
                Speed.X = -7;
            }
            else
            {
                ActFrame = 0;
                Speed.X = 0;
            }

            if (board.IsKeyDown(Keys.Space) && touched || board.IsKeyDown(Keys.Up) && touched)
            {
                isJump = true;
                 Speed.Y = 14;
                touched= false;
            }
        }

        void CheckCollisions(Block[] blocks)
        {
            for (int i = 0; i < blocks.Length; i++)
            {
                if (Hitbox.Right > blocks[i].Hitbox.Left && Hitbox.Left < blocks[i].Hitbox.Right && Hitbox.Bottom > blocks[i].Hitbox.Top &&  Hitbox.Bottom < blocks[i].Hitbox.Bottom)
                {
                    touched = true;
                    return;
                }
            }
            touched= false;

            int start = blocks[0].Hitbox.X;

            if (Hitbox.Bottom > 3000)
            {
                for (int i = 0; i < blocks.Length; i++)
                {
                    blocks[i].Hitbox.X -=start;
                }
                Hitbox.Y = 100;
                Speed.Y = 0;
            }
        }

        void Move(Block[] blocks)
        {
            
            for(int i =0; i < blocks.Length; i ++)
            {
                blocks[i].Hitbox.X -= (int)Speed.X;
            }
            Hitbox.Y -= (int)Speed.Y;

            if (!touched)
            {
                Speed.Y -= 0.3f;
            }
            else  
            {
                isJump = false;
                if (!isJump)
                {
                    Speed.Y = 0;
                }
            }
        }

        void Animate(GameTime time)
        {
            elapsedtime += time.ElapsedGameTime;
            if (elapsedtime >= targetTime)
            {
                ActFrame = ActFrame < 6 ? ActFrame + 1 : 0;

                elapsedtime = TimeSpan.FromMilliseconds(0);
            }
        }

        public void Update(KeyboardState board, GameTime time, Block[] blocks)
        {
            CheckCollisions(blocks);
            Animate(time);
            //Fall(blocks);
            RecieveInput(board);
            Move(blocks);
        }


        //public void Fall(Block[] blocks)
        //{
        //    bool touch = false;

        //    if (speed <= 0)
        //    {
        //        if (Hitbox.Bottom < blocks[1].Hitbox.Y - 6)
        //        {
        //            isJump = false;
        //            Hitbox.Y += 5;
        //            return;
        //        }



        //    }

        //}
        //public void jump(KeyboardState key, Block[] blocks)
        //{



        //}
    }
    //gohangasalamiimalasagnahog
}
