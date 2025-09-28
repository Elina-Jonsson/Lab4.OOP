namespace Lab4.OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
             // create a new circle object with radius 5
               Circle circle1 = new Circle(5);
           
            // calls GetArea method to calculate area of circle 1
               double area1 = circle1.GetArea();

            // prints out area
               Console.WriteLine($"Arean av cirkeln med radien 5 är: {area1}");

               Circle circle2 = new Circle(6);
               double area2 = circle2.GetArea();
               Console.WriteLine($"Arean av cirklen med radien 6 är: {area2}");

           

            // program där jag frågar användaren efter radie och inte hårdkodar 5 & 6
           /* double radius1;
            double radius2;

            // ask user for radius 1
            Console.Write("Ange radien för den första cirkeln: ");
            while (!ValidRadius(out radius1))
            {
                Console.Write("Ogiltig radie. Ange ett positivt tal: ");
            }

            // ask user for radius 2
            Console.Write("Ange radien för den andra cirkeln: ");
            while (!ValidRadius(out radius2))
            {
                Console.Write("Ogiltig radie. Ange ett positivt tal: ");
            }

            // create two objects of Circle class
            Circle circle1 = new Circle(radius1);
            Circle circle2 = new Circle(radius2);

            // prints out area for both circles
            Console.WriteLine($"Arean av första cirkeln är: {circle1.GetArea()}");
            Console.WriteLine($"Arean av andra cirkeln är: {circle2.GetArea()}");
        }

        // method that controls if user puts in valid number 
        static bool ValidRadius(out double radius)
        {
            if (double.TryParse(Console.ReadLine(), out radius))
            {
                if (radius >= 0)
                {
                    return true;
                }
            }

            radius = 0;
            return false;
           */

        }
    }
}
