namespace mssa_2._4._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Input the value for X coordinate :");
            int x = int.Parse(Console.ReadLine());

            Console.WriteLine("Input the value for Y coordinate :");
            int y = int.Parse(Console.ReadLine());

            string quadrant;

            if (x > 0 && y > 0)
                quadrant = "First quadrant";
            else if (x < 0 && y > 0)
                quadrant = "Second quadrant";
            else if (x < 0 && y < 0) 
                quadrant = "Third quadrant";
            else if (x > 0 && y < 0)
                quadrant = "Fourth quadrant"; 
            else if (x == 0 && y == 0) 
                quadrant = "at the Origin"; 
            else if (x == 0)
                quadrant = "on the Y axis";
            else /// y == 0 
                quadrant = "on the X axis"; 

            Console.WriteLine($"The coordinate point ({x},{y}) lies in the {quadrant}.");
        }
    }
}
