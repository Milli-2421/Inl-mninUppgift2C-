using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InlämninUppgift2C_
{
    public class Goblin : Enemy
    {
        public Goblin(string name= "Goblin", int maxHP = 25, int damage = 11, int goldreward = 8) : base(name, maxHP, damage, goldreward)
        {
        }
        public override void Attack(Player player)
        {
            Console.WriteLine($"{Name} jumps quickly at {player.Name} and bites!");
            player.TakeDamage(Damage - 2);
        }

    }
}
