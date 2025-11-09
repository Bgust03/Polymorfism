namespace Polymorfism
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Geometry rectangle = new Rectangle(); // Här använder jag polymorfism när jag gör en Geometry objekt men - 
            Geometry square = new Square();       // som refererar till Rectangle klassen
            Geometry circle = new Circle();

            Geometry[] shapes = { rectangle, square, circle }; // Här är ett till exempel där jag kan lägga alla former -           
                                                               // i en gemensam array eftersom att alla tillhör -
                                                               // Geometry klassen som alla klasser ärver av
            foreach (Geometry shape in shapes)
            {
                Console.WriteLine(shape.Area());
                Console.WriteLine();
            }
        }
    }
}
