using System;
using System.Collections.Generic;
using System.Text;

namespace o14
{
    internal class Player
    {
        public int Health { get; private set; } = 100;
        

        public void TakeDamage(int damage)
        {
            Console.WriteLine($"Player takes {damage} damage");
            Health -= damage;
            if (Health < 0)
            {
                Health = 0;
            }
            Console.WriteLine($"Health: {Health}");
        }

        public void Heal(int damage)
        {
            Console.WriteLine($"Player heals {damage} damage");
            Health += damage;
            if (Health > 100)
            {
                Health = 100;
            }
            Console.WriteLine($"Health: {Health}");
        }
    }
}
