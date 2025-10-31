using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2D_ADVENTURE_GAME
{
    internal class AttackBuffPickupTile : PickUpTile
    {
        public AttackBuffPickupTile(Position position) : base(position)
        {

        }

        public override void ApplyEffect(CharacterTile target) //overriding Apply effect method
        {
            target.SetDoubleDamage(3);
        }

        public override char Display // overriding display method
        {
            get
            {
                return '*';
            }
        }
    }
}
