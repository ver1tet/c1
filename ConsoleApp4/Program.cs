using System;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1


            //Console.WriteLine("Завдання 1: Переведення температури");
            //Console.Write("Введіть температуру: ");
            //double temperature = Convert.ToDouble(Console.ReadLine());

            //Console.WriteLine("Оберіть напрям переведення:");
            //Console.WriteLine("1 - з Фаренгейта в Цельсій");
            //Console.WriteLine("2 - з Цельсія в Фаренгейт");
            //int choice = Convert.ToInt32(Console.ReadLine());

            //if (choice == 1)
            //{
            //    double celsius = (temperature - 32) * 5 / 9;
            //    Console.WriteLine("Температура в Цельсіях: " + celsius);
            //}
            //else if (choice == 2)
            //{
            //    double fahrenheit = temperature * 9 / 5 + 32;
            //    Console.WriteLine("Температура в Фаренгейтах: " + fahrenheit);
            //}
            //else
            //{
            //    Console.WriteLine("Невірний вибір");
            //}

            //Console.WriteLine("\nНатисніть Enter для переходу до наступного завдання...");
            //Console.ReadLine();


            //2
            //Console.WriteLine("Завдання 2: Парні числа в діапазоні");
            //Console.Write("Введіть перше число: ");
            //int a = Convert.ToInt32(Console.ReadLine());

            //Console.Write("Введіть друге число: ");
            //int b = Convert.ToInt32(Console.ReadLine());

            //// Нормалізація меж діапазону
            //if (a > b)
            //{
            //    int temp = a;
            //    a = b;
            //    b = temp;
            //}

            //Console.WriteLine("Парні числа в діапазоні:");

            //for (int i = a; i <= b; i++)
            //{
            //    if (i % 2 == 0)
            //    {
            //        Console.Write(i + " ");
            //    }
            //}

            //Console.WriteLine("\n\nНатисніть Enter для переходу до наступного завдання...");
            //Console.ReadLine();


            //3

            Console.WriteLine("Завдання 3: Перевірка числа Армстронга");
            Console.Write("Введіть число: ");
            int number = Convert.ToInt32(Console.ReadLine());

            int originalNumber = number;
            int digitsCount = number.ToString().Length;
            int sum = 0;

            while (number > 0)
            {
                int digit = number % 10;
                sum += (int)Math.Pow(digit, digitsCount);
                number /= 10;
            }

            if (sum == originalNumber)
            {
                Console.WriteLine("Це число Армстронга");
            }
            else
            {
                Console.WriteLine("Це НЕ число Армстронга");
            }

            Console.ReadLine();
        }
    }
}

