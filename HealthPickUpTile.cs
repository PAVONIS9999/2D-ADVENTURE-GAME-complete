using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2D_ADVENTURE_GAME
{
    internal class HealthPickUpTile : PickUpTile
    {
        public HealthPickUpTile(Position position) : base(position){ }// healing the hero

        public override void ApplyEffect(CharacterTile character)
        {
            character.Heal(10);
        }
        public override char Display
        {
            get
            {
                return '+';
            }
        }
    }
}
