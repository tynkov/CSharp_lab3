using ClassLibrary1;
namespace Task_1
{
    public class Program
    {
        static void Main()
        {
            Vector x = new Vector(3, 4, 5);
            Vector y = new Vector(2, 7, 9);
            Console.WriteLine(x + y);
            Console.WriteLine(x * y);
            Console.WriteLine(x * 2);
            Console.WriteLine(x != y);
            Console.WriteLine(x == y);
            Console.WriteLine(x > y);
            Console.WriteLine(x < y);
            Console.WriteLine(x >= y);
            Console.WriteLine(x <= y);
        }
    }

}
