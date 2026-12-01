using System;

namespace data
{
    class Program
    {
        static void Main()
        {
            decimal my = 3.1456789898989m;
            Console.WriteLine(my);

            int myInt = (int)my;
            Console.WriteLine(myInt);

            float myFloat = (float)my;
            Console.WriteLine(myFloat);

            int a = 5;
            int b = 6;
            string mess = a.ToString() + b.ToString();
            Console.WriteLine(mess);

            string first = "7";
            string second = "8";
            int sum = int.Parse(first) + int.Parse(second);
            Console.WriteLine(sum);

            int result = Convert.ToInt32(first);
            Console.WriteLine(first);

            int result1 = 0;
            string num = "5";
            if (int.TryParse(num, out result1))
            {
                Console.WriteLine(result);
            }

            string[] values = {"12,3", "45", "ABC", "11", "DEF"};
            string answers = "";
            double answers1 = 0;
            foreach (string element in values)
            {
                double nums;
                if (double.TryParse(element, out nums))
                {
                    answers1 += nums;
                }
                else
                {
                    answers += element;
                }
            }
            Console.WriteLine($"{answers}\n{answers1}");

            int value1 = 11;
            decimal value2 = 6.2m;
            float value3 = 4.3f;

            int result5 = value1 / Convert.ToInt32(value2);
            Console.WriteLine($"Divide value1 by value2, display the result as an int: {result5}");

            decimal result6 = value2 / (decimal)value3;
            Console.WriteLine($"Divide value2 by value3, display the result as a decimal: {result6}");

            float result7 = value3 / value1;
            Console.WriteLine($"Divide value3 by value1, display the result as a float: {result7}");
        }
    }
}
