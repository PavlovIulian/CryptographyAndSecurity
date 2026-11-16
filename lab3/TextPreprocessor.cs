namespace Lab3;

using System;
using System.Collections.Generic;
using System.Text;

public static class TextPreprocessor
{
    public const char DefaultFiller = 'X';
    public const char SecondaryFiller = 'Z';

    public static string CleanAndNormalize(string text)
    {
        var sb = new StringBuilder();
        foreach (char c in text.ToUpper())
        {
            if (char.IsWhiteSpace(c)) continue;
            char norm = (c == 'J') ? 'I' : c;
            sb.Append(norm);
        }
        return sb.ToString();
    }

    public static List<Digram> PreparePlaintext(string text)
    {
        string raw = CleanAndNormalize(text);
        var digrams = new List<Digram>();

        int i = 0;
        while (i < raw.Length)
        {
            char first = raw[i];

            if (i == raw.Length - 1)
            {
                // Odd trailing letter -> append x
                char pad = (first == DefaultFiller) ? SecondaryFiller : DefaultFiller;
                digrams.Add(new Digram(first, pad));
                i++;
            }
            else
            {
                char second = raw[i + 1];
                if (first == second)
                {
                    // Identical pair -> insert filler and advance only past first character
                    char filler = (first == DefaultFiller) ? SecondaryFiller : DefaultFiller;
                    digrams.Add(new Digram(first, filler));
                    i++;
                }
                else
                {
                    // Distinct pair -> form digram and advance past both characters
                    digrams.Add(new Digram(first, second));
                    i += 2;
                }
            }
        }

        return digrams;
    }


    public static List<Digram> PrepareCiphertext(string text)
    {
        string raw = CleanAndNormalize(text);
        if (raw.Length % 2 != 0)
        {
            raw += DefaultFiller; // Pad to maintain even pairing
        }

        var digrams = new List<Digram>();
        for (int i = 0; i < raw.Length; i += 2)
        {
            digrams.Add(new Digram(raw[i], raw[i + 1]));
        }

        return digrams;
    }
}
