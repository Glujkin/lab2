using System;

namespace lab2_isp231
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            double a = 10;
            double b = 3;
            double c = a / b;
            Console.WriteLine($"Переменная c = {c}");

            double x_double = 10 / 3;
            Console.WriteLine($"Переменная x = {x_double}");

            int x1 = 4;
            int y1 = ++x1;
            Console.WriteLine($"x1 = {x1}, y1 = {y1}");

            int x2 = 4;
            int y2 = x2++;
            Console.WriteLine($"x2 = {x2}, y2 = {y2}");

            int result = 10 / 5 * 2;
            Console.WriteLine($"10 / 5 * 2 = {result}");

            decimal xd = 0.1m;
            decimal yd = 0.2m;
            decimal zd = xd + yd;
            decimal ed = 0.3m;
            Console.WriteLine($"0.1 + 0.2 = 0.3? {zd == ed}");

            int num1 = 25;
            int num2 = 17;
            Console.WriteLine($"{num1} == {num2}? {num1 == num2}");
            Console.WriteLine($"{num1} != {num2}? {num1 != num2}");
            Console.WriteLine($"{num1} < {num2}? {num1 < num2}");
            Console.WriteLine($"{num1} > {num2}? {num1 > num2}");
            Console.WriteLine($"{num1} <= {num2}? {num1 <= num2}");
            Console.WriteLine($"{num1} >= {num2}? {num1 >= num2}");

            bool bool1 = (5 > 6) | (4 < 6);
            bool bool2 = (5 > 6) | (4 > 6);
            Console.WriteLine($"(5 > 6) | (4 < 6) = {bool1}");
            Console.WriteLine($"(5 > 6) | (4 > 6) = {bool2}");

            bool1 = (5 > 6) & (4 < 6);
            bool2 = (5 < 6) & (4 < 6);
            Console.WriteLine($"(5 > 6) & (4 < 6) = {bool1}");
            Console.WriteLine($"(5 < 6) & (4 < 6) = {bool2}");

            bool1 = (5 > 6) || (4 < 6);
            bool2 = (5 > 6) || (4 > 6);
            Console.WriteLine($"(5 > 6) || (4 < 6) = {bool1}");
            Console.WriteLine($"(5 > 6) || (4 > 6) = {bool2}");

            bool1 = (5 > 6) && (4 < 6);
            bool2 = (5 < 6) && (4 < 6);
            Console.WriteLine($"(5 > 6) && (4 < 6) = {bool1}");
            Console.WriteLine($"(5 < 6) && (4 < 6) = {bool2}");

            bool aBool = true;
            bool bBool = !aBool;
            Console.WriteLine($"!{aBool} = {bBool}");

            bool1 = (5 > 6) ^ (4 < 6);
            bool2 = (50 > 6) ^ (4 / 2 < 3);
            Console.WriteLine($"(5 > 6) ^ (4 < 6) = {bool1}");
            Console.WriteLine($"(50 > 6) ^ (4 / 2 < 3) = {bool2}");

            int intA = 10;
            byte byteB = (byte)(intA + 30);
            Console.WriteLine($"byte b = {byteB}");

            byte byteVal = 4;
            ushort ushortVal = byteVal;
            Console.WriteLine($"byte {byteVal} -> ushort {ushortVal}");

            ushort aUShort = 4;
            byte bByte = (byte)aUShort;
            Console.WriteLine($"ushort {aUShort} -> byte {bByte}");

            int bigA = 250;
            int bigB = 10;
            byte smallC = (byte)(bigA + bigB);
            Console.WriteLine($"(250 + 10) как byte = {smallC}");

            double number = 1234.56789;
            Console.WriteLine("{0:F2}", number);
            Console.WriteLine("{0:C}", number);
            Console.WriteLine("{0:P}", 0.1234);

            Console.WriteLine("Введите целое число: ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int numberInput))
            {
                if (numberInput > 0)
                {
                    Console.WriteLine("Число положительное.");
                }
                else if (numberInput < 0)
                {
                    Console.WriteLine("Число отрицательное.");
                }
                else
                {
                    Console.WriteLine("Это ноль.");
                }
            }
            else
            {
                Console.WriteLine("Ошибка: введите целое число!");
            }

            int x_ternary = 3;
            int y_ternary = 2;
            int z_ternary = x_ternary < y_ternary ? (x_ternary + y_ternary) : (x_ternary - y_ternary);
            Console.WriteLine($"x = {x_ternary}, y = {y_ternary}");
            Console.WriteLine($"x < y ? (x + y) : (x - y) = {z_ternary}");

            Console.WriteLine("Введите название игры (Dota 2, CS, Minecraft): ");
            string? game = Console.ReadLine()?.ToLower();

            switch (game)
            {
                case "dota 2":
                    Console.WriteLine("Ваша игра - Dota 2");
                    break;
                case "cs":
                    Console.WriteLine("Ваша игра - Counter-Strike");
                    break;
                case "minecraft":
                    Console.WriteLine("Ваша игра - Minecraft");
                    goto case "dota 2";
                default:
                    Console.WriteLine("Игра не найдена");
                    break;
            }

            Console.WriteLine(game switch
            {
                "dota 2" => "Ваша игра – Dota 2",
                "cs" => "Ваша игра – Counter-Strike",
                "minecraft" => "Ваша игра – Minecraft",
                _ => "Игра не найдена"
            });
        }
    }
}