using System;

namespace Lab2OOP
{
    public abstract class Building : GameObject
    {
        public bool IsBuilt { get; protected set; }

        protected Building(int id, string name, int x, int y)
            : base(id, name, x, y)
        {
            IsBuilt = false;
        }

        public void Build()
        {
            IsBuilt = true;
            Console.WriteLine($"{Name} построен.");
        }
    }
}