class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Input string:");
        string? userInput = Console.ReadLine();
        if (userInput != null && Palindrome.IsPalindrome(userInput))
        {
            Console.WriteLine("The input is a palindrome.");
        }
        else
        {
            Console.WriteLine("The input is not a palindrome.");
        }
    }
}

public class Palindrome
{
    public static bool IsPalindrome(string palindrome)
    {
        string lowerPalindrome = palindrome.ToLower();
        for (int i = 0; i < palindrome.Length / 2; i++)
        {
            char firstLetter = lowerPalindrome[i];
            char secondLetter = lowerPalindrome[palindrome.Length - 1 - i];
            if (firstLetter != secondLetter)
            {
                return false;
            }
        }
        return true;
    }
}
