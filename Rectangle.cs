namespace Polymorfism
{
    internal class Rectangle : Geometry
    {
        public int Base;
        public int height;

        public Rectangle()
        {
            Base = 5;
            height = 4;
        }

        public override double Area()
        {
            Console.Write("Rektangelns area är: ");
            return Base * height;
        }
    }
}
