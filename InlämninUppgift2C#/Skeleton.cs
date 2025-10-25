using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InlämninUppgift2C_
{
    public class Skeleton : Enemy
    {
        public Skeleton(string name = "Skeleton", int maxHP = 60, int damage = 30, int goldreward = 5) : 
            base(name, maxHP, damage, goldreward)
        {
        }
        public override void Attack(Player player, int damage)
        {
            player.TakeDamage(damage);
        }

    }
}


