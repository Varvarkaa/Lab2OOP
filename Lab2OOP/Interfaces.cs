namespace Lab2OOP
{
    public interface IAttacker
    {
        void Attack(Unit unit);
    }

    public interface IMovable
    {
        void Move(int newX, int newY);
    }
}