namespace Lab3;

using System;
using System.Linq;

public static class Program
{
    public static void Main(string[] args)
    {
        if (args.Length > 0)
        {
            if (args[0] == "1" || args[0] == "encrypt") { RunEncryption(); return; }
            if (args[0] == "2" || args[0] == "decrypt") { RunDecryption(); return; }
            if (args[0] == "test") { RunAutomatedTests(); return; }
        }

        while (true)
        {
            Console.WriteLine("\n=======================================================");
            Console.WriteLine("   Laboratory Nr. 3: The Playfair Cipher (Romanian)    ");
            Console.WriteLine("   Student: Iulian Pavlov | Group: FAF-241             ");
            Console.WriteLine("=======================================================");
            Console.WriteLine("1. Encrypt text");
            Console.WriteLine("2. Decrypt text");
            Console.WriteLine("3. Run automated verification tests");
            Console.WriteLine("4. Exit");
            Console.Write("Enter your choice (1-4): ");

            string? choice = Console.ReadLine()?.Trim();
            switch (choice)
            {
                case "1":
                    RunEncryption();
                    break;
                case "2":
                    RunDecryption();
                    break;
                case "3":
                    RunAutomatedTests();
                    break;
                case "4":
                    Console.WriteLine("Goodbye!");
                    return;
                default:
                    Console.WriteLine("[Error] Invalid choice. Please select between 1 and 4.");
                    break;
            }
        }
    }

    public static void RunEncryption()
    {
        Console.WriteLine("\n--- Operation: Playfair Encryption ---");
        string key = Logger.ReadKey(Alphabet.RomanianAlphabet, "Enter the key (at least 7 letters): ");
        string text = Logger.ReadText(Alphabet.RomanianAlphabet, "Enter the plaintext to encrypt: ", removeSpaces: true);

        var cipher = new PlayfairCipher(key, Alphabet.RomanianPlayfairAlphabet);
        cipher.Matrix.Print();

        Console.WriteLine("--- Step-by-Step Encryption Process ---");
        string ciphertext = cipher.Encrypt(text, out var steps);
        foreach (var step in steps)
        {
            Console.WriteLine($"  {step}");
        }

        Console.WriteLine("\n" + new string('=', 55));
        Console.WriteLine($"Ciphertext obtained: {ciphertext}");
        Console.WriteLine(new string('=', 55));
    }

    public static void RunDecryption()
    {
        Console.WriteLine("\n--- Operation: Playfair Decryption ---");
        string key = Logger.ReadKey(Alphabet.RomanianAlphabet, "Enter the key (at least 7 letters): ");
        string ciphertext = Logger.ReadText(Alphabet.RomanianAlphabet, "Enter the ciphertext to decrypt: ", removeSpaces: true);

        var cipher = new PlayfairCipher(key, Alphabet.RomanianPlayfairAlphabet);
        cipher.Matrix.Print();

        Console.WriteLine("--- Step-by-Step Decryption Process ---");
        string decrypted = cipher.Decrypt(ciphertext, out var steps);
        foreach (var step in steps)
        {
            Console.WriteLine($"  {step}");
        }

        Console.WriteLine("\n" + new string('=', 55));
        Console.WriteLine($"Decrypted text: {decrypted}");
        Console.WriteLine("[Note] The final step of adding spaces according to message semantics is performed manually.");
        Console.WriteLine(new string('=', 55));
    }

    public static void RunAutomatedTests()
    {
        Console.WriteLine("\n=======================================================");
        Console.WriteLine("      AUTOMATED VERIFICATION TEST SUITE                ");
        Console.WriteLine("=======================================================");

        // Test 1: Standard university test case
        Console.WriteLine("\n[TEST 1] Standard Romanian Encryption & Decryption");
        string key1 = "SECURITATE"; // length 10 >= 7
        string plain1 = "UNIVERSITATEA TEHNICA A MOLDOVEI";

        var cipher1 = new PlayfairCipher(key1, Alphabet.RomanianPlayfairAlphabet);
        cipher1.Matrix.Print();

        string encrypted1 = cipher1.Encrypt(plain1, out var encSteps1);
        string decrypted1 = cipher1.Decrypt(encrypted1, out var decSteps1);

        var prepPairs1 = TextPreprocessor.PreparePlaintext(plain1);
        string expectedDecrypted1 = string.Join("", prepPairs1.Select(p => $"{p.First}{p.Second}"));

        Console.WriteLine($"  Key:              {key1}");
        Console.WriteLine($"  Original text:    {plain1}");
        Console.WriteLine($"  Ciphertext:       {encrypted1}");
        Console.WriteLine($"  Decrypted text:   {decrypted1}");
        Console.WriteLine($"  Expected text:    {expectedDecrypted1}");
        Console.WriteLine($"  Test 1 Status:    {(decrypted1 == expectedDecrypted1 ? "PASS" : "FAIL")}");

        // Test 2: Double-letter filler and trailing padding test
        Console.WriteLine("\n[TEST 2] Double-Letter Separation and Padding Verification");
        string key2 = "CRIPTOGRAFIE"; // length 12 >= 7
        string plain2 = "ACCELERARE CORECTA";

        var cipher2 = new PlayfairCipher(key2, Alphabet.RomanianPlayfairAlphabet);
        string encrypted2 = cipher2.Encrypt(plain2, out var encSteps2);
        string decrypted2 = cipher2.Decrypt(encrypted2, out var decSteps2);

        var prepPairs2 = TextPreprocessor.PreparePlaintext(plain2);
        string expectedDecrypted2 = string.Join("", prepPairs2.Select(p => $"{p.First}{p.Second}"));

        Console.WriteLine($"  Key:              {key2}");
        Console.WriteLine($"  Original text:    {plain2}");
        Console.WriteLine($"  Digrams formed:   {string.Join(" ", prepPairs2)}");
        Console.WriteLine($"  Ciphertext:       {encrypted2}");
        Console.WriteLine($"  Decrypted text:   {decrypted2}");
        Console.WriteLine($"  Test 2 Status:    {(decrypted2 == expectedDecrypted2 ? "PASS" : "FAIL")}");

        Console.WriteLine("\n=======================================================\n");
    }
}
