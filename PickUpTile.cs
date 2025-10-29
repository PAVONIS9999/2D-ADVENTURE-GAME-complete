using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2D_ADVENTURE_GAME
{
     abstract class PickUpTile : Tile //inherting from tile class
    {
        public PickUpTile(Position position) : base(position) { }
        public abstract void ApplyEffect(CharacterTile target);

      
    }
}
