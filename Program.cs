// See https://aka.ms/new-console-template for more information
Console.Write("Input: ");
string text = Console.ReadLine() ?? "";

text = text.ToLower();

bool isPalindrome = true;

for (int i = 0; i < text.Length / 2; i++)
{
    if (text[i] != text[text.Length - 1 - i])
    {
        isPalindrome = false;
        break;
    }
}

Console.WriteLine(isPalindrome ? "Palindrome" : "Not palindrome");
