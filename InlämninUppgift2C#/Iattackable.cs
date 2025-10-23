using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InlämninUppgift2C_
{

    public interface IAttackable
    
    {
        int HP { get; }
        void TakeDamage(int damage);
    }

     
       
    
}
