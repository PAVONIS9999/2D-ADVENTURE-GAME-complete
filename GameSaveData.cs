using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2D_ADVENTURE_GAME
{
    [Serializable]
    public class GameSaveData
    {
        public int NumberOfLevels { get; set; }

        public int CurrentLevelNumber { get; set; }

       // public Level CurrentLevel { get; set; }


        public GameSaveData(int numberOfLevels, int currentLevelNumber)
        {
            NumberOfLevels = numberOfLevels;
            CurrentLevelNumber = currentLevelNumber;
        }
        public GameSaveData() { }  
    }
}

