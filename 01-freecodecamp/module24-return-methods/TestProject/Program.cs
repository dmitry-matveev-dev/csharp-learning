double total = 0;
double minimumSpend = 30.00;

double[] items = { 15.97, 3.50, 12.25, 22.99, 10.98 };
double[] discounts = { 0.30, 0.00, 0.10, 0.20, 0.50 };

for (int i = 0; i < items.Length; i++)
{
    total += GetDiscountPrice(i);
}
if (TotalMeetsMinimum())
{
    total -= 5.00;
}

Console.WriteLine($"Total: ${FormatDecimal(total)}");

double GetDiscountPrice(int itemIndex)
{
    double result = items[itemIndex] * (1 - discounts[itemIndex]);
    return result;
}
bool TotalMeetsMinimum()
{
    return total >= minimumSpend;
}
string FormatDecimal(double input)
{
    return input.ToString().Substring(0, 5);
}

Console.WriteLine();

double usd = 23.78;
double vnd = UsdToVnd(usd);

Console.WriteLine($"USD: {usd} to VND: {vnd}");
Console.WriteLine($"Vnd: {vnd} to Usd: {VndToUsd(vnd)}");
double UsdToVnd(double usd)
{
    int rate = 23500;
    return (int)(usd * rate);
}
double VndToUsd(double vnd)
{
    double rate = 23500;
    return vnd / rate;
}

Console.WriteLine();

string input = "hello0 my name is lerka";
Console.WriteLine(input);
Console.WriteLine(ReverseSentence(input));
string ReverseWord(string word)
{
    string result = "";
    for (int i = word.Length - 1; i >= 0; i--)
    {
        result += word[i];
    }
    return result;
}
string ReverseSentence(string input)
{
    string result = "";
    string[] words = input.Split(' ');
    foreach (string word in words)
    {
        result += ReverseWord(word) + " ";
    }
    return result.Trim();
}

Console.WriteLine();

string[] words = { "racecar", "talented", "deified", "tent", "tenet" };

Console.WriteLine("Is it a palindrome?");
foreach (string word in words)
{
    Console.WriteLine($"{word}: {IsPalindrome(word)}");
}

bool IsPalindrome(string word)
{
    int start = 0;
    int end = word.Length - 1;

    while (start < end)
    {
        if (word[start] != word[end])
        {
            return false;
        }
        start++;
        end--;
    }

    return true;
}

Console.WriteLine();

int target = 30;
int[] coins = new int[] { 5, 5, 50, 25, 25, 10, 5 };
int[,] result = TwoCoins(coins, target);
if (result.Length == 0)
{
    Console.WriteLine("No sugggestion");
}
else
{
    Console.WriteLine($"Have need coins: ");
    for (int i = 0; i < result.GetLength(0); i++)
    {
        if (result[i, 0] == -1)
        {
            break;
        }
        else
        {
            Console.WriteLine($"{result[i, 0]}, {result[i, 1]}");
        }
    }
}

int[,] TwoCoins(int[] coins, int target)
{
    int[,] doubleCoins = { { -1, -1 }, { -1, -1 }, { -1, -1 }, { -1, -1 }, { -1, -1 } };
    int count = 0;

    for (int curr = 0; curr < coins.Length; curr++)
    {
        for (int next = curr + 1; next < coins.Length; next++)
        {
            if (coins[curr] + coins[next] == target)
            {
                doubleCoins[count, 0] = curr;
                doubleCoins[count, 1] = next;
                count++;
            }
            if (count == doubleCoins.GetLength(0))
            {
                return doubleCoins;
            }
        }
    }
    return (count == 0) ? new int[0, 0] : doubleCoins;
}

Console.WriteLine();

//Exersise
Random random = new Random();

Console.WriteLine("Would you like to play? (Y/N)");
string choose = Console.ReadLine();
if (ShouldPlay(choose))
{
    PlayGame();
}

bool ShouldPlay(string choose)
{
    if (choose.ToLower().Trim() == "y")
    {
        return true;
    }
    else
    {
        Console.WriteLine("GoodBye");
        return false;
    }
}

void PlayGame()
{
    var play = true;

    while (play)
    {
        Random rand = new Random();
        var target = rand.Next(1, 7);
        var roll = rand.Next(1, 7);

        Console.WriteLine($"Roll a number greater than {target} to win!");
        Console.WriteLine($"You rolled a {roll}");
        Console.WriteLine(WinOrLose(target, roll));
        Console.WriteLine("\nPlay again? (Y/N)");
        string choose = Console.ReadLine();

        play = ShouldPlay(choose);
    }
}

string WinOrLose(int target, int roll)
{
    if (roll > target)
    {
        return "You win!";
    }
    else
    {
        return "You lose!";
    }
}