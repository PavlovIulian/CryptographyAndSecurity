namespace Lab3;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Encapsulates the 6x5 Playfair matrix representation, key layout construction, 
/// position lookups, and visual display for the Romanian 30-letter alphabet (J mapped to I).
/// </summary>
public class PlayfairMatrix
{
    public const int Rows = 6;
    public const int Cols = 5;

    private readonly char[,] _grid = new char[Rows, Cols];
    private readonly Dictionary<char, (int Row, int Col)> _positions = new();

    public string SecretKey { get; }
    public char[] AlphabetUsed { get; }

    public PlayfairMatrix(string key, char[]? alphabet = null)
    {
        SecretKey = key;
        AlphabetUsed = alphabet ?? Alphabet.RomanianPlayfairAlphabet;
        BuildGrid(key, AlphabetUsed);
    }

    private void BuildGrid(string key, char[] alphabet)
    {
        var used = new HashSet<char>();
        var sequence = new List<char>();

        // 1. Place unique characters from secret key (converting 'J' -> 'I')
        foreach (char c in key.ToUpper())
        {
            char norm = (c == 'J') ? 'I' : c;
            if (alphabet.Contains(norm) && used.Add(norm))
            {
                sequence.Add(norm);
            }
        }

        // 2. Append all remaining unused alphabet characters in alphabetical order
        foreach (char c in alphabet)
        {
            char norm = (c == 'J') ? 'I' : c;
            if (used.Add(norm))
            {
                sequence.Add(norm);
            }
        }

        // 3. Populate 6x5 matrix and fast position lookup dictionary
        int index = 0;
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                char ch = sequence[index++];
                _grid[r, c] = ch;
                _positions[ch] = (r, c);
            }
        }
    }

    public (int Row, int Col) GetPosition(char c)
    {
        char norm = (char.ToUpper(c) == 'J') ? 'I' : char.ToUpper(c);
        if (_positions.TryGetValue(norm, out var pos))
        {
            return pos;
        }
        throw new ArgumentException($"Character '{c}' was not found in the Playfair matrix.");
    }

    public char GetChar(int row, int col)
    {
        int r = (row % Rows + Rows) % Rows;
        int c = (col % Cols + Cols) % Cols;
        return _grid[r, c];
    }

    public void Print()
    {
        Console.WriteLine("\n--- Playfair Matrix 6x5 (Romanian Alphabet without 'J') ---");
        Console.WriteLine("    |   0   1   2   3   4 ");
        Console.WriteLine("----+---------------------");
        for (int r = 0; r < Rows; r++)
        {
            Console.Write($"  {r} |");
            for (int c = 0; c < Cols; c++)
            {
                Console.Write($"{_grid[r, c],4}");
            }
            Console.WriteLine();
        }
        Console.WriteLine("--------------------------\n");
    }
}
