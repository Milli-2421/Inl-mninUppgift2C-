using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InlämninUppgift2C_
{
    public class Dragon : Enemy
    {
        public Dragon(string name = "Dragon", int maxHP = 80, int damage = 40, int goldreward = 12) :
            base(name, maxHP, damage, goldreward)
        {
        }
        public override void Attack(Player player, int damage )
        {
            player.TakeDamage(damage);
        }

    }
}
