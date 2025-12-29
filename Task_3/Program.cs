using ClassLibrary1;
namespace Task_3
{
    public class Program()
    {
        static void Main()
        {
            double USD_RUB;
            Console.WriteLine("Введите стоимость 1 доллара в рублях: ");
            USD_RUB = double.Parse(Console.ReadLine());
            double USD_EUR;
            Console.WriteLine("Введите стоимость 1 доллара в евро: ");
            USD_EUR = double.Parse(Console.ReadLine());
            double EU_RUB;
            Console.WriteLine("Введите стоимость 1 евро в рублях: ");
            EU_RUB = double.Parse(Console.ReadLine());
            CurrencyUSD x = new CurrencyUSD(200, USD_RUB, USD_EUR);

            Console.WriteLine(Environment.NewLine);

            Console.WriteLine("USD");
            Console.WriteLine($"USD: {x.value} ");
            CurrencyEUR y = (CurrencyEUR)x;
            Console.WriteLine($"EUR: {y.value} ");
            CurrencyRUB z = (CurrencyRUB)x;
            Console.WriteLine($"RUB: {z.value} ");

            Console.WriteLine(Environment.NewLine);

            Console.WriteLine("EUR");
            CurrencyEUR d = new CurrencyEUR(200, EU_RUB, USD_EUR);
            Console.WriteLine($"EUR: {d.value} ");
            CurrencyUSD g = (CurrencyUSD)d;
            Console.WriteLine($"USD: {g.value} ");
            CurrencyRUB q = (CurrencyRUB)d;
            Console.WriteLine($"RUB: {q.value} ");
            Console.WriteLine(Environment.NewLine);

            Console.WriteLine("RUB");
            CurrencyRUB e = new CurrencyRUB(200, USD_RUB, EU_RUB);
            Console.WriteLine($"RUB: {e.value} ");
            CurrencyUSD f = (CurrencyUSD)e;
            Console.WriteLine($"USD: {f.value} ");
            CurrencyEUR h = (CurrencyEUR)e;
            Console.WriteLine($"EUR: {h.value} ");
            Console.WriteLine(Environment.NewLine);
        }
    }

}