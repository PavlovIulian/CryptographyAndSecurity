namespace Lab3;

using System;
using System.Linq;

/// <summary>
/// Handles console input reading, validation, and error messaging in English.
/// </summary>
public static class Logger
{
    public static bool IsLetterInAlphabet(char c, char[] alphabet)
    {
        return Array.IndexOf(alphabet, char.ToUpper(c)) != -1;
    }

    public static bool ValidateText(string text, char[] alphabet, out char invalidChar)
    {
        invalidChar = '\0';
        if (string.IsNullOrEmpty(text))
        {
            Console.WriteLine("[Error] Text cannot be empty.");
            return false;
        }

        foreach (char c in text)
        {
            if (c == ' ' || c == '\t' || c == '\r' || c == '\n') 
                continue;

            if (!IsLetterInAlphabet(c, alphabet))
            {
                invalidChar = c;
                Console.WriteLine($"[Error] Character '{c}' is not permitted!");
                Console.WriteLine("[Suggestion] Permitted range: letters of the Romanian alphabet ('A'-'Z', 'a'-'z', including Ă, Â, Î, Ș, Ț).");
                return false;
            }
        }
        return true;
    }

    public static bool ValidateKey(string key, char[] alphabet)
    {
        if (string.IsNullOrWhiteSpace(key) || key.Trim().Length < 7)
        {
            Console.WriteLine($"[Error] Key length must be at least 7 characters (you entered {key?.Trim().Length ?? 0}).");
            return false;
        }

        foreach (char c in key.Trim())
        {
            if (!IsLetterInAlphabet(c, alphabet))
            {
                Console.WriteLine($"[Error] Key contains invalid character '{c}'.");
                Console.WriteLine("[Suggestion] Permitted range: letters of the Romanian alphabet ('A'-'Z', 'a'-'z', including Ă, Â, Î, Ș, Ț).");
                return false;
            }
        }

        return true;
    }

    public static string ReadKey(char[]? alphabet = null, string prompt = "Enter the key (at least 7 letters): ")
    {
        alphabet ??= Alphabet.RomanianAlphabet;
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();

            if (ValidateKey(input, alphabet))
            {
                return input.ToUpper();
            }
        }
    }

    public static string ReadText(char[]? alphabet = null, string prompt = "Enter the text: ", bool removeSpaces = true)
    {
        alphabet ??= Alphabet.RomanianAlphabet;
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? "";

            if (ValidateText(input, alphabet, out _))
            {
                string upper = input.ToUpper();
                if (removeSpaces)
                {
                    upper = new string(upper.Where(c => !char.IsWhiteSpace(c)).ToArray());
                }
                return upper;
            }
        }
    }

    public static int ReadOperation()
    {
        while (true)
        {
            Console.WriteLine("1. Encrypt text");
            Console.WriteLine("2. Decrypt text");
            Console.Write("Enter your choice (1 or 2): ");
            string? choice = Console.ReadLine()?.Trim();
            if (choice == "1") return 1;
            if (choice == "2") return 2;
            Console.WriteLine("[Error] Invalid choice. Please enter 1 or 2.");
        }
    }
}
