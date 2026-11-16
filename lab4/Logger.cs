namespace Lab4;

using System;
using System.Globalization;
using System.Linq;

/// <summary>
/// Handles user console input, strict validation, formatting, and informative diagnostics.
/// Adheres strictly to the style established in previous laboratories.
/// </summary>
public static class Logger
{
    /// <summary>
    /// Reads and validates a round index k between 1 and 16 with optional default value.
    /// </summary>
    public static int ReadRoundNumber(string prompt = "Enter DES round number k (1-16): ", int? defaultValue = null)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input) && defaultValue.HasValue)
            {
                return defaultValue.Value;
            }

            if (int.TryParse(input, out int k) && k >= 1 && k <= 16)
            {
                return k;
            }

            Console.WriteLine("[Error] Round number must be an integer between 1 and 16.");
            Console.WriteLine("[Suggestion] DES has exactly 16 Feistel rounds (e.g., enter 1, 8, or 16).");
        }
    }

    /// <summary>
    /// Reads and validates a 32-bit block with optional default hexadecimal value.
    /// Accepts either 8 hex characters or 32 binary bits.
    /// </summary>
    public static BitBlock Read32BitBlock(string prompt, string parameterName, string? defaultHex = null)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                if (!string.IsNullOrEmpty(defaultHex))
                {
                    return BitBlock.FromHexString(defaultHex, 32);
                }
                Console.WriteLine($"[Error] Input for {parameterName} cannot be empty.");
                continue;
            }

            // Remove internal spaces and optional hex prefix
            string clean = input.Replace(" ", "").Replace("\t", "");
            if (clean.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                clean = clean[2..];

            // Check if binary format (32 bits of 0 and 1)
            if (clean.Length == 32 && clean.All(c => c == '0' || c == '1'))
            {
                return BitBlock.FromBinaryString(clean);
            }

            // Check if hex format (8 hex characters)
            if (clean.Length == 8 && clean.All(Uri.IsHexDigit))
            {
                return BitBlock.FromHexString(clean, 32);
            }

            Console.WriteLine($"[Error] Invalid format for {parameterName}.");
            Console.WriteLine($"[Suggestion] Enter either exactly 8 hexadecimal characters (e.g. 'CC00CCFF')");
            Console.WriteLine($"             or exactly 32 binary bits ('0' and '1'). Length entered: {clean.Length}.");
        }
    }

    /// <summary>
    /// Reads and validates a 64-bit hexadecimal block (16 hex chars) with optional default value.
    /// </summary>
    public static BitBlock Read64BitBlock(string prompt, string parameterName, string? defaultHex = null)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                if (!string.IsNullOrEmpty(defaultHex))
                {
                    return BitBlock.FromHexString(defaultHex, 64);
                }
                Console.WriteLine($"[Error] Input for {parameterName} cannot be empty.");
                continue;
            }

            string clean = input.Replace(" ", "").Replace("\t", "");
            if (clean.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                clean = clean[2..];

            if (clean.Length == 16 && clean.All(Uri.IsHexDigit))
            {
                return BitBlock.FromHexString(clean, 64);
            }

            if (clean.Length == 64 && clean.All(c => c == '0' || c == '1'))
            {
                return BitBlock.FromBinaryString(clean);
            }

            Console.WriteLine($"[Error] Invalid format for {parameterName}.");
            Console.WriteLine($"[Suggestion] Enter exactly 16 hexadecimal characters (e.g. '0123456789ABCDEF') or 64 binary bits.");
        }
    }

    /// <summary>
    /// Prompts user to select an input mode: Manual vs. Random vs. Benchmark.
    /// </summary>
    public static int ReadOption(int minOption, int maxOption, string prompt = "Enter your choice: ")
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (int.TryParse(input, out int choice) && choice >= minOption && choice <= maxOption)
            {
                return choice;
            }

            Console.WriteLine($"[Error] Invalid option. Please enter a number between {minOption} and {maxOption}.");
        }
    }

    public static void PrintHeader(string title)
    {
        Console.WriteLine("\n" + new string('=', 65));
        Console.WriteLine($"  {title}");
        Console.WriteLine(new string('=', 65));
    }

    public static void PrintDivider()
    {
        Console.WriteLine(new string('-', 65));
    }
}

