using System;
namespace Zlamanyuk_ISP_231_Lab1
{
    class Program
    {
        static void Main(string[] args)
        { //#1
            string game = "Sims 4";
            int number = 2;
            double pi = 3.14;
            char s = 'z';

            Console.WriteLine($"Любимая игра: {game}");
            Console.WriteLine($"Любимая цифра: {number}");
            Console.WriteLine($"Число пи: {pi}");
            Console.WriteLine($"Любимая буква: {s}");
            Console.WriteLine();
            //#2
            Console.WriteLine("I ");
            Console.WriteLine("need ");
            Console.WriteLine("more ");
            Console.WriteLine("power");
            Console.WriteLine();
            //#3
            string a1 = "Hello There";
            char b2 = '"';
            Console.WriteLine(b2 + a1 + b2);
            Console.WriteLine();
            //#4
            Console.WriteLine("Введите стоимость монитора: ");
            int mon = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите стоимость системного блока: ");
            int sys = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите стоимость клавиатуры: ");
            int key = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите стоимость мыши: ");
            int mou = int.Parse(Console.ReadLine());
            int cena = (mon + sys + key + mou) * 3;
            Console.WriteLine($"Стоимость 3-х компьютеров: {cena}");
            Console.WriteLine();
            //#5
            Console.WriteLine("Введите значение a: ");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите значение b: ");
            int b = int.Parse(Console.ReadLine());
            double f = 3 * Math.Pow((a + b), 3) + 275 * Math.Pow(b, 2) - 127 * a - 41;
            Console.WriteLine($"Значение функции: {f}");
            Console.WriteLine();
            //#6
            Console.WriteLine("Введите ваше имя: ");
            string name = Console.ReadLine();
            Console.WriteLine("Введите ваш возраст: ");
            int age = int.Parse(Console.ReadLine());
            Console.WriteLine($"Привет, {name}!");
            Console.WriteLine($"Сейчас тебе {age} лет.");
            Console.WriteLine($"В следующем году тебе будет {age + 1}.");
            Console.WriteLine();
            //#7
            Console.WriteLine("Введите ваше имя: ");
            string name1 = Console.ReadLine();
            Console.WriteLine("Введите ваш возраст: ");
            int age1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите ваш город: ");
            string city = Console.ReadLine();
            Console.WriteLine($"Привет, {name1}! Тебе {age1} лет и ты живёшь в городе {city}.");
            Console.WriteLine();
            //#8
            Console.WriteLine("Введите температуру в градусах Цельсия: ");
            int cel = int.Parse(Console.ReadLine());
            double fah = (cel * 1.8) + 32;
            Console.WriteLine($"Температура в градусах Фаренгейта: {fah}°F");
        }
    }
}