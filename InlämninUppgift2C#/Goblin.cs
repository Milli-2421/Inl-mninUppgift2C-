using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InlämninUppgift2C_
{
    public class Goblin : Enemy
    {
        public Goblin(string name= "Goblin", int maxHP = 70, int damage = 35, int goldreward = 8) 
            : base(name, maxHP, damage, goldreward)
        {
        }
        public override void Attack(Player player, int damage)
        {
            player.TakeDamage(damage);
        }

    }
}
