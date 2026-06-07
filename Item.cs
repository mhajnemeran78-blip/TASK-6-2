using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    internal class Item
    {
        public int Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }

        public Item(string name, string description, int price)
        {
            Name = name;
            Description = description;
            Price = price;
        }

        public override string ToString()
        {
            return "Code: " + Code +
                   " Name: " + Name +
                   ", Description: " + Description +
                   ", Price: " + Price;
        }
    }
}
