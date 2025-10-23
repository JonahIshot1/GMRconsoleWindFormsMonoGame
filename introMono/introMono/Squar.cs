using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq; 
using System.Text;
using System.Threading.Tasks;
using static System.Formats.Asn1.AsnWriter;
using System.Security.Principal;
using System.Security.Cryptography;

namespace AimTrainer
{
    internal class Squar: Sproote
    {
        public bool activeSquar;
        public int score;
        public int num;
        public int miss;

        public Squar(bool active, int scor, int mis, bool touche,Vector2 pos,Vector2 scale,Texture2D text,Color col,Vector2 sed,int nun)
            : base(pos,sed,text,col,touche)
        {
            activeSquar = active;
            score = scor;
            miss = mis;
            num = nun;
            


        }
        public static Squar[] Create(Texture2D text, Point squareSiz, Point amountS)
        {
            int count = 0;
            Squar[] squares= new Squar[amountS.X*amountS.Y];
            for (int i = 0; i < amountS.X ; i++)
            {
                for (int l = 0; l < amountS.Y ; l++)
                { 
                    squares[count] = new Squar(false, 0, 0, false, new Vector2(10 + i * squareSiz.X, 10 + l * squareSiz.Y), new Vector2(0, 0), text, Color.WhiteSmoke, new Vector2(0, 0),3);
                    count += 1;
                }
            }
            return squares;
        }
            
       
         
    //    0  1  2  3 
    //    4  5  6  7
    //    8  9  10 11
    //    12 13 14 15


    }
}
