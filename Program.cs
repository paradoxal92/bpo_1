using System;

namespace RationalFraction
{
    interface IOperations
    {
        Rational Add(Rational other);
        Rational Sub(Rational other);
        Rational Mul(Rational other);
        Rational Div(Rational other);
    }

    interface IComparisons
    {
        bool IsEqual(Rational other);
        bool IsGreater(Rational other);
        bool IsLess(Rational other);
    }

    abstract class Number
    {
        public abstract void Print();
    }

    class Rational : Number, IOperations, IComparisons
    {
        private int _a;
        private int _b;

        public int A
        {
            get { return _a; }
            set
            {
                _a = value;
                Sokr();
            }
        }

        public int B
        {
            get { return _b; }
            set
            {
                if (value == 0)
                    throw new ArgumentException("Знаменатель не может быть равен нулю.");
                _b = value;
                Sokr();
            }
        }

        public Rational(int a, int b)
        {
            if (b == 0)
                throw new ArgumentException("Знаменатель не может быть равен нулю.");
            _a = a;
            _b = b;
            Sokr();
        }

        public Rational()
        {
            _a = 0;
            _b = 1;
        }

        public Rational(Rational other)
        {
            _a = other._a;
            _b = other._b;
        }

        ~Rational()
        {
            Console.WriteLine("Вызван деструктор");
        }

        private int NOD(int x, int y)
        {
            x = Math.Abs(x);
            y = Math.Abs(y);
            while (x != 0 && y != 0)
            {
                if (x > y)
                    x = x % y;
                else
                    y = y % x;
            }
            return x + y;
        }

        private void Sokr()
        {
            if (_a == 0)
            {
                _b = 1;
                return;
            }

            // Исправление замечания 3: нормализация знака
            if (_b < 0)
            {
                _a = -_a;
                _b = -_b;
            }

            int nod = NOD(Math.Abs(_a), Math.Abs(_b));
            _a = _a / nod;
            _b = _b / nod;
        }

        public Rational Add(Rational other)
        {
            int result_a = _a * other._b + other._a * _b;
            int result_b = _b * other._b;
            return new Rational(result_a, result_b);
        }

        public Rational Sub(Rational other)
        {
            int result_a = _a * other._b - other._a * _b;
            int result_b = _b * other._b;
            return new Rational(result_a, result_b);
        }

        public Rational Mul(Rational other)
        {
            int result_a = _a * other._a;
            int result_b = _b * other._b;
            return new Rational(result_a, result_b);
        }

        public Rational Div(Rational other)
        {
            // Исправление замечания 2: проверка деления на ноль
            if (other._a == 0)
                throw new DivideByZeroException("Деление на ноль невозможно. Числитель делителя равен нулю.");

            int result_a = _a * other._b;
            int result_b = _b * other._a;
            return new Rational(result_a, result_b);
        }

        public bool IsEqual(Rational other)
        {
            return (_a == other._a && _b == other._b);
        }

        public bool IsGreater(Rational other)
        {
            return (_a * other._b > other._a * _b);
        }

        public bool IsLess(Rational other)
        {
            return (_a * other._b < other._a * _b);
        }

        public static Rational operator +(Rational a, Rational b)
        {
            return a.Add(b);
        }

        public static Rational operator -(Rational a, Rational b)
        {
            return a.Sub(b);
        }

        public static Rational operator *(Rational a, Rational b)
        {
            return a.Mul(b);
        }

        public static Rational operator /(Rational a, Rational b)
        {
            return a.Div(b);
        }

        public static bool operator ==(Rational a, Rational b)
        {
            if (ReferenceEquals(a, null) && ReferenceEquals(b, null))
                return true;
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
                return false;
            return a.IsEqual(b);
        }

        public static bool operator !=(Rational a, Rational b)
        {
            return !(a == b);
        }

        public static bool operator >(Rational a, Rational b)
        {
            return a.IsGreater(b);
        }

        public static bool operator <(Rational a, Rational b)
        {
            return a.IsLess(b);
        }

        public static bool operator >=(Rational a, Rational b)
        {
            return !(a < b);
        }

        public static bool operator <=(Rational a, Rational b)
        {
            return !(a > b);
        }

        public override bool Equals(object obj)
        {
            if (obj is Rational other)
                return this == other;
            return false;
        }

        public override int GetHashCode()
        {
            return _a.GetHashCode() ^ _b.GetHashCode();
        }

        public override void Print()
        {
            if (_b == 1)
                Console.Write(_a);
            else
                Console.Write(_a + "/" + _b);
        }

        public string GetStr()
        {
            if (_b == 1)
                return _a.ToString();
            else
                return _a + "/" + _b;
        }
    }

    class Program
    {
        static int ReadInt(string message)
        {
            int number;
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out number))
                    return number;
                else
                    Console.WriteLine("Ошибка! Введите целое число.");
            }
        }

        static Rational InputFraction(string name)
        {
            Console.WriteLine("Ввод дроби " + name + ":");

            int num = ReadInt("Введите числитель: ");

            // Исправление замечания 1: проверка знаменателя на ноль
            int den;
            while (true)
            {
                den = ReadInt("Введите знаменатель: ");
                if (den != 0)
                    break;
                Console.WriteLine("Ошибка! Знаменатель не может быть равен нулю. Повторите ввод.");
            }

            return new Rational(num, den);
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=== Программа для работы с рациональными дробями ===\n");

            Rational drob1 = InputFraction("1");
            Rational drob2 = InputFraction("2");

            Rational result = new Rational(0, 1);

            bool running = true;
            while (running)
            {
                Console.Clear();

                Console.WriteLine("=== Программа для работы с рациональными дробями ===");
                Console.WriteLine("\nТекущие дроби:");
                Console.Write("Дробь 1: ");
                drob1.Print();
                Console.Write("\nДробь 2: ");
                drob2.Print();
                Console.Write("\nРезультат последней операции: ");
                result.Print();

                Console.WriteLine("\n\n=== МЕНЮ ===");
                Console.WriteLine("1. Сложение (+)");
                Console.WriteLine("2. Вычитание (-)");
                Console.WriteLine("3. Умножение (*)");
                Console.WriteLine("4. Деление (/)");
                Console.WriteLine("5. Сравнение (==, >, <)");
                Console.WriteLine("6. Ввести новые дроби");
                Console.WriteLine("0. Выход");
                Console.Write("\nВыберите действие: ");

                string choice = Console.ReadLine();

                Console.Clear();

                switch (choice)
                {
                    case "1":
                        result = drob1 + drob2;
                        Console.WriteLine("=== Сложение ===");
                        Console.Write(drob1.GetStr() + " + " + drob2.GetStr() + " = ");
                        result.Print();
                        Console.WriteLine("\n\nНажмите любую клавишу для возврата в меню...");
                        Console.ReadKey();
                        break;

                    case "2":
                        result = drob1 - drob2;
                        Console.WriteLine("=== Вычитание ===");
                        Console.Write(drob1.GetStr() + " - " + drob2.GetStr() + " = ");
                        result.Print();
                        Console.WriteLine("\n\nНажмите любую клавишу для возврата в меню...");
                        Console.ReadKey();
                        break;

                    case "3":
                        result = drob1 * drob2;
                        Console.WriteLine("=== Умножение ===");
                        Console.Write(drob1.GetStr() + " * " + drob2.GetStr() + " = ");
                        result.Print();
                        Console.WriteLine("\n\nНажмите любую клавишу для возврата в меню...");
                        Console.ReadKey();
                        break;

                    case "4":
                        try
                        {
                            result = drob1 / drob2;
                            Console.WriteLine("=== Деление ===");
                            Console.Write(drob1.GetStr() + " / " + drob2.GetStr() + " = ");
                            result.Print();
                        }
                        catch (DivideByZeroException ex)
                        {
                            Console.WriteLine("=== Деление ===");
                            Console.WriteLine("Ошибка: " + ex.Message);
                        }
                        Console.WriteLine("\n\nНажмите любую клавишу для возврата в меню...");
                        Console.ReadKey();
                        break;

                    case "5":
                        Console.WriteLine("=== Сравнение дробей ===");

                        if (drob1 == drob2)
                            Console.WriteLine(drob1.GetStr() + " == " + drob2.GetStr());
                        else
                        {
                            Console.WriteLine(drob1.GetStr() + " != " + drob2.GetStr());
                            if (drob1 > drob2)
                                Console.WriteLine(drob1.GetStr() + " > " + drob2.GetStr());
                            else
                                Console.WriteLine(drob1.GetStr() + " < " + drob2.GetStr());
                        }
                        Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
                        Console.ReadKey();
                        break;

                    case "6":
                        Console.Clear();
                        drob1 = InputFraction("1");
                        drob2 = InputFraction("2");
                        result = new Rational(0, 1);
                        Console.WriteLine("\nДроби обновлены! Нажмите любую клавишу для возврата в меню...");
                        Console.ReadKey();
                        break;

                    case "0":
                        running = false;
                        Console.WriteLine("Программа завершена.");
                        break;

                    default:
                        Console.WriteLine("Неверный выбор! Нажмите любую клавишу для возврата в меню...");
                        Console.ReadKey();
                        break;
                }
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}