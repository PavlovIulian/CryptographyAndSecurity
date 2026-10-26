namespace Lab3;

public static class Alphabet
{
    // The official 31-letter Romanian alphabet
    public static readonly char[] RomanianAlphabet = 
    {
        'A', 'Ă', 'Â', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'Î', 'J', 'K', 'L', 'M',
        'N', 'O', 'P', 'Q', 'R', 'S', 'Ș', 'T', 'Ț', 'U', 'V', 'W', 'X', 'Y', 'Z'
    };

    // Standard English alphabet (26 letters)
    public static readonly char[] EnglishAlphabet = 
    {
        'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M',
        'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z'
    };

    // 30-letter Romanian alphabet for Playfair 6x5 matrix (letter 'J' is mapped to 'I')
    public static readonly char[] RomanianPlayfairAlphabet = 
    {
        'A', 'Ă', 'Â', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'Î', 'K', 'L', 'M',
        'N', 'O', 'P', 'Q', 'R', 'S', 'Ș', 'T', 'Ț', 'U', 'V', 'W', 'X', 'Y', 'Z'
    };

    public static char NormalizePlayfair(char c)
    {
        c = char.ToUpper(c);
        return c == 'J' ? 'I' : c;
    }

    public static int IndexOf(char c, char[] alphabet)
    {
        return Array.IndexOf(alphabet, char.ToUpper(c));
    }
}
