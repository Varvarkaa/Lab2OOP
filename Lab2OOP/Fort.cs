using System;

namespace Lab2OOP
{
    public class Fort : Building, IAttacker
    {
        public Fort(int id, string name, int x, int y)
            : base(id, name, x, y) { }

        public void Attack(Unit unit)
        {
            Console.WriteLine($"Крепость {Name} стреляет из пушки по {unit.GetName()}");
            unit.ReceiveDamage(50.0f);
        }
    }
}