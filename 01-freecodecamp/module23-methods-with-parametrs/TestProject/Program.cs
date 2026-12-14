using System;
using System.Numerics;

namespace parametrs
{
    class Program
    {
        static void Main()
        {
            CountTo(5);

            void CountTo(int max)
            {
                for (int i = 0; i < 5; i++)
                {
                    Console.Write($"{i}, ");
                }
            }

            Console.WriteLine("");

            int[] scedule = { 800, 1200, 1600, 2000 };

            void DisplayTime(int[] times, int gmt, int newGMT)
            {
                int diff = 0;
                if (Math.Abs(newGMT) > 12 || Math.Abs(gmt) > 12)
                {
                    Console.WriteLine("Invalid GMT");
                }
                else if ((newGMT <= 0 && gmt <= 0) || (newGMT >= 0 && gmt >= 0))
                {
                    diff = 100 * (Math.Abs(newGMT) - Math.Abs(gmt));
                }
                else
                {
                    diff = 100 * (Math.Abs(newGMT) + Math.Abs(gmt));
                }

                for (int i = 0; i < times.Length; i++)
                {
                    int newTime = (times[i] + diff) % 2400;
                    Console.WriteLine($"{times[i]} -> {newTime}");
                }
            }
            DisplayTime(scedule, 6, -6);

            Console.WriteLine("");

            string[] students = { "Jenna", "Kitty", "Bob", "Jame" };

            DisplayStudents(students);
            DisplayStudents(new string[] { "Roberrt", "Vanya" });
            void DisplayStudents(string[] students)
            {
                foreach (string student in students)
                {
                    Console.Write($"{student}, ");
                }
                Console.WriteLine();
            }

            Console.WriteLine("");

            CircleArea(12);

            void CircleArea(int radius)
            {
                double area = Math.PI * (radius * radius);
                Console.WriteLine($"Area = {area}");
            }

            Console.WriteLine("");

            int a = 4;
            int b = 3;
            int c = 0;

            Multiply(a, b, c);
            Console.WriteLine($"primer plobal {a} x {b} = {c}");

            void Multiply(int a, int b, int c)
            {
                c = a * b;
                Console.WriteLine($"primer inside {a} x {b} = {c}");
            }

            Console.WriteLine();

            int[] array = {1, 2, 3, 4, 5};

            PrintArray(array);
            Clear(array);
            PrintArray(array);

            void PrintArray(int[] array)
            {
                foreach (int num in array)
                {
                    Console.Write($"{num} ");
                }
                Console.WriteLine();
            }

            void Clear(int[] array)
            {
                for (int i = 0; i < array.Length; i++)
                {
                    array[i] = 0;
                }
            }

            Console.WriteLine();

            string status = "Healthy";

            Console.WriteLine($"Start: {status}");
            SeaHealth(status, false);
            Console.WriteLine($"End: {status}");

            void SeaHealth(string status, bool health)
            {
                status = health ? "Healthy" : "UnHealthy";
                Console.WriteLine($"Middle: {status}");
            }

            Console.WriteLine();

            string status1 = "Healthy";

            Console.WriteLine($"Start: {status1}");
            SeaHealth1(false);
            Console.WriteLine($"End: {status1}");

            void SeaHealth1(bool health1)
            {
                status1 = health1 ? "Healthy" : "UnHealthy";
                Console.WriteLine($"Middle: {status1}");
            }

            Console.WriteLine();

            //Exercize
            string[,] corporate =
{
    {"Robert", "Bavin"}, {"Simon", "Bright"},
    {"Kim", "Sinclair"}, {"Aashrita", "Kamath"},
    {"Sarah", "Delucchi"}, {"Sinan", "Ali"}
};

            string[,] external =
            {
    {"Vinnie", "Ashton"}, {"Cody", "Dysart"},
    {"Shay", "Lawrence"}, {"Daren", "Valdes"}
};

            string externalDomain = "hayworth.com";

            for (int i = 0; i < corporate.GetLength(0); i++)
            {
                Console.WriteLine(NickName(corporate[i, 0], corporate[i, 1]));
            }

            for (int i = 0; i < external.GetLength(0); i++)
            {
                Console.WriteLine(NickName(external[i, 0], external[i, 1], externalDomain));
            }

            string NickName(string corpWork1, string corpWork2,  string prefix = "contoso.com")
            {
                return corpWork1.Trim().ToLower().Substring(0, 2) + corpWork2.Trim().ToLower() + "@" + prefix; ;
            }
        }
    }
}