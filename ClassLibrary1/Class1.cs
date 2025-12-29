using System.Runtime.CompilerServices;

namespace ClassLibrary1
{
    //Задание 1
    public struct Vector
    {
        private int x, y, z;
        public Vector(int x, int y, int z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        private double Length()
        {
            return Math.Sqrt(x * x + y * y + z * z);
        }
        public static Vector operator +(Vector a, Vector b)
        {
            Vector result = new Vector();
            result.x = a.x + b.x;
            result.y = a.y + b.y;
            result.z = a.z + b.z;
            return result;
        }

        public static int operator *(Vector a, Vector b)
        {
            int res;
            res = a.x * b.x + a.y * b.y + a.z * b.z;
            return res;
        }

        public static Vector operator *(Vector a, int b)
        {
            Vector result = new Vector();
            a.x *= b;
            a.y *= b;
            a.z *= b;
            return result;
        }

        public static bool operator !=(Vector a, Vector b) => a.Length() != b.Length();

        public static bool operator ==(Vector a, Vector b) => a.Length() == b.Length();

        public static bool operator >(Vector a, Vector b) => a.Length() > b.Length();

        public static bool operator <(Vector a, Vector b) => a.Length() < b.Length();

        public static bool operator <=(Vector a, Vector b) => a.Length() <= b.Length();

        public static bool operator >=(Vector a, Vector b) => a.Length() >= b.Length();
    }
    //Задание 2
    public class Car
    {
        public string Name { get; set; }
        public string Engine { get; set; }
        public int Max_Speed { get; set; }
        public Car(string name, string engine, int max_Speed)
        {
            Name = name;
            Engine = engine;
            Max_Speed = max_Speed;
        }

        public override string ToString()
        {
            return Name;
        }
    }

    public interface IEquarable<Car>
    {
        bool Equals(Car other);
    }

    public class Cars_Catalog
    {
        private List<Car> cars = new List<Car>();
        public Cars_Catalog(params Car[] Cars)
        {
            foreach (Car x in Cars)
            {
                cars.Add(x);
            }
        }

        public void Add_To_Cat(params Car[] Cars)
        {
            foreach (Car x in Cars)
            {
                cars.Add(x);
            }
        }

        public string this[int index]
        {
            get { return cars[index].Name + " " + cars[index].Engine; }
        }

    }
    //Задание 3
    public class Currency
    {
        protected double Value;
        public double value
        {
            get { return this.Value; }
            set { this.Value = value; }
        }

        public Currency(double Value) => this.Value = Value;
    }

    public class CurrencyUSD : Currency
    {
        private double USD_RUB { get; set; }
        private double USD_EUR { get; set; }
        public CurrencyUSD(double value) : base(value) { }
        public CurrencyUSD(int Value, double USD_RUB, double USD_EUR) : base(Value)
        {
            this.USD_RUB = USD_RUB;
            this.USD_EUR = USD_EUR;
        }

        public static explicit operator CurrencyEUR(CurrencyUSD x)
        {
            double y = x.Value * x.USD_EUR;
            return new CurrencyEUR(y);
        }

        public static explicit operator CurrencyRUB(CurrencyUSD x)
        {
            double y = x.Value * x.USD_RUB;
            return new CurrencyRUB(y);
        }

        //public static implicit operator Curren(CurrencyUSD x)
        //{
        //    double y = x.Value * x.USD_RUB;
        //    return new CurrencyRUB(y);
        //}




    }

    public class CurrencyEUR : Currency
    {
        private double EUR_RUB { get; set; }
        private double EUR_USD { get; set; }
        public CurrencyEUR(double value) : base(value) { }
        public CurrencyEUR(int Value, double EUR_RUB, double EUR_USD) : base(Value)
        {
            this.EUR_USD = EUR_USD;
            this.EUR_RUB = EUR_RUB;
        }

        public static explicit operator CurrencyUSD(CurrencyEUR x)
        {
            double y = x.Value / x.EUR_USD;
            return new CurrencyUSD(y);
        }

        public static explicit operator CurrencyRUB(CurrencyEUR x)
        {
            double y = x.Value * x.EUR_RUB;
            return new CurrencyRUB(y);
        }
    }
    public class CurrencyRUB : Currency
    {
        private double RUB_EUR { get; set; }
        private double RUB_USD { get; set; }
        public CurrencyRUB(double value) : base(value) { }
        public CurrencyRUB(int Value, double RUB_USD, double RUB_EUR) : base(Value)
        {
            this.RUB_USD = RUB_USD;
            this.RUB_EUR = RUB_EUR;
        }

        public static explicit operator CurrencyUSD(CurrencyRUB x)
        {
            double y = x.Value / x.RUB_USD;
            return new CurrencyUSD(y);
        }

        public static explicit operator CurrencyEUR(CurrencyRUB x)
        {
            double y = x.Value / x.RUB_EUR;
            return new CurrencyEUR(y);
        }
    }




}