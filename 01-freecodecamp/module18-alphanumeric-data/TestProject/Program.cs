using System;

namespace AlphaData
{
    class Program
    {
        static void Main()
        {
            string first = "Hello";
            string second = "World";
            Console.WriteLine("{0} {1}!", first, second);
            Console.WriteLine("{0} {0} {0}", first, second);
            Console.WriteLine($"{first}, {second}");

            decimal price = 123.45m;
            int discount = 50;
            Console.WriteLine($"Price: {price:C}(You save {discount:C})");

            decimal meserment = 123456.78912m;
            Console.WriteLine($"Meserment: {meserment:N}");
            Console.WriteLine($"Meserment: {meserment:N4}");

            decimal tax = .3456m;
            Console.WriteLine($"Price: {tax:P2}");

            decimal price1 = 56.67m;
            decimal discountPrice = 34.56m;
            string yourDiscount = String.Format("You saved {0:C2} of the regular {1:C2} price. ", (price1 - discountPrice), price1);
            Console.WriteLine(yourDiscount);

            int invoiceNumber = 1201;
            decimal productShares = 25.4568m;
            decimal subtotal = 2750.00m;
            decimal taxPercentage = .15825m;
            decimal total = 3185.19m;

            Console.WriteLine($"Invoice Number: {invoiceNumber}");
            Console.WriteLine($"   Shares {productShares:N3} product");
            Console.WriteLine($"      Total: {subtotal:C}");
            Console.WriteLine($"         Tax: {taxPercentage:P2}");
            Console.WriteLine($"      Total biled: {total:C}");

            string input = "Pad this";
            Console.WriteLine(input.PadLeft(12));
            Console.WriteLine(input.PadRight(5));
            Console.WriteLine(input.PadLeft(12, '-'));
            Console.WriteLine(input.PadRight(12, '-'));

            string payment = "796C";
            string payName = "Ms Gekler";
            string pay = "5000";
            var formatedLine = payment.PadRight(6);
            formatedLine += payName.PadRight(24);
            formatedLine += pay.PadLeft(10);
            Console.WriteLine("1234567890123456789012345678901234567890");
            Console.WriteLine(formatedLine);

            Console.WriteLine("");

            //Exersize
            string customerName = "Ms. Barros";

            string currentProduct = "Magic Yield";
            int currentShares = 2975000;
            decimal currentReturn = 0.1275m;
            decimal currentProfit = 55000000.0m;

            string newProduct = "Glorious Future";
            decimal newReturn = 0.13125m;
            decimal newProfit = 63000000.0m;

            Console.WriteLine($"Dear {customerName},");
            Console.WriteLine("As a customer of our {0} offering we are exited to tell you about new product!", currentProduct);
            Console.WriteLine("\nCurrently, you own {0:N2} shares of return at {1:P2}.", currentShares, currentReturn);
            Console.WriteLine("\nOur new product, {0} offers of return at {1:P2}. Given your current volume, your potential profit would be {2:C}.", newProduct, newReturn, newProfit);

            Console.WriteLine("\nHere's a quick comparison:\n");

            string comparisonMessage = "";

            comparisonMessage = currentProduct.PadRight(20);
            comparisonMessage += String.Format("{0:P}", currentReturn).PadRight(10);
            comparisonMessage += String.Format("{0:C}", currentProfit).PadRight(20);

            comparisonMessage += "\n";
            comparisonMessage += newProduct.PadRight(20);
            comparisonMessage += String.Format("{0:P}", newReturn).PadRight(10);
            comparisonMessage += String.Format("{0:C}", newProfit).PadRight(20);

            Console.WriteLine(comparisonMessage);
        }
    }
}