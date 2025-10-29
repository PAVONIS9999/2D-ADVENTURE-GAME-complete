using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using static _2D_ADVENTURE_GAME.Level;

namespace _2D_ADVENTURE_GAME
{
    internal class GameEngine
    {
        //variables
        private Level Level;
        private HeroTile TempHero;
        private GameState State = GameState.InProgress;
        private int NumberOfLevels;
        private int heroMove = 0;

        public int MIN_SIZE = 10;
        public int MAX_SIZE = 20;
        private int currentLevelNumber = 1;
        private int numberofpickups;
        

        public GameEngine(int levels) // constructor which initializes number of levels field.
        {

            NumberOfLevels = levels;
            Random rnd = new Random();


            Level = new Level(rnd.Next(MIN_SIZE, MAX_SIZE + 1), rnd.Next(MIN_SIZE, MAX_SIZE + 1), currentLevelNumber, numberofpickups);//genrating a random numbers between max and min value to create a level

        }

        public override string ToString()
        {
            if (State == GameState.Complete) //checking if game is complete
            {
                MessageBox.Show("CONGRATULATIONS ON BEATING THE LEVEL");// displaying message if game is complete
            }
            else if (State == GameState.InProgress) //checking if game is still in progress
            {
                return Level.ToString();
            }
            if (State == GameState.GameOver) {
                MessageBox.Show("Snaaaaaaake!........Snaaaaaaaaaaakkkkkke.....");// if game over displaying message
            }
            return Level.ToString();
        }

        public PickUpTile PickUpTile => PickUpTile;

        public PickUpTile GetPickUpTile(PickUpTile pickUpTile)
        {
            return pickUpTile;
        }

        public bool MoveHero(Level.Direction direction, PickUpTile pickUpTile) //method to move hero
        {
            HeroTile hero = Level.Hero;
            if (hero == null)
            {
                return false;

            }
            Tile targetTile = hero.Vision[(int)direction];
            if (targetTile is ExitTile)
            {
                if (currentLevelNumber >= NumberOfLevels)
                {
                    State = GameState.Complete;
                    return false;
                }
                else
                {

                    NextLevel();
                    return true;
                }
            }
            if (targetTile is PickUpTile) {
                pickUpTile.ApplyEffect(hero);
            }

            if (targetTile is EmptyTile)
            {
                Level.SwopTiles(hero, targetTile);
                Level.UpdateVision(); // updated UpdateVison method to call the level vision method instead of the heros method
                return true;
            }
            return false;
        }

        public void TriggerMovement(Level.Direction direction, GameState gameState) //method to move hero when a button is clciked
        {
            if (gameState == GameState.GameOver) {
                return;
            }
            // Calling movehero
            MoveHero(direction, GetPickUpTile(PickUpTile));


            if (MoveHero(direction, GetPickUpTile(PickUpTile)))
            {

                heroMove++;


                if (heroMove >= 2)
                {

                    heroMove = 0;
                    MoveEnemies(); //m ethod called when hero has 2 succesful moves
                }
            }


        }
        public enum GameState // state of game
        {
            InProgress,
            Complete,
            GameOver
        }
        public void NextLevel() // create new level
        {
            currentLevelNumber++; //increase level
            TempHero = Level.Hero;
            Random rand = new Random(); //randomise

            Level = new Level(rand.Next(MIN_SIZE, MAX_SIZE + 1), rand.Next(MIN_SIZE, MAX_SIZE + 1), currentLevelNumber, TempHero);


        }
        private void MoveEnemies() //method with conditions for enemy movement
        {

            for (int i = 0; i < Level.enemyTiles.Length; i++)
            {

                EnemyTile enemy = Level.enemyTiles[i];

                if (enemy != null) //if enemy is dead it skips
                {
                    Tile targetTile;


                    if (enemy.GetMove(out targetTile) && targetTile != null)
                    {
                        if (targetTile is EmptyTile || targetTile is HeroTile)
                        {
                            Level.SwopTiles(enemy, targetTile); //swop tile method called when the enemy has a move

                            Level.UpdateVision();
                        }
                    }
                }
            }

        }
        //hero attacking in each direction
        private  bool HeroAttack(Level.Direction direction)
        {
            Tile[] heroVision = TempHero.vision;
            Tile targetTile = heroVision[(int)direction];

            if (targetTile is CharacterTile) {
                CharacterTile characterTarget = (CharacterTile)targetTile;
                
                TempHero.Attack(characterTarget);
                return true;
            }
            return false;

        }
        //getting hero attack
        public void TriggerAttack(Level.Direction direction,GameState gameState)
        {
            if(gameState == GameState.GameOver)
            {
                return;
            }

            bool attackSuccessful = HeroAttack(direction);
            if (attackSuccessful)
            {
                EnemiesAttack();
                
            }

            HeroAttack(direction);



        }
        // enemy attacking
        private void EnemiesAttack()
        {
            for (int i = 0; i < Level.enemyTiles.Length; i++)
            {
                CharacterTile enemy = Level.enemyTiles[i];
                if (!enemy.IsDead)
                {
                    CharacterTile[] targets = enemy.GetTargets();

                    for (int j = 0; j < targets.Length; j++)
                    {
                        CharacterTile target = targets[j];
                        enemy.attack(target);
                    }

                }
            }
            
        }
        //public void SaveGame(string filePath = "gamesave.dat")
        //{
            //try
            ///{
                //GameSaveData saveData = new GameSaveData(NumberOfLevels, currentLevelNumber);
               /// using (FileStream stream = new FileStream(filePath, FileMode.Create)) ;
               // {
                    //BinaryFormatter formatter = new BinaryFormatter();
                //}


            //}
        //}
        
       
        //displaying hero stats
        public string HeroStats
        {
            get
            {
                return "Hero - HP: {hero.HitPoints}/{hero.MaxHitPoints}";
            }
        }
    }
}
