namespace tumakov11.Attribute
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = true)]
    public class DeveloperInfoAttribute : System.Attribute
    {
        public string DeveloperName { get; }
        public DateTime DevelopmentDate { get; }

        public DeveloperInfoAttribute(string developerName, string developmentDate)
        {
            DeveloperName = developerName;
            DevelopmentDate = DateTime.Parse(developmentDate);
        }
    }
    [DeveloperInfo("Иван Иванов", "2023-10-01")]
    [DeveloperInfo("Алексей Смирнов", "2023-10-15")]
    public class Rational
    {
        private int numerator;       // Числитель
        private int denominator;     // Знаменатель

        // Свойства для доступа к полю
        public int Numerator
        {
            get => numerator;
            set => numerator = value;
        }

        public int Denominator
        {
            get => denominator;
            set
            {
                if (value == 0)
                {
                    throw new ArgumentException("Знаменатель не может быть нулевым.");
                }
                denominator = value;
            }
        }

        // Конструктор
        public Rational(int num, int den)
        {
            if (den == 0)
            {
                throw new ArgumentException("Знаменатель не может быть нулевым.");
            }
            Numerator = num;
            Denominator = den;
        }

        // Преобразование строки в объект Rational
        public static implicit operator Rational(string str)
        {
            try
            {
                string[] parts = str.Split('/');
                return new Rational(Convert.ToInt32(parts[0]), Convert.ToInt32(parts[1]));
            }
            catch
            {
                throw new FormatException("Ошибка формата дроби.");
            }
        }

        // Преобразование в строку
        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }

        // Преобразование в целое число
        public static explicit operator int(Rational r)
        {
            return r.Numerator / r.Denominator;
        }

        // Преобразование в вещественное число
        public static explicit operator double(Rational r)
        {
            return (double)r.Numerator / r.Denominator;
        }

        // Арифметические операторы
        public static Rational operator +(Rational left, Rational right)
        {
            int newNumerator = left.Numerator * right.Denominator + right.Numerator * left.Denominator;
            int newDenominator = left.Denominator * right.Denominator;
            return Reduce(new Rational(newNumerator, newDenominator));
        }

        public static Rational operator -(Rational left, Rational right)
        {
            int newNumerator = left.Numerator * right.Denominator - right.Numerator * left.Denominator;
            int newDenominator = left.Denominator * right.Denominator;
            return Reduce(new Rational(newNumerator, newDenominator));
        }

        public static Rational operator *(Rational left, Rational right)
        {
            return Reduce(new Rational(left.Numerator * right.Numerator, left.Denominator * right.Denominator));
        }

        public static Rational operator /(Rational left, Rational right)
        {
            if (right.Numerator == 0)
                throw new DivideByZeroException("Деление на ноль невозможно.");
            return Reduce(new Rational(left.Numerator * right.Denominator, left.Denominator * right.Numerator));
        }

        // Инкремент и декремент
        public static Rational operator ++(Rational rational)
        {
            return rational + new Rational(1, 1);
        }

        public static Rational operator --(Rational rational)
        {
            return rational - new Rational(1, 1);
        }

        // Сравнения
        public static bool operator ==(Rational left, Rational right)
        {
            return Equals(left, right);
        }

        public static bool operator !=(Rational left, Rational right)
        {
            return !Equals(left, right);
        }

        public static bool operator >(Rational left, Rational right)
        {
            return left.CompareTo(right) > 0;
        }

        public static bool operator <(Rational left, Rational right)
        {
            return left.CompareTo(right) < 0;
        }

        public static bool operator >=(Rational left, Rational right)
        {
            return left.CompareTo(right) >= 0;
        }

        public static bool operator <=(Rational left, Rational right)
        {
            return left.CompareTo(right) <= 0;
        }

        // Сравнение объектов
        public int CompareTo(Rational other)
        {
            return (this.Numerator * other.Denominator).CompareTo(this.Denominator * other.Numerator);
        }

        // Переопределение метода Equals
        public override bool Equals(object obj)
        {
            if (!(obj is Rational))
            {
                return false;
            }
            Rational r = (Rational)obj;
            return this.Numerator * r.Denominator == this.Denominator * r.Numerator;
        }

        // Переопределение метода GetHashCode
        public override int GetHashCode()
        {
            return Numerator.GetHashCode() ^ Denominator.GetHashCode();
        }

        // Сокращение дроби
        private static Rational Reduce(Rational rat)
        {
            int gcd = GreatestCommonDivisor(rat.Numerator, rat.Denominator);
            return new Rational(rat.Numerator / gcd, rat.Denominator / gcd);
        }

        // Нахождение наибольшего общего делителя
        private static int GreatestCommonDivisor(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return Math.Abs(a);
        }
    }
}

