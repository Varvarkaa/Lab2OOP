using System;

namespace Lab2OOP
{
    public class MobileHome : Building, IMovable
    {
        public MobileHome(int id, string name, int x, int y)
            : base(id, name, x, y) { }

        public void Move(int newX, int newY)
        {
            X = newX;
            Y = newY;
            Console.WriteLine($"Дом на колесах {Name} переехал на ({X}, {Y})");
        }
    }
}