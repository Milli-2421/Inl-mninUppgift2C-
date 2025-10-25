using InlämninUppgift2C_;
using InlämninUppgift2C_.InlämninUppgift2C_;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace InlämninUppgift2C_
{
    public class Player: IAttackable
    {
        public List<Item> Inventory { get; private set; }

        public string Name { get; private set; }
        public string ClassChoice { get; private set; }
        public int MaxHP { get; private set; }
        public int Damage { get; private set; }
        public int HP { get; set; }
        public int Gold { get; set; }
        static Random random = new Random();

        public Player(string name, string classChoice)
        {
            Inventory = new List<Item>();
            Name = name;
            ClassChoice = classChoice;
            Gold = 0;
       
            if (ClassChoice == "warrior")
            {
                MaxHP = 120;
                Damage = 45;

            }
            
            else  if (ClassChoice == "mage")
            {
                MaxHP = 100;
                Damage = 40;

            }

            else
            {
                MaxHP = 80;
                Damage = 35;

            }
    


            HP = MaxHP;

            Console.WriteLine($"You have chosen the {ClassChoice} class. So your max Hp is {MaxHP} and your damage is {Damage}.");
               
            


        }

        public void TakeDamage(int damage)
        {

            HP -= damage;
            if (HP < 0)
            {
                HP = 0;

            }         
       
                      

        }
        
        public void Heal(int heal)
        {
            HP += heal;
            if (HP > MaxHP)
            {
                HP = MaxHP;
            }

            Console.WriteLine($"{Name} Healed {heal} HP! Current HP= {HP} / {MaxHP}");

        }

        public void AddGold(int gold )
        {
            Gold += gold;
            Console.WriteLine($"{Name} Earned {gold} gold! current gold is {Gold}");
        }

        public void PlayerStatus() 
        {
            Console.WriteLine("========Player status ========");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Player's  class: {ClassChoice}");
            Console.WriteLine($"Player's max {MaxHP} ");
            Console.WriteLine($"Player's  current HP: {HP} / {MaxHP}");
            Console.WriteLine($"Player's  Damage: {Damage}");
            Console.WriteLine($"Player's  gold: {Gold}");
            Console.WriteLine("==============================");

        }
        public void AddItem(Item item)
        {
            Inventory.Add(item);
            Console.WriteLine($"{Name} picked up: {item.Name}");
        }

        public void ShowInventory()
        {
            Console.WriteLine("===== Inventory =====");
            if (Inventory.Count == 0)
            {
                Console.WriteLine("Inventory is empty!");
            }
            else
            {
                foreach (Item item in Inventory)
                {
                    item.ShowInfo();
                }
            }
       
        }


        public void Attack(Enemy enemy , int damage )
        {

           enemy.TakeDamage(damage);

        }

    }
}


