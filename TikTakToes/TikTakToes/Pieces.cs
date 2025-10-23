using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TikTakToes
{
    internal class Pieces:Sprite
    {
        public SquareValues value;
        int BoardPos;
        public Pieces(Vector2 pos,Vector2 size,Texture2D text,SquareValues value):base(pos, size,text) 
        {
            //boardPos = BoardPos;
            this.value = value;
        }


    }
}
