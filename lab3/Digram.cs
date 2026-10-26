namespace Lab3;

/// <summary>
/// Represents an immutable pair of characters (digraph/digram) processed by the Playfair cipher.
/// </summary>
public readonly record struct Digram(char First, char Second)
{
    public override string ToString() => $"{First}{Second}";
}
