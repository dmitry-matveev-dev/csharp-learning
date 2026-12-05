public static class ReverseString
{
    public static string Reverse(string input)
    {
        char[] mass = input.ToCharArray();
        Array.Reverse(mass);
        string word = new string(mass);
        return word;
    }
}