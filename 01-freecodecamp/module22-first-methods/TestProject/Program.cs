////using System;

////namespace firstMetod
////{
////    class Program
////    {
////        static void Main()
////        {
////            void DisplayRandomNumbers()
////            {
////                Random random = new Random();

////                for (int i = 0; i < 5; i++)
////                {
////                    Console.Write($"{random.Next(1, 100)} ");
////                }

////                Console.WriteLine();
////            }

////            Console.WriteLine("Generating new numbers:");
////            DisplayRandomNumbers();
////        }
////    }
////}
//using System;

//int[] times = { 800, 1200, 1600, 2000 };
//int diff = 0;

//Console.WriteLine("Enter current GMT");
//int currentGMT = Convert.ToInt32(Console.ReadLine());

//Console.WriteLine("Current Medicine Schedule:");

//void DisplayTimes()
//{
//    foreach (int val in times)
//    {
//        string time = val.ToString();
//        int len = time.Length;

//        if (len >= 3)
//        {
//            time = time.Insert(len - 2, ":");
//        }
//        else if (len == 2)
//        {
//            time = time.Insert(0, "0:");
//        }
//        else
//        {
//            time = time.Insert(0, "0:0");
//        }

//        Console.Write($"{time} ");
//    }
//}

//void AjastTime()
//{
//    for (int i = 0; i < times.Length; i++)
//    {
//        times[i] = ((times[i] + diff)) % 2400;
//    }
//}

///* Format and display medicine times */
//DisplayTimes();

//Console.WriteLine();

//Console.WriteLine("Enter new GMT");
//int newGMT = Convert.ToInt32(Console.ReadLine());

//if (Math.Abs(newGMT) > 12 || Math.Abs(currentGMT) > 12)
//{
//    Console.WriteLine("Invalid GMT");
//}
//else if (newGMT <= 0 && currentGMT <= 0 || newGMT >= 0 && currentGMT >= 0)
//{
//    diff = 100 * (Math.Abs(newGMT) - Math.Abs(currentGMT));

//    /* Adjust the times by adding the difference, keeping the value within 24 hours */
//    AjastTime();
//}
//else
//{
//    diff = 100 * (Math.Abs(newGMT) + Math.Abs(currentGMT));

//    /* Adjust the times by adding the difference, keeping the value within 24 hours */
//    AjastTime();
//}

//Console.WriteLine("New Medicine Schedule:");

///* Format and display medicine times */
//DisplayTimes();
//Console.WriteLine();


//string[] inputs = { "107.31.1.5", "01.56.56.5", "356.5.5.5"};

//foreach (string input in inputs)
//{
//    if (ValidLength(input) && ValidZero(input) && ValidRange(input))
//    {
//        Console.WriteLine("ip is valid");
//    }
//    else
//    {
//        Console.WriteLine("ip isnt valid");
//    }
//}


//bool ValidLength(string input)
//{
//    string[] lenIp = input.Split('.');
//    if (lenIp.Length == 4)
//    {
//        return true;
//    }
//    else
//    {
//        return false;
//    }
//}

//bool ValidZero(string input)
//{
//    string[] lenIp = input.Split('.');

//    foreach (string number in lenIp)
//    {
//        if (number.Length > 1 && number.StartsWith("0"))
//        {
//            return false;
//        }
//    }

//    return true;
//}

//bool ValidRange(string input)
//{
//    string[] lenIp = input.Split('.');

//    foreach (string number in lenIp)
//    {
//        int value = int.Parse(number);
//        if (value < 0 || value > 255)
//        {
//            return false;
//        }
//    }

//    return true;
//}
void playerLuck()
{
    Random random = new Random();
    int luck = random.Next(100);

    string[] text = { "You have much to", "Today is a day to", "Whatever work you do", "This is an ideal time to" };
    string[] good = { "look forward to.", "try new things!", "is likely to succeed.", "accomplish your dreams!" };
    string[] bad = { "fear.", "avoid major decisions.", "may have unexpected outcomes.", "re-evaluate your life." };
    string[] neutral = { "appreciate.", "enjoy time with friends.", "should align with your values.", "get in tune with nature." };

    Console.WriteLine("A fortune teller whispers the following words:");
    string[] fortune = (luck > 75 ? good : (luck < 25 ? bad : neutral));
    for (int i = 0; i < 4; i++)
    {
        Console.Write($"{text[i]} {fortune[i]} ");
    }
}

for (int i = 0; i < 5; i++)
{
    playerLuck();
}
