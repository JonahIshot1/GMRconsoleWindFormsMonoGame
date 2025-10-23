using System.Numerics;

namespace hudredsGame
{
    //C4LgTgrgdgNAJiA1AHwAICYCMBYAUHjAAgEkpgALAewBs4BTMPAbz0LcNQGZCBLMksnQDmDAIZRRAKUpQ6AZwDcrdsrZcBFGvTAAKPsEIBbAJ6lgASlWEWudnY3CxE6bLmEAvEdNklt9gF88QPwQ9SIAYWs8K1RMADYOABZCABFKAGVgCAAzbJ0zKloGQlFzexU
    public partial class Form1 : Form
    {
        
        Bitmap bitmap;
        Graphics gfx;
        static int numBalls = 5;
        Ball[] balls = new Ball[(int)numBalls];
        Random random = new Random();
        Random randy = new Random();
        int score = 0;
        int per = 0;
        int gameOver = 0;
        bool but = false;
        Point mousePosition;
        public Form1()
        {
            InitializeComponent();

            pictureBox1.Size = Size;

            bitmap = new Bitmap(pictureBox1.Size.Width, pictureBox1.Size.Height);
            gfx = Graphics.FromImage(bitmap);

            // gfx.FillEllipse(Brushes.Black, new Rectangle(0, 0, 50, 50));

            pictureBox1.Image = bitmap;

        }




        private void Form1_Load(object sender, EventArgs e)
        {
            gameOver = 1;
            but = true;
        }
        void TouchCheck()

        {
            for (int i = 0; i < numBalls; i++)
            {
                if (gameOver == 2) break;
                int mouseX = mousePosition.X - this.Location.X;
                int mouseY = mousePosition.Y - this.Location.Y;
                Vector2 dis = new Vector2(balls[i].X + balls[i].Width / 2, balls[i].Y + balls[i].Height / 2);
                Vector2 dis2 = new Vector2(mouseX, mouseY);
                if (balls[i].Width / 2 >= Vector2.Distance(dis, dis2))
                {
                    balls[i].IsTouch = true;
                }
                else
                {
                    balls[i].IsTouch = false;
                }
                for (int l = i + 1; l < numBalls; l++)
                {
                    gameOver = balls[i].Bounceball(balls[l]);
                    if (gameOver == 2) break;
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            level.Text = $"level:{(numBalls - 4)}";
            mousePosition = Control.MousePosition;
            if (Control.MouseButtons == MouseButtons.Middle)
            { 
                ;
            }
            if (gameOver == 1)
            {
                button1.BringToFront();
                if (but == true)
                {
                    numBalls++;
                    Array.Resize(ref balls, numBalls);
                    gameOver = 0;
                    score = 0;
                    per = 0;
                    for (int i = 0; i < numBalls; i++)
                    {
                        Color randomColor = Color.FromArgb((byte)random.Next(256), (byte)random.Next(256), (byte)random.Next(256));
                        Brush randomBrush = new SolidBrush(randomColor);
                        balls[i] = new Ball(randy.Next(pictureBox1.Width - 100), randy.Next(pictureBox1.Height - 100), 100, 100, 10, 10, 1, false, randomBrush);
                    }
                    button1.SendToBack();
                }

            }
            if (gameOver == 2)
            {
                numBalls = 5;
                gfx.Clear(Color.Red);
                button1.BringToFront();
                if (but == true)
                {
                    gameOver = 0;
                    score = 0;
                    per = 0;
                    for (int i = 0; i < numBalls; i++)
                    {
                        Color randomColor = Color.FromArgb((byte)random.Next(256), (byte)random.Next(256), (byte)random.Next(256));
                        Brush randomBrush = new SolidBrush(randomColor);
                        balls[i] = new Ball(randy.Next(pictureBox1.Width - 100), randy.Next(pictureBox1.Height - 100), 100, 100, 10, 10, 1, false, randomBrush);
                    }
                    button1.SendToBack();
                }

            }
            but = false;
            if (gameOver == 0)
            {
                gfx.Clear(Color.Pink);
                for (int i = 0; i < numBalls; i++)
                {
                    Point thing = new Point(pictureBox1.Width, pictureBox1.Height);
                    balls[i].Update();
                    balls[i].check(thing);
                }
                for (int i = 0; i < numBalls; i++)
                {
                    gfx.FillEllipse(balls[i].brush, new Rectangle(balls[i].X, balls[i].Y, balls[i].Width, balls[i].Height));
                }
                TouchCheck();
                for (int i = 0; i < numBalls; i++)
                {
                    if (per > 0 / 16 && balls[i].IsTouch == true)
                    {
                        score++;
                        per = 0;
                        balls[i].Width += 2;
                        balls[i].Height += 2;
                        balls[i].X -= 1;
                        balls[i].Y -= 1;
                        if (score / 10 > 19)
                        {
                            gameOver = 1;
                            button1.BringToFront();
                        }
                        break;
                    }
                }
                per++;
                label1.Text = $"score:{score / 10}";
            }
            pictureBox1.Image = bitmap;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            but = true;
        }
    }
}