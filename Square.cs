namespace Polymorfism
{
    internal class Square : Geometry
    {
        public int side;

        public Square()
        {
            side = 4;
        }

        public override double Area()
        {
            Console.Write("Kvadratens area är: ");
            return side * side;
        }
    }
}
