using System;

namespace Strings
{
    class Program
    {
        static void Main()
        {
            string message = "What is the value <span>between the tags</span>?";

            const string openSpan = "<span>";
            const string closeSpan = "</span>";

            int openingPosition = message.IndexOf(openSpan);
            int closingPosition = message.IndexOf(closeSpan);

            openingPosition += openSpan.Length;
            int length = closingPosition - openingPosition;
            Console.WriteLine(message.Substring(openingPosition, length));

            Console.WriteLine("");

            string word = "(Hello)";
            int pos = word.LastIndexOf("l");
            Console.WriteLine(pos);

            string message1 = "Hello, world!";
            char[] charsToFind = { 'a', 'e', 'i' };

            int index = message.IndexOfAny(charsToFind);

            Console.WriteLine($"Found '{message1[index]}' in '{message1}' at index: {index}.");

            string data = "12345668878989797";
            string upData = data.Remove(5, 5);
            Console.WriteLine(upData);

            string mess = "12121212121212";
            string newMess = mess.Replace("1", "2");
            Console.WriteLine(newMess);

            Console.WriteLine("");

            //Exersize
            const string input = "<div><h2>Widgets &trade;</h2><span>5000</span></div>";

            string quantity = "";
            string output = "";

            const string firstWord = "<span>";
            const string secondWord = "</span>";

            int startFirst = input.IndexOf(firstWord) + firstWord.Length;
            int endFirst = input.IndexOf(secondWord);

            int final = endFirst - startFirst;

            quantity = input.Substring(startFirst, final);


            string startWord = "<div>";
            string endWord = "</div>";

            int firstIndex = input.IndexOf(startWord);
            
            output = input.Remove(firstIndex, startWord.Length);
            int secondIndex = output.IndexOf(endWord);
            output = output.Remove(secondIndex, endWord.Length);

            string firstRep = "trade";
            string secondRep = "reg";

            output = output.Replace(firstRep, secondRep);

            Console.WriteLine(quantity);
            Console.WriteLine(output);
        }
    }
}