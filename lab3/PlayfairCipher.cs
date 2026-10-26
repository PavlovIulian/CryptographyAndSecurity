namespace Lab3;

using System.Collections.Generic;
using System.Text;

/// <summary>
/// Core Playfair cryptographic engine implementing digraph substitution rules
/// (Rectangle rule, Same Row rule, Same Column rule) for encryption and decryption.
/// </summary>
public class PlayfairCipher
{
    public PlayfairMatrix Matrix { get; }

    public PlayfairCipher(PlayfairMatrix matrix)
    {
        Matrix = matrix;
    }

    public PlayfairCipher(string key, char[]? alphabet = null)
        : this(new PlayfairMatrix(key, alphabet))
    {
    }

    /// <summary>
    /// Encrypts a single digram according to the Playfair rules.
    /// </summary>
    public Digram EncryptDigram(Digram input, out string ruleApplied)
    {
        var (r1, c1) = Matrix.GetPosition(input.First);
        var (r2, c2) = Matrix.GetPosition(input.Second);

        if (r1 == r2)
        {
            // Same row: shift right (modulo Cols)
            char cOut1 = Matrix.GetChar(r1, c1 + 1);
            char cOut2 = Matrix.GetChar(r2, c2 + 1);
            ruleApplied = "Same row (shift right)";
            return new Digram(cOut1, cOut2);
        }
        else if (c1 == c2)
        {
            // Same column: shift down (modulo Rows)
            char cOut1 = Matrix.GetChar(r1 + 1, c1);
            char cOut2 = Matrix.GetChar(r2 + 1, c2);
            ruleApplied = "Same column (shift down)";
            return new Digram(cOut1, cOut2);
        }
        else
        {
            // Rectangle: swap columns
            char cOut1 = Matrix.GetChar(r1, c2);
            char cOut2 = Matrix.GetChar(r2, c1);
            ruleApplied = "Rectangle (swap columns)";
            return new Digram(cOut1, cOut2);
        }
    }

    /// <summary>
    /// Decrypts a single digram by reversing the Playfair rules.
    /// </summary>
    public Digram DecryptDigram(Digram input, out string ruleApplied)
    {
        var (r1, c1) = Matrix.GetPosition(input.First);
        var (r2, c2) = Matrix.GetPosition(input.Second);

        if (r1 == r2)
        {
            // Same row: shift left (modulo Cols)
            char pOut1 = Matrix.GetChar(r1, c1 - 1);
            char pOut2 = Matrix.GetChar(r2, c2 - 1);
            ruleApplied = "Same row (shift left)";
            return new Digram(pOut1, pOut2);
        }
        else if (c1 == c2)
        {
            // Same column: shift up (modulo Rows)
            char pOut1 = Matrix.GetChar(r1 - 1, c1);
            char pOut2 = Matrix.GetChar(r2 - 1, c2);
            ruleApplied = "Same column (shift up)";
            return new Digram(pOut1, pOut2);
        }
        else
        {
            // Rectangle: swap columns (symmetric transformation)
            char pOut1 = Matrix.GetChar(r1, c2);
            char pOut2 = Matrix.GetChar(r2, c1);
            ruleApplied = "Rectangle (swap columns)";
            return new Digram(pOut1, pOut2);
        }
    }

    /// <summary>
    /// Encrypts plaintext and returns the ciphertext along with detailed step descriptions.
    /// </summary>
    public string Encrypt(string plaintext, out List<string> steps)
    {
        var digrams = TextPreprocessor.PreparePlaintext(plaintext);
        var sb = new StringBuilder();
        steps = new List<string>();

        foreach (var digram in digrams)
        {
            var encrypted = EncryptDigram(digram, out string rule);
            sb.Append(encrypted.First).Append(encrypted.Second);
            steps.Add($"({digram}) -> [{encrypted}] : {rule}");
        }

        return sb.ToString();
    }

    /// <summary>
    /// Decrypts ciphertext and returns the raw plaintext along with detailed step descriptions.
    /// </summary>
    public string Decrypt(string ciphertext, out List<string> steps)
    {
        var digrams = TextPreprocessor.PrepareCiphertext(ciphertext);
        var sb = new StringBuilder();
        steps = new List<string>();

        foreach (var digram in digrams)
        {
            var decrypted = DecryptDigram(digram, out string rule);
            sb.Append(decrypted.First).Append(decrypted.Second);
            steps.Add($"[{digram}] -> ({decrypted}) : {rule}");
        }

        return sb.ToString();
    }
}
