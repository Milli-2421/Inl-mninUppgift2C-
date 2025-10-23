using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InlämninUppgift2C_
{
    public class Skeleton : Enemy
    {
        public Skeleton(string name = "Skeleton", int maxHP = 30, int damage = 15, int goldreward = 10) : 
            base(name, maxHP, damage, goldreward)
        {
        }
        public override void Attack(Player player)
        {
            Console.WriteLine($"{Name} swings its rusty sword at {player.Name}!");
            player.TakeDamage(Damage); 
        }

    }
}


