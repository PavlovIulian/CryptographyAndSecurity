namespace Lab3;

public readonly record struct Digram(char First, char Second)
{
    public override string ToString() => $"{First}{Second}";
}
