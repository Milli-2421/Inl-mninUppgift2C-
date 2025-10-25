using InlämninUppgift2C_.InlämninUppgift2C_;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace InlämninUppgift2C_
{


    public class Game
    {


        Player player;
        Enemy enemy;
        bool Playing = true;
        static Random random = new Random();



        public void Play()
        {
            Console.WriteLine("Welcome to this game! please inter your player name (You can dope your player as you want)");
            string PlayerName = Console.ReadLine();

            Console.WriteLine("Choose  your class: between  Warrior, Mage or Something else");
            string ClassChoice = Console.ReadLine().Trim().ToLower();
            player = new Player(PlayerName, ClassChoice);

            Menu();


            while (Playing)

            {
                Console.Write("Enter your choice: 1 to 6 \n");
                string choice = Console.ReadLine();

                if (!int.TryParse(choice, out int Choose))
                {
                    Console.WriteLine("Invalid cohice! Please enter a number between 1 and 6.");
                    continue; 
                }

                switch (Choose)
                {
                    case 1:
                        Fight();
                        break;

                    case 2:
                        Rest();
                        break;
                    case 3:
                        Loot();
                        break;
                    case 4:
                        Status();
                        break;
                    case 5:
                        player.ShowInventory();
                        break;

                       
                    case 6:
                        Quit();
                        Playing = false;

                        break;

                    default:
                        Console.WriteLine("Invalid Choice! please choose again!!!");
                        break;



                }
               

            }
        }
        public void Menu()
        {
            Console.WriteLine("======== Menu =========");
            Console.WriteLine("[1] Fight");
            Console.WriteLine("[2] Rest");
            Console.WriteLine("[3] Loot");
            Console.WriteLine("[4] Status");
            Console.WriteLine("[5] Inventory");
            Console.WriteLine("[6] Quit");
            Console.WriteLine("Choose");


          

        }



        public void Fight()
        {
            Console.WriteLine($"The game starts");
            int EnemeyChoice = random.Next(1, 4);

            if (EnemeyChoice == 1)
            {
                enemy = new Goblin();
                Console.WriteLine($"Your enemy is {enemy.Name}. {enemy.Name}  has {enemy.MaxHP} " +
                    $"MaxHP and {enemy.Damage} damage.");
            }

            else if (EnemeyChoice == 2)
            {
                enemy = new Skeleton();
                Console.WriteLine($"Your enemy is {enemy.Name}. {enemy.Name}  has {enemy.MaxHP} " +
                    $"MaxHP and {enemy.Damage} damage.");
            }
            else if (EnemeyChoice == 3)
            {
                enemy = new Dragon();
                Console.WriteLine($"Your enemy is {enemy.Name}. {enemy.Name}  has {enemy.MaxHP} " +
                   $"MaxHP and {enemy.Damage} damage.");
            }
            else
            {
                Console.WriteLine("No enemy found try again please");
            }

            while (player.HP > 0 && enemy.HP > 0)
            {
                Console.WriteLine("\n=== BATTLE ===");
                Console.WriteLine("[1] Attack ");
                Console.WriteLine("[2] Heal");
                Console.WriteLine("[3] Run");
                Console.Write("Choose from the Battle menu:\n");

                string battelchoice = Console.ReadLine();

                if (!int.TryParse(battelchoice, out int battleChoice))
                {
                    Console.WriteLine("Invalid choice! Please enter a number between 1 and 3.");
                    continue;
                }

                switch (battleChoice)
                {
                    case 1:

                        int playerdamageAmount = random.Next(5, player.Damage + 1);
                        int enemyDamageAmount = random.Next(5, enemy.Damage + 1);
                        int AmountOfGoldReward= random.Next(1, enemy.GoldReward + 1);


                        player.Attack(enemy , playerdamageAmount);
                        Console.WriteLine($"{player.Name} attacks {enemy.Name} for {playerdamageAmount} damage!" +
                            $"{enemy.Name} has {enemy.HP}/{enemy.MaxHP}");
                            Console.WriteLine("current HP= {enemy.HP}");


                        if (enemy.HP <= 0)
                        {
                            Console.WriteLine($"{enemy.Name} has been defeated!");
                            player.AddGold(enemy.GoldReward);
                            Console.WriteLine($"{player.Name} received {AmountOfGoldReward} gold. Total: {player.Gold}");
                            break; 
                        }

              
                        enemy.Attack(player, enemyDamageAmount);
                        Console.WriteLine($"{enemy.Name} attacks {player.Name} for {enemyDamageAmount} damage!" +
                            $"{player.Name} has {player.HP}/{player.MaxHP}");
                            Console.WriteLine($"Current HP= {player.HP}");


                        if (player.HP <= 0)
                        {
                            Console.WriteLine($"{player.Name} has been defeated...");
                            GameOver();
                            break;
                        }

                        break;



                    case 2:
                        int healAmount = random.Next(5, 10);
                        player.Heal(healAmount);
                        Console.WriteLine($"{player.Name} healed for {healAmount} HP. Current HP: {player.HP}/{player.MaxHP}");
                   
                     break;

                    case 3:
                        Console.WriteLine($"{player.Name} run away from the battle!");

                        return;
                    default:
                        Console.WriteLine("Invalid Choice: please choose again!!! 1 - 3 ");
                        break;
                }

                {


                }

            }


        }

        public void Rest()
        {
            int healAmount = random.Next(5, 10);
            Console.WriteLine($"{player.Name} resting and recover health again");
            player.Heal(healAmount);


        }



        public void Loot()
        {
            int lootChance = random.Next(1, 4);
            Item foundItem;

            if (lootChance == 1)
                foundItem = new Item("Health Potion", "Restores 20 HP");
            else if (lootChance == 2)
                foundItem = new Item("Magic Ring", "Adds +5 Damage");
            else
                foundItem = new Item("Gold Coin", "Just shiny!");

            player.AddItem(foundItem);
        }


        public void Status()
        {
            player.PlayerStatus();
        }
        public void Quit()
        {
            Playing = false;
            Console.WriteLine(" You quieted the game!!");

        }

        public void GameOver()
        {
            Playing= false;
            Console.WriteLine("Game Over!");
            Console.WriteLine("Thank you for playing Do you want to play again answer Yes/No");
            string playAgain = Console.ReadLine().Trim().ToLower();
            if (playAgain == "yes")
            {
                Play();
            }
            else
            {
                Console.WriteLine("Goodbye Welcome Back!!!");

            }
        }
    }
}


