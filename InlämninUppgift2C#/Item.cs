using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InlämninUppgift2C_
{
    namespace InlämninUppgift2C_
    {
        public class Item
        {
            public string Name { get; private set; }
            public string Description { get; private set; }

            public Item(string name, string description)
            {
                Name = name;
                Description = description;
            }

            public void ShowInfo()
            {
                Console.WriteLine($"{Name} – {Description}");
            }
        }
    }

}
