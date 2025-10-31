using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2D_ADVENTURE_GAME
{
    internal class WarlockTile : EnemyTile
    {
        public WarlockTile(Position position, Level level) : base(position, 10, 5, level)
        {
        }
        public override char Display //overriden display property to give Warlock enemy type a character
        { 
            get
            {
                if (IsDead)

                    return 'X';
                else return '▬';
            }

        }

        public override bool GetMove(out Tile tile) //overidden GetMove method.
        {
            tile = null;
            return false;
        }

        public override CharacterTile[] GetTargets()
        {
            CharacterTile[] targets = new CharacterTile[4];

            if (Y > 0 && level.ArrayTile[X, Y - 1] is CharacterTile up)
                targets[0] = up;
            else
                targets[0] = null;


            if (X > level.WiDth - 1 && level.ArrayTile[X + 1, Y] is CharacterTile right)
                targets[1] = right;
            else
                targets[1] = null;

            if (X > level.HeiGht - 1 && level.ArrayTile[X , Y + 1] is CharacterTile down)
                targets[2] = down;
            else
                targets[2] = null;

            if (X > 0  && level.ArrayTile[X - 1, Y] is CharacterTile left)
                targets[3] = left;
            else
                targets[3] = null;
            return targets;

        }

        


    }
    
}
