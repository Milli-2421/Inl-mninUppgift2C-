using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace InlämninUppgift2C_
{
    public  class Enemy : IAttackable 
    { public string Name { get; private set; }
        public int MaxHP { get; private set; }
        public int Damage { get; private set; }
        public int GoldReward { get; private set; }
        public int HP { get; set; }
        public Enemy(string name, int maxHP, int damage, int goldreward)
        {
            Name = name;
            MaxHP = maxHP;
            Damage = damage;
            GoldReward = goldreward;
            HP = MaxHP;
        }
        public void TakeDamage(int damage)
        {
      
            HP -= damage;
            if (HP < 0)
            {
                HP = 0;
              
            }
        }

        public virtual void Attack(Player player)
        {
            Console.WriteLine($"{Name} attacks {player.Name} for {Damage} damage!!");
            player.TakeDamage(Damage);
        }
     
        
           
         

    }
}
