namespace Polymorfism
{
    internal class Circle: Geometry
    {
        public int radie;

        public Circle()
        {
            radie = 5;
        }

        public override double Area()
        {
            Console.Write("Cirkelns area är: ");
            return Math.Round(radie * radie * Math.PI, 2);
        }
    }
}
