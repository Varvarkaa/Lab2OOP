namespace Lab2OOP
{
    public abstract class GameObject
    {
        public int Id { get; protected set; }
        public string Name { get; protected set; }
        public int X { get; protected set; }
        public int Y { get; protected set; }

        protected GameObject(int id, string name, int x, int y)
        {
            Id = id;
            Name = name;
            X = x;
            Y = y;
        }

        public int GetId() => Id;
        public string GetName() => Name;
        public int GetX() => X;
        public int GetY() => Y;
    }
}