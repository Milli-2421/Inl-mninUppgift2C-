using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InlämninUppgift2C_
{
    public class Dragon : Enemy
    {
        public Dragon(string name = "Dragon", int maxHP = 40, int damage = 20, int goldreward = 12) :
            base(name, maxHP, damage, goldreward)
        {
        }
        public override void Attack(Player player)
        {
            Console.WriteLine($"{Name} breathes fire on {player.Name}! It's super effective!");
            player.TakeDamage(Damage + 5); 
        }

    }
}
