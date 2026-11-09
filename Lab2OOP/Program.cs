using System;

namespace Lab2OOP
{
    class Program
    {
        static void Main(string[] args)
        {
            Archer archer = new Archer(1, "Робин Гуд", 10, 10, 100.0f);
            Fort fort = new Fort(2, "Каменная стена", 50, 50);
            MobileHome mobileHome = new MobileHome(3, "Фургон", 20, 20);

            Console.WriteLine($"Лучник: {archer.GetName()}, ID: {archer.GetId()}, Координаты: ({archer.GetX()}, {archer.GetY()})");
            Console.WriteLine($"Лучник жив? {archer.IsAlive}. Здоровье: {archer.Hp}");

            fort.Build();
            Console.WriteLine($"Крепость построена? {fort.IsBuilt}");

            fort.Attack(archer);
            Console.WriteLine($"Здоровье лучника после атаки: {archer.Hp}");

            Archer enemy = new Archer(4, "Враг", 15, 15, 50.0f);
            archer.Attack(enemy);
            Console.WriteLine($"Здоровье врага после атаки: {enemy.Hp}");

            archer.Move(5, 5);
            mobileHome.Move(25, 25);

            Console.ReadKey();
        }
    }
}