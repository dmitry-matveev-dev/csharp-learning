////string[] students = new string[] { "Tanya", "Keny", "Vlad" };

////int lastStudent = students.Length;

////Console.WriteLine("Last student name is " + students[lastStudent - 1]);
//using System;

////string[] names = new string[] { "Sophia", "Andrew", "AllThings" };
////string textMessage = "";

////foreach (string name in names)
////{
////    if (name == "Sophia")
////    {
////        textMessage = TextSophia();
////    }
////    else if (name == "Andrew")
////    {
////        textMessage = TextAndrew();
////    }
////    else if (name == "AllThings") 
////    {
////        textMessage = TextSophia();
////        textMessage = textMessage + "\n\r" + TextAndrew();
////    }

////    Console.WriteLine(textMessage + "\n\r");
////}

////bool pauseCode = true;
////while (pauseCode) ;

////static string TextSophia()
////{
////    return "Hello Im Sophia!";
////}

////static string TextAndrew()
////{
////    return "Hi Im Andrew nice to meet you!";
////}

//int productCount = 2000;
//string[,] products = new string[productCount, 2];

//LoadProducts(products, productCount);

//for (int i = 0; i < productCount; i++)
//{
//    string result;
//    result = Process1(products, i);

//    if (result != "obsolete")
//    {
//        result = Process2(products, i);
//    }
//}

//bool pauseCode = true;
//while (pauseCode) ;

//static void LoadProducts(string[,] products, int productCount)
//{
//    Random rand = new Random();

//    for (int i = 0; i < productCount; i++)
//    {
//        int num1 = rand.Next(1, 10000) + 10000;
//        int num2 = rand.Next(1, 101);

//        string prodID = num1.ToString();

//        if (num2 < 91)
//        {
//            products[i, 1] = "exiting";
//        }
//        else if (num2 == 91)
//        {
//            products[i, 1] = "new";
//            prodID += "-n";
//        }
//        else
//        {
//            products[i, 1] = "obsolete";
//            prodID += "-0";
//        }

//        products[i, 0] = prodID;
//    }
//}

//static string Process1(string[,] products, int item)
//{
//    Console.WriteLine($"Process1 message working on {products[item, 1]} product");

//    return products[item, 1];
//}

//static string Process2(string[,] products, int item)
//{
//    Console.WriteLine($"Process2 message working on product ID {products[item, 0]}");
//    if (products[item, 1] == "new")
//    {
//        Process3(products, item);
//    }

//    return "continue";
//}

//static void Process3(string[,] products,  int item)
//{
//    Console.WriteLine("Process3 on working for information of 'new' project");
//}

/*  
This code instantiates a value and then calls the ChangeValue method
to update the value. The code then prints the updated value to the console.
*/

int x = 5;

x = ChangeValue(x);

Console.WriteLine(x);

int ChangeValue(int value)
{
    value = 10;
    return value;
}