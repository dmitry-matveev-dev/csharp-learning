using System;

namespace Arrayses
{
    class Program
    {
        static void Main()
        {
            string[] pallets = [ "B14", "A11", "B12", "A13" ];

            Console.WriteLine("Sorted:");
            Array.Sort(pallets);
            foreach (var pallet in pallets)
            {
                Console.WriteLine($"pallet: {pallet}");
            }

            Console.WriteLine("");

            Console.WriteLine("Reverse:");
            Array.Reverse(pallets);
            foreach (var pallet in pallets)
            {
                Console.WriteLine($"pallet: {pallet}");
            }

            Console.WriteLine("");

            Console.WriteLine("Clear array:");
            Array.Clear(pallets, 0, 2);
            foreach (var pallet in pallets)
            {
                Console.WriteLine($"pallet: {pallet}");
            }

            Console.WriteLine("");

            Console.WriteLine("Resize array:");
            Array.Resize(ref pallets, 6);
            pallets[4] = "C1";
            pallets[5] = "C2";
            foreach (var pallet in pallets)
            {
                Console.WriteLine($"pallet: {pallet}");
            }

            Console.WriteLine("");
            Console.WriteLine("Resize for clear:");
            Array.Resize(ref pallets, 3);
            foreach (string pallet in pallets)
            {
                Console.WriteLine($"pallet: {pallet}");
            }

            Console.WriteLine("");
            Console.WriteLine("To array:");
            string value = "abc123";
            char[] valueArray = value.ToCharArray();
            Array.Reverse(valueArray);
            string result = new string(valueArray);
            Console.WriteLine(result);

            string result1 = String.Join(",", valueArray);
            Console.WriteLine(result1);

            string[] items = result1.Split(',');
            foreach (string item in items)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("");

            //Exersizes
            string pangram = "The quick brown fox jumps over the lazy dog";
            string[] words = pangram.Split(' ');
            for (int i = 0; i < words.Length; i++)
            {
                char[] wordArray = words[i].ToCharArray();
                Array.Reverse(wordArray);
                words[i] = new string(wordArray);
            }
            string resultPangram = String.Join(" ", words);
            Console.WriteLine(resultPangram);

            Console.WriteLine("");

            string orderStream = "B123,C234,A345,C15,B177,G3003,C235,B179";
            string[] orderArray = orderStream.Split(',');
            Array.Sort(orderArray);
            for (int i = 0; i < orderArray.Length; i++)
            {
                char[] wordOrderArray = orderArray[i].ToCharArray();
                if (wordOrderArray.Length != 4)
                {
                    Array.Resize(ref wordOrderArray, 15);
                    wordOrderArray[5] = ' ';
                    wordOrderArray[6] = ' ';
                    wordOrderArray[7] = ' ';
                    wordOrderArray[8] = '-';
                    wordOrderArray[9] = ' ';
                    wordOrderArray[10] = 'E';
                    wordOrderArray[11] = 'r';
                    wordOrderArray[12] = 'r';
                    wordOrderArray[13] = 'o';
                    wordOrderArray[14] = 'r';
                }
                string finalWord = new string(wordOrderArray);
                orderArray[i] = finalWord;
            }
            foreach (string word in orderArray)
            {
                Console.WriteLine(word);
            }
        }
    }
}