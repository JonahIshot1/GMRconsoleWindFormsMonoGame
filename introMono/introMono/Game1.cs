using AimTrainer;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.ComponentModel;
using System.Reflection;
using System.Runtime;
using System.Threading.Tasks.Sources;

namespace introMono
{

    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch spriteBatch;
        Texture2D dune;
        Texture2D targ;
        Texture2D squa;
        Texture2D circ;
        SpriteFont font;
        Vector2 gma;
        int sped;
        int numX = 4;
        int numY = 4;
        int nums;
        bool pres = false;


        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            _graphics.PreferredBackBufferWidth = 1000;
            _graphics.PreferredBackBufferHeight = 1000;

            _graphics.ApplyChanges();
            nums = numY * numX;


            base.Initialize();
        }
        Random Rando = new Random();
        Squar[] squares;
        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            dune = Content.Load<Texture2D>("livi dune");
            circ = Content.Load<Texture2D>("finished cirlce for aim trainer");
            squa = Content.Load<Texture2D>("squares for aim trainer");
            targ = Content.Load<Texture2D>("siper targets");
            font = Content.Load<SpriteFont>("font");
            // TODO: use this.Content to load your game content here
            /*            for (int i =0; i < nums; i ++)
                        {
                          squares[i] = new Squar(false, 0, 0, false, new Vector2(0, 0), new Vector2(0, 0), squa, Color.WhiteSmoke, new Vector2(0, 0));
                          squares[i].Create(i);
                        }*/

            squares = Squar.Create(squa,new Point(160,160),new Point(numX,numY));
            for (int i = 0; i < nums; i++)
            {
                squares[i].num = i;
            }
            Random ran = new Random();
            bool b = false;
            for (int l = 0; l < 4; l++)
            {
                b = false;
                while (b == false)
                {
                    int i = ran.Next(0, nums -1);
                    if (squares[i].activeSquar == false)
                    {
                        b = true;
                        squares[i].activeSquar = true;

                    }
                }
            }


        }


        #region muy importante
        /* DONT F**KING TOUCH !!!!!!!!!!!!!!!!!!!!!!!!!
         *  |
         *  v  start                                        ____________________________                                                                                                                                                                        
         * _  ______________________________________________|                          |                                                                             
         |xx\  \XXXXXXXXXXXT          |      |              | ______________________   | 
         |xx|  LBBBBBBBBBBX|  _____   |      |     ____     |           |xxxxxxxxxx|   |                                                                                         
         |xx|            |X|  |XXX|   |  T   |    TZZZZ|    |_________   \xxxxxxxxx|   |                                               
         |xxL_________   |X|  |XXX|   |  |   |    |ZZZZ|    |        T    \XXXXXXXX|   |                                           
         |xxxxxxxxxxx|   |X|  |XXX|      |   |    |    |    |         \    \XXXXXXX|   |    
         |xxxxxxxxxxx|   |X|  |XXXL______|   |    |    |    |    |\    \    \XXXXXX|   |                                                                                      
         |xxxxxxxxxxx/   /X|  |              |    |    |    |    |X\    \    \XXXXX|   |                                     
         |xxLLLLLLLL/   /XX|  |    __________|    |    |    |    |XX\    \    \XXXX|   |                              
         |XX|          /XXX|  |    |XX|           |    |    |    |XXX\    \    \XXX|   |                  
         |XX|    _____/XXXX|  |    \XX|    _______|    |    |    |XXXX\    \    \XX|   |          
         |XX|    |xxxxxxxxx|  |     \X|   Txxxxxxxxxxxx|    |    |XXXXX\    \    \X|   |                             
         |XX|    LLLLLLLLLL|  |\     \|   |xxxxxxxxxxxx|    |    |XXXXXX\    \    \|   |                          
         |XX|                 |X\         |xxxxxxxxxxxx|         |XXXXXXX\         \                                                            
         |XXL_________________|XX\________|xxxxxxxxxxxxL_________|XXXXXXXX\_________\________                                                   
                                                       xxxxxx - finish                
                                    
        @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@,,,,@@@/,@@@@@@@@@@@@@@@@@(((
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@,,,,,,,,,,,,,,@,,@,@@(@@@@@/@((@
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@,,,,,,,,,,,,,,,,,,,,,,,,@////@((@@
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@,,,,,,,,,,,,,,,,,,,,,,,,,,,////@(@@@
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@,,,,,,,,,,,,,,,,,,,,@//@((@@@
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@ @@  @..@,,,,,,,,,,,,,,,,,,,@//@(@@@@
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@ @@  @........@*,,,,,,,,,,,,@/@(@@@@@
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@........@  ............@@@@,,,,,,,@@@(@@@@@
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@.......................@...,,,,,,@/@(@@@@@@
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@.....@.....@....@%%/,,,,,,,@/@(@@@@@@@
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@....................@,,,,,,(///@(@@@@@@@@
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@...............@@%@@@/////@/////@(@@@@@@@@
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@....@%@/@///////////@//@(@@@@@@@@@
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@%@@%@@/@//////////////#/@(@@@@@@@@@@
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@//////////@/////////////////@(@@@@@@@@@@@
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@///////////@#@///////////////@(@@@@@@@@@@@@
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@/////////@@,......//////@///@(@@@@@@@@@@@@@
@@@@@@@@@@@@@@(/////////////////@....@@@.................@///@//@(@@@@@@@@@@@@@@
@@@@@@@@@@@@@/@../////////////@......./@..............@(///@@@@@((@@@@@@@@@@@@@@
@@@@@@@@@@@@@@....@//////////......@(((((((((((((((((((((((((((((@@@@@@@@@@@@@@@
@@@@@@@@@@@@@(.....@////////&@@.@.%///@(@////////////////////((@@@@@@@@@@@@@@@@@
@@@@@@@@@@@@@.......@/////////@@//////&(///////////////////@/((@@@@@@@@@@@@@@@@@
@@@@@@@@@@@%@.........@//////////////@(@//////////////////@/@((@@@@@@@@@@@@@@@@@
@@@@@@@%,.............&@@////@((((((@((///////////////@@///@@((((%@@@@@@@@@@@@@@
@@@%@..........@.....@@@@@@%@@@@((@@@@@(((((((((((((((((%@@@@@@@@@@@@@@@@@@@@@@@
@%%@@/%@@@%%@........*%@@@@@@@@(@@((@@@@@@@@@@@@@@@@@@@@@(@@@((@@@@@@@@@@@@@@@@@
@@@@@@@%@............%%%@@@@@(@@@(#@@@@@@@@@@@@@@@@@@@@@@@(@@@(@@@@@@@@@@@@@@@@@
@@@@@%%%%@@@@@%%%%%%%@@@@@@@(@@%(@@@@@@@@@@@@@@@@@@@@@@@@@(@@@@(@@@@@@@@@@@@@@@@
@@@@@@@@@@@@@@@@@@@@@@@@((((@@((@@@@@@@@@@@@@@@@@@@@@@@@@@@(@@@@(@@(@@@@@@@@@@@@
@@@@@@@@@@@@@@@@@@@@@((((((((((&@(&@@@@@@@@@@@@@@@@@@@@@@@@%(((#((((((((@@@@@@@@
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@((((((((((%@@@@@@@@@@@@@@@@@(((((((((((@@@@@@@@@@@@
@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@%##((((###%@@@@@@@@@@@@@@@@@@@@@@@@@@@ 
        */
        #endregion
        protected override void Update(GameTime gameTime)
        {

            for (int i = 0; i < nums; i++)
            {
            //    Livi[i].Update(new Vector2(GraphicsDevice.Viewport.Width, GraphicsDevice.Viewport.Height));
            }
            MouseState ms = Mouse.GetState();
            base.Update(gameTime);
            bool fail = true;
            int width = squares[1].Texure.Width * 2;
            int corectS = 16;
            if(ms.LeftButton == ButtonState.Released) pres = false;
            if(ms.LeftButton == ButtonState.Pressed && pres == false)
            {
                pres = true;
                for(int i =0;i<nums  ; i++)
                {
                    if (squares[i].activeSquar == true && ms.Position.X < squares[i].Position.X + width && ms.Position.Y < squares[i].Position.Y + width && ms.Position.X > squares[i].Position.X && ms.Position.Y > squares[i].Position.Y)
                    {
                        fail = false;
                        corectS = i;
                        squares[1].score++;
                    }
                }
                if (fail == true)
                {
                    squares[1].miss++;
                    return;
                }
                Random ran = new Random();
                bool b = false;
                while (b == false)
                {
                    int i = ran.Next(0, nums - 1);
                    if (squares[i].activeSquar == false)
                    {
                        b = true;
                        squares[i].activeSquar = true;

                    }
                }
                squares[corectS].activeSquar = false;
            }
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.IndianRed);

            spriteBatch.Begin();
            spriteBatch.DrawString(font, $"score {squares[1].score}", new Vector2(800, 100), Color.Pink);
            spriteBatch.DrawString(font, $"missis {squares[1].miss}", new Vector2(800, 200), Color.Pink); 
            //MathHelper.ToRadians(180);
            for (int i = 0; i < nums; i++)
            {
                if (squares[i].activeSquar == true)
                {
                    squares[i].Draw(spriteBatch);
                }
            }

            spriteBatch.End();

            // TODO: Add your drawing code here

            base.Draw(gameTime);
            
        }
    }
   
}