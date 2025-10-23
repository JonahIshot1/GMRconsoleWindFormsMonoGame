using Microsoft.VisualBasic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.OpenGL;
using System;
using System.Net.Http.Headers;

namespace TikTakToes
{
    enum SquareValues
    {
        Empty = 0,
        x = 1,
        O = 2,
    }


    public class Game1 : Game
    {
        Vector2 ScreenSize;
        SquareValues CurrentPeice = SquareValues.x;
        Texture2D winStates(Pieces[][] FilledSquares, SquareValues winingPeice, Texture2D winingTexture)
        {

            for (int l = 0; l < 3; l++)
            {
                for (int i = 0; i < 3; i++)
                {
                    if (FilledSquares[i][l] == null) break;
                    if (FilledSquares[i][l].value != winingPeice)
                    {
                        break;
                    }
                    if (i == 2)
                    {
                        return winingTexture;
                    }
                }
            }
            for (int l = 0; l < 3; l++)
            {
                for (int i = 0; i < 3; i++)
                {
                    if (FilledSquares[l][i] == null) break;
                    if (FilledSquares[l][i].value != winingPeice)
                    {
                        break;
                    }
                    if (i == 2) return winingTexture;
                }
            }
            for (int i = 0; i < 3; i++)
            {
                if (FilledSquares[i][i] == null) break;
                if (FilledSquares[i][i].value != winingPeice)
                {
                    break;
                }
                if (i == 2) return winingTexture;
            }
            if (FilledSquares[0][2] == null || FilledSquares[1][1] == null || FilledSquares[2][0] == null) { }
            else if (FilledSquares[0][2].value == winingPeice && FilledSquares[1][1].value == winingPeice && FilledSquares[2][0].value == winingPeice)
            {
                return winingTexture;
            }
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (FilledSquares[i][j]==null) return backroundTexture;
                    if (i == 2&&j==2)
                    {
                        for (int l = 0; l < 3; l++)
                        {
                            for (int p = 0; p < 3; p++)
                            {
                                filledSquares[l][p]=null;
                            }
                        }       
                        return null;
                    }
                }
            }
        
            return backroundTexture;
        }
        void CheckMouse(Vector2 mousePos, bool MouseClick, Pieces[][] FilledSquares)
        {
            Texture2D curentTexture;
            if (MouseClick)
            {
                int posx = (int)(mousePos.X) / 200;
                int posy = (int)(mousePos.Y) / 200;

                if (posx >= 3 || posx < 0 || posy < 0 || posy >= 3) return;

                if (FilledSquares[posx][posy] != null)
                {
                    return;
                }
                else
                {
                    if (CurrentPeice == SquareValues.x)
                    {
                        curentTexture = peiceX;
                    }
                    else
                    {
                        curentTexture = peiceO;
                    }

                    filledSquares[posx][posy] = new Pieces(new Vector2(50 + posx * 200, 50 + posy * 200), new Vector2(110, 110), curentTexture, CurrentPeice);
                    if (CurrentPeice == SquareValues.x)
                    {
                        CurrentPeice = SquareValues.O;
                    }
                    else if (CurrentPeice == SquareValues.O)
                    {
                        CurrentPeice = SquareValues.x;
                    }

                    backround.texture = winStates(filledSquares, SquareValues.x, Xwins);                    

                    if (backround.texture != Xwins && backround.texture != null)
                    {
                        backround.texture = winStates(filledSquares, SquareValues.O, Owins);
                    }
                }


            }
            return;
        }

        Pieces[][] filledSquares = new Pieces[3][];
        bool activePlayer;
        Texture2D backroundTexture;
        Backround backround;
        Texture2D peiceO;
        Texture2D peiceX;
        Texture2D Owins;
        Texture2D Xwins;
        MouseState ms;
        SpriteFont font;

        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;


        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here


            base.Initialize();

            for (int i = 0; i < 3; i++)
            {
                filledSquares[i] = new Pieces[3];
            }
            backround = new Backround(new Vector2(0, 0), new Vector2(600, 600), backroundTexture);
            graphics.PreferredBackBufferWidth = 600;
            graphics.PreferredBackBufferHeight = 600;
            graphics.ApplyChanges();

            ScreenSize = new Vector2(GraphicsDevice.Viewport.Width - 25, GraphicsDevice.Viewport.Height - 25);
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            backroundTexture = Content.Load<Texture2D>("tikTakToeBoard");
            peiceO = Content.Load<Texture2D>("tiktaktoeO");
            peiceX = Content.Load<Texture2D>("tiktaktoeX");
            Xwins = Content.Load<Texture2D>("xWins");
            Owins = Content.Load<Texture2D>("Owins");
            font = Content.Load<SpriteFont>("fonty");


            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            MouseState pms = ms;
             ms = Mouse.GetState();

            if (Keyboard.GetState().IsKeyDown(Keys.Space))
            {
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        filledSquares[i][j] = null;
                    }
                }
                backround.texture = backroundTexture;

            }
            if (pms.LeftButton== ButtonState.Pressed && ms.LeftButton==ButtonState.Released)
            {
                CheckMouse(ms.Position.ToVector2(), pms.LeftButton == ButtonState.Pressed, filledSquares);
            }
            // TODO: Add your update logic here

            base.Update(gameTime);




        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here



            base.Draw(gameTime);
            spriteBatch.Begin();

            if (backround.texture != null)
            {
                backround.Draw(spriteBatch);
            }
            else
            {
                spriteBatch.DrawString(font, "you tie :(", new Vector2(GraphicsDevice.Viewport.Width / 2 - font.MeasureString("you tie :(").X / 2, GraphicsDevice.Viewport.Height/2), Color.Red);
                spriteBatch.DrawString(font, "press space to restart", new Vector2(GraphicsDevice.Viewport.Width / 2 - font.MeasureString("press space to restart").X / 2, 0), Color.Black);

            }

            int xCount = 0;
            int oCount = 0;
            for (int i = 0; i < 3; i++)
            {
                for (int l = 0; l < 3; l++)
                {
                    if (filledSquares[i][l] == null) { continue; }
                    filledSquares[i][l].Draw(spriteBatch);
                }
            }            
            spriteBatch.End();
        }
    }
}
