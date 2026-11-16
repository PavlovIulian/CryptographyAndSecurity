namespace Lab4;

using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

/// <summary>
/// Immutable representation of an arbitrary-length bit block (e.g. 28, 32, 48, 56, 64 bits).
/// Bits are ordered from index 0 (MSB, Bit 1 in FIPS-46) to Length - 1 (LSB).
/// </summary>
public sealed class BitBlock : IEquatable<BitBlock>
{
    private readonly bool[] _bits;

    public int Length => _bits.Length;

    public BitBlock(bool[] bits)
    {
        ArgumentNullException.ThrowIfNull(bits);
        _bits = (bool[])bits.Clone();
    }

    public bool this[int index0] => _bits[index0];

    /// <summary>
    /// Retrieves a bit using 1-based indexing (1 = MSB, Length = LSB) matching FIPS-46 specification.
    /// </summary>
    public bool GetBit1Based(int bit1Based)
    {
        if (bit1Based < 1 || bit1Based > _bits.Length)
            throw new ArgumentOutOfRangeException(nameof(bit1Based), $"Index {bit1Based} must be between 1 and {_bits.Length}.");
        return _bits[bit1Based - 1];
    }

    /// <summary>
    /// Parses a binary string (e.g. "0101 1100" or "01011100") ignoring whitespace.
    /// </summary>
    public static BitBlock FromBinaryString(string binary)
    {
        ArgumentNullException.ThrowIfNull(binary);
        string clean = new(binary.Where(c => c == '0' || c == '1').ToArray());
        if (clean.Length == 0)
            throw new ArgumentException("Binary string must contain at least one bit ('0' or '1').", nameof(binary));

        bool[] bits = new bool[clean.Length];
        for (int i = 0; i < clean.Length; i++)
        {
            bits[i] = clean[i] == '1';
        }
        return new BitBlock(bits);
    }

    /// <summary>
    /// Parses a hexadecimal string (e.g. "CC00CCFF" or "0xCC00CCFF") into a bit block of expected length.
    /// </summary>
    public static BitBlock FromHexString(string hex, int? targetBitLength = null)
    {
        ArgumentNullException.ThrowIfNull(hex);
        string clean = hex.Trim();
        if (clean.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            clean = clean[2..];

        clean = new string(clean.Where(c => !char.IsWhiteSpace(c)).ToArray());
        if (clean.Length == 0)
            throw new ArgumentException("Hexadecimal string cannot be empty.", nameof(hex));

        bool[] bits = new bool[clean.Length * 4];
        for (int i = 0; i < clean.Length; i++)
        {
            int val = Convert.ToInt32(clean[i].ToString(), 16);
            for (int b = 0; b < 4; b++)
            {
                bits[i * 4 + b] = ((val >> (3 - b)) & 1) == 1;
            }
        }

        if (targetBitLength.HasValue && bits.Length != targetBitLength.Value)
        {
            if (bits.Length > targetBitLength.Value)
            {
                bits = bits[^targetBitLength.Value..];
            }
            else
            {
                bool[] padded = new bool[targetBitLength.Value];
                Array.Copy(bits, 0, padded, targetBitLength.Value - bits.Length, bits.Length);
                bits = padded;
            }
        }

        return new BitBlock(bits);
    }

    /// <summary>
    /// Creates a 32-bit block from an unsigned 32-bit integer (MSB first).
    /// </summary>
    public static BitBlock FromUInt32(uint value)
    {
        bool[] bits = new bool[32];
        for (int i = 0; i < 32; i++)
        {
            bits[i] = ((value >> (31 - i)) & 1) == 1;
        }
        return new BitBlock(bits);
    }

    /// <summary>
    /// Creates a 64-bit block from an unsigned 64-bit integer (MSB first).
    /// </summary>
    public static BitBlock FromUInt64(ulong value)
    {
        bool[] bits = new bool[64];
        for (int i = 0; i < 64; i++)
        {
            bits[i] = ((value >> (63 - i)) & 1) == 1;
        }
        return new BitBlock(bits);
    }

    /// <summary>
    /// Generates a cryptographically strong random bit block of given bit length.
    /// </summary>
    public static BitBlock Random(int bitLength)
    {
        if (bitLength <= 0)
            throw new ArgumentOutOfRangeException(nameof(bitLength), "Length must be positive.");

        int byteCount = (bitLength + 7) / 8;
        byte[] buffer = new byte[byteCount];
        RandomNumberGenerator.Fill(buffer);

        bool[] bits = new bool[bitLength];
        for (int i = 0; i < bitLength; i++)
        {
            int byteIdx = i / 8;
            int bitIdx = 7 - (i % 8);
            bits[i] = ((buffer[byteIdx] >> bitIdx) & 1) == 1;
        }
        return new BitBlock(bits);
    }

    /// <summary>
    /// Permutes the block using a 1-based permutation table (e.g. P-box, IP, E, PC-1, PC-2).
    /// Output length matches the size of the permutation table.
    /// </summary>
    public BitBlock Permute(int[] table)
    {
        ArgumentNullException.ThrowIfNull(table);
        bool[] result = new bool[table.Length];
        for (int i = 0; i < table.Length; i++)
        {
            int sourceBit1Based = table[i];
            result[i] = GetBit1Based(sourceBit1Based);
        }
        return new BitBlock(result);
    }

    /// <summary>
    /// Performs bitwise XOR between two blocks of identical length.
    /// </summary>
    public static BitBlock Xor(BitBlock a, BitBlock b)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);
        if (a.Length != b.Length)
            throw new ArgumentException($"Blocks must have identical length for XOR (got {a.Length} and {b.Length}).");

        bool[] result = new bool[a.Length];
        for (int i = 0; i < a.Length; i++)
        {
            result[i] = a._bits[i] ^ b._bits[i];
        }
        return new BitBlock(result);
    }

    public static BitBlock operator ^(BitBlock a, BitBlock b) => Xor(a, b);

    /// <summary>
    /// Splits this block into two equal halves (Left and Right).
    /// </summary>
    public (BitBlock Left, BitBlock Right) Split()
    {
        if (Length % 2 != 0)
            throw new InvalidOperationException("Cannot split block with odd length.");

        int half = Length / 2;
        bool[] left = new bool[half];
        bool[] right = new bool[half];
        Array.Copy(_bits, 0, left, 0, half);
        Array.Copy(_bits, half, right, 0, half);
        return (new BitBlock(left), new BitBlock(right));
    }

    /// <summary>
    /// Concatenates two bit blocks.
    /// </summary>
    public static BitBlock Concat(BitBlock left, BitBlock right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        bool[] result = new bool[left.Length + right.Length];
        Array.Copy(left._bits, 0, result, 0, left.Length);
        Array.Copy(right._bits, 0, result, left.Length, right.Length);
        return new BitBlock(result);
    }

    /// <summary>
    /// Circularly shifts the bits to the left by shiftCount positions.
    /// </summary>
    public BitBlock CircularLeftShift(int shiftCount)
    {
        if (Length == 0) return this;
        int shift = shiftCount % Length;
        if (shift < 0) shift += Length;
        if (shift == 0) return this;

        bool[] result = new bool[Length];
        Array.Copy(_bits, shift, result, 0, Length - shift);
        Array.Copy(_bits, 0, result, Length - shift, shift);
        return new BitBlock(result);
    }

    /// <summary>
    /// Converts the bit block into an uppercase hexadecimal string.
    /// Length must be divisible by 4.
    /// </summary>
    public string ToHexString()
    {
        if (Length % 4 != 0)
        {
            // Pad left with zeros to nibble boundary
            int pad = 4 - (Length % 4);
            bool[] padded = new bool[Length + pad];
            Array.Copy(_bits, 0, padded, pad, Length);
            return new BitBlock(padded).ToHexString();
        }

        var sb = new StringBuilder(Length / 4);
        for (int i = 0; i < Length; i += 4)
        {
            int val = 0;
            for (int b = 0; b < 4; b++)
            {
                if (_bits[i + b]) val |= (1 << (3 - b));
            }
            sb.Append(val.ToString("X"));
        }
        return sb.ToString();
    }

    /// <summary>
    /// Formats the bit block as a contiguous binary string (no spaces).
    /// </summary>
    public string ToBinaryString()
    {
        var sb = new StringBuilder(Length);
        for (int i = 0; i < Length; i++)
        {
            sb.Append(_bits[i] ? '1' : '0');
        }
        return sb.ToString();
    }

    /// <summary>
    /// Formats the bit block as binary string grouped by groupSize (default 4).
    /// </summary>
    public string ToSpacedBinaryString(int groupSize = 4)
    {
        if (groupSize <= 0) return ToBinaryString();
        var sb = new StringBuilder();
        for (int i = 0; i < Length; i++)
        {
            if (i > 0 && i % groupSize == 0)
                sb.Append(' ');
            sb.Append(_bits[i] ? '1' : '0');
        }
        return sb.ToString();
    }

    /// <summary>
    /// Converts to standard uint (valid for Length <= 32).
    /// </summary>
    public uint ToUInt32()
    {
        if (Length > 32)
            throw new InvalidOperationException($"Cannot convert {Length}-bit block to 32-bit uint without overflow.");

        uint val = 0;
        for (int i = 0; i < Length; i++)
        {
            if (_bits[i]) val |= (1u << (Length - 1 - i));
        }
        return val;
    }

    /// <summary>
    /// Converts to standard ulong (valid for Length <= 64).
    /// </summary>
    public ulong ToUInt64()
    {
        if (Length > 64)
            throw new InvalidOperationException($"Cannot convert {Length}-bit block to 64-bit ulong without overflow.");

        ulong val = 0;
        for (int i = 0; i < Length; i++)
        {
            if (_bits[i]) val |= (1ul << (Length - 1 - i));
        }
        return val;
    }

    public override string ToString() => ToHexString();

    public bool Equals(BitBlock? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        if (Length != other.Length) return false;
        return _bits.AsSpan().SequenceEqual(other._bits.AsSpan());
    }

    public override bool Equals(object? obj) => Equals(obj as BitBlock);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Length);
        for (int i = 0; i < Length; i++) hash.Add(_bits[i]);
        return hash.ToHashCode();
    }

    public static bool operator ==(BitBlock? left, BitBlock? right) => Equals(left, right);
    public static bool operator !=(BitBlock? left, BitBlock? right) => !Equals(left, right);
}
