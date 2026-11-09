using System;

namespace Lab2OOP
{
    public class Archer : Unit, IAttacker, IMovable
    {
        public Archer(int id, string name, int x, int y, float hp)
            : base(id, name, x, y, hp) { }

        public void Attack(Unit unit)
        {
            Console.WriteLine($"{Name} стреляет из лука в {unit.GetName()}");
            unit.ReceiveDamage(10.0f);
        }

        public void Move(int newX, int newY)
        {
            X = newX;
            Y = newY;
            Console.WriteLine($"{Name} переместился на ({X}, {Y})");
        }
    }
}