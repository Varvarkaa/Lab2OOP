using System;

namespace Lab2OOP
{
    public abstract class Unit : GameObject
    {
        public float Hp { get; protected set; }
        public bool IsAlive { get; protected set; }

        protected Unit(int id, string name, int x, int y, float hp)
            : base(id, name, x, y)
        {
            Hp = hp;
            IsAlive = true;
        }

        public void ReceiveDamage(float damage)
        {
            Hp -= damage;
            if (Hp <= 0)
            {
                Hp = 0;
                IsAlive = false;
                Console.WriteLine($"{Name} погиб!");
            }
        }
    }
}