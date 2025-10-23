using System.Data;
using System.Drawing;
using System.Security.Principal;

namespace conect_69
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();


        }
        Button[] slots = new Button[7];
        bool Colr = false;
        int pp;
        //false is blue
        //true is red
        Panel[,] panels = new Panel[6,7];
        TileStates[,] stae = new TileStates[6,7];
        int lowestVal ( int but)
        {
            for(int i = 5; i > -1; i --)
            {
                if (stae[i,but] == TileStates.E)
                {
                    return i;
                }
               

            }
            return 100;
        }
        void win(TileStates thing, string cooolor)
        {
            for (int i = 0; i < 7; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (stae[j,i] == thing && stae[j+1,i] == thing && stae[j+2,i] == thing && stae[3 + j,i] == thing )
                    {
                        MessageBox.Show($"{cooolor} won");
                        pp++;
                    }
                }
            }
            for (int i = 0; i < 6; i++)
            {
                for (int l = 0; l < 4; l++)
                {
                    if (stae[ i,1 + l ] == thing && stae[i,l] == thing && stae[ i,2 + l] == thing && stae[ i,3 + l ] == thing)
                    {
                        MessageBox.Show($"{cooolor} won");
                        pp++;
                    } 
                }
            }
            for (int i = 0; i < 3; i++)
            {
               for (int j = 0; j < 4; j++)
               {
                  if (stae[i, j] == thing && stae[i + 1, j + 1] == thing && stae[i + 2, j + 2] == thing && stae[i + 3, j + 3] == thing)
                  {
                      MessageBox.Show($"{cooolor} won");
                       pp++;
                  }
               }
            }
            
            for (int i = 0; i < 3; i++)
            {
                for (int j = 5; j >2; j--)
                {
                    if (stae[i, j] == thing && stae[i + 1, j - 1] == thing && stae[i + 2, j - 2] == thing && stae[i + 3, j - 3] == thing)
                    {
                        MessageBox.Show($"{cooolor} won");
                        pp++;
                    }
                }
            }
         

        }
        void winn(TileStates thing )
        {
            for (int i = 0; i <  7; i++)
            {
               // if (stae[i, ] == thing)
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < 7; i ++)
            {
                Button b1 = new Button();
                b1.Tag = i;
                Controls.Add(b1);
                b1.Location = new Point(i * 100,25);
                slots[i ] = b1;
                b1.Text = "_";
                b1.Click += butonedPrased;

            }
            for (int i = 0; i < 7; i++)
            {
                for (int L = 0; L < 6; L++)
                {
                    Panel p1 = new Panel();
                    Controls.Add(p1);
                    p1.Location = new Point(i * 100, L * 100);
                    panels[L,i] = p1;
                    p1.Width = 90;
                    p1.Height = 90;
                    p1.BackColor = Color.AliceBlue;
                    stae[ L,i] = TileStates.E ;

                }
            }
        }
        private void butonedPrased(object sender, EventArgs e)
        {
            Button butin = (Button)sender;
            if (lowestVal((int)butin.Tag) <=  5 && Colr == false )
            {
                panels[lowestVal((int)butin.Tag), (int)butin.Tag].BackColor = Color.Blue;
                stae[lowestVal((int)butin.Tag),(int)butin.Tag] = TileStates.B;

                Colr= true;
                win(TileStates.B, "Blue" );
            }
            else if (lowestVal((int)butin.Tag)<= 5 && Colr == true)
            {
                panels[ lowestVal((int)butin.Tag), (int)butin.Tag].BackColor = Color.Red;
                stae[lowestVal((int)butin.Tag),(int)butin.Tag] = TileStates.R;
                Colr= false;
                win(TileStates.R, "Red");
            }


        }
    }
} 