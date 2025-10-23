using System;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace JonahIsOnBusinesAndPlatforms
{
    public class Platformer : Game
    {
        private GraphicsDeviceManager _graphics;

        private SpriteBatch _spriteBatch;

        private Texture2D[] ManWalk;

        private Texture2D grass;

        public Random randy=new Random();

        private Block[] block;

        private Man man;

        private KeyboardState keyboardState;

        private KeyboardState previousKeyboardState;

        public Platformer()
        {
            _graphics = new GraphicsDeviceManager(this);
            base.Content.RootDirectory = "Content";
            base.IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            Texture2D[] spriteSheet = new Texture2D[7];
            for(int i =0; i < 7; i ++)
            {
                spriteSheet[i] = base.Content.Load<Texture2D>($"ManWalk{i}");
            }
            int num  = 0;
            int num2 = 0;
            int amtblocks = 0;
            grass = base.Content.Load<Texture2D>("dimon");
            float num3 = (float)(_graphics.PreferredBackBufferWidth / 2) - (float)grass.Width * 0.1f;
            ManWalk = new Texture2D[7];
            block = new Block[1090];
            man = new Man(1, new Vector2(500, 100), new Vector2(.1f, .1f),spriteSheet);
            for (int i = 0; i < block.Length; i++)
            {
                num++;
                if (num >= amtblocks)
                {
                    amtblocks=randy.Next(1,5);
                    num2 += randy.Next(75,300);
                    num = 0;
                }

                block[i] = new Block(grass, new Vector2((float)i * ((float)grass.Width * 0.1f) + (float)num2, 700f), Color.DarkSlateBlue);
            }

            block[3].Color = Color.Red;

            _graphics.PreferredBackBufferWidth = 1000;
            _graphics.PreferredBackBufferHeight = 1000;
            _graphics.ApplyChanges();
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(base.GraphicsDevice);

        }

        protected override void Update(GameTime gameTime)
        {
            keyboardState = Keyboard.GetState();
            if (keyboardState.IsKeyDown(Keys.J) && keyboardState.IsKeyDown(Keys.O) && keyboardState.IsKeyDown(Keys.N) && keyboardState.IsKeyDown(Keys.A) && keyboardState.IsKeyDown(Keys.H))
            {
                Exit();
            }
            man.Update(keyboardState,gameTime,block);
            base.Update(gameTime);
        }
         
        protected override void Draw(GameTime gameTime)
        {
            base.GraphicsDevice.Clear(Color.MediumVioletRed);
            _spriteBatch.Begin();
            for (int i = 0; i < block.Length; i++)
            {
                block[i].Draw(_spriteBatch);
            }
            man.Draw(_spriteBatch);
            
            base.Draw(gameTime);
            _spriteBatch.End();
        }
    }
}