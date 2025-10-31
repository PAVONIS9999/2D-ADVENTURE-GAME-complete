using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2D_ADVENTURE_GAME
{
    internal class TyrantTile : EnemyTile
    {
        public TyrantTile(Position position, Level level) : base (position, 15, 5, level) 
        { 

        }

        public override char Display //overriden display property to give Tyrant enemy type a character
        {
            get
            {
                if (IsDead)

                    return 'X';
                else return '§';
            }

        }

        public override bool GetMove(out Tile tile) //overidden GetMove method.
        {
            tile = null;

            if ( X < level.Hero.X && level.ArrayTile[X + 1, Y] is EmptyTile)
            {
                tile = level.ArrayTile[X + 1, Y];
                return true;
            }

            else if (X < level.Hero.X && level.ArrayTile[X - 1, Y] is EmptyTile)
            {
                tile = level.ArrayTile[X - 1, Y];
                return true;
            }

            if (Y < level.Hero.Y && level.ArrayTile[X, Y + 1] is EmptyTile)
            {
                tile = level.ArrayTile[X, Y + 1];
                return true;
            }

            else if (Y < level.Hero.Y && level.ArrayTile[X, Y - 1] is EmptyTile)
            {
                tile = level.ArrayTile[X, Y - 1];
                return true;
            }

            return false;
        }


        public override CharacterTile[] GetTargets()
        {
            int targetCount = 0; //variable to keep track of target

            for (int i = 0; i < level.WiDth; i++) // count for how many character tiles are in row
            {
                if (level.ArrayTile[i, Y] is CharacterTile)
                    targetCount++;
            }

            for (int j = 0; j < level.HeiGht; j++) // count for how many character tiles are in column
            {
                if (level.ArrayTile[X, j] is CharacterTile)
                    targetCount++;
            }

            if (level.ArrayTile[X, Y] is CharacterTile) // condition to remove a target if tyrant is counted twice
                targetCount--;

            CharacterTile[] targets = new CharacterTile[targetCount];
            int pos = 0;

            for (int i = 0; i < level.HeiGht; i++) //adding character tiles in same row
            {
                if (level.ArrayTile[i, Y] is CharacterTile c && c != this)
                {
                    targets[pos++] = c;
                }
            }

            for (int j = 0; j < level.WiDth; j++) //adding character tiles in same column
            {
                if (level.ArrayTile[X, j] is CharacterTile c && c != this)
                {
                    targets[pos++] = c;
                }
            }

            return targets;
        }

    }
}
