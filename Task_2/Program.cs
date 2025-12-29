using ClassLibrary1;
namespace Task_2
{
    public class Program
    {
        static void Main()
        {
            Car Porsche = new Car("Porsche", "V12", 300);
            Car Mercedes = new Car("Mercedes", "V8", 278);
            Console.WriteLine(Porsche.Equals(Mercedes));
            Cars_Catalog cat = new Cars_Catalog(Porsche);
            Console.WriteLine(cat[0]);
            cat.Add_To_Cat(Mercedes);
            Console.WriteLine(cat[1]);
        }
    }
}
