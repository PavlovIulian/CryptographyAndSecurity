namespace Lab4;

using System;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// Complete implementation of the Data Encryption Standard (DES) algorithm according to FIPS PUB 46-3.
/// Includes the full key schedule generation, 16 Feistel rounds, and transparent round tracing.
/// </summary>
public sealed class DesCipher
{
    private readonly BitBlock[] _roundKeys; // 16 subkeys of 48 bits each (K1 to K16)

    public IReadOnlyList<BitBlock> RoundKeys => _roundKeys;

    /// <summary>
    /// Initializes the DES cipher engine by deriving 16 48-bit subkeys from a 64-bit master key.
    /// </summary>
    public DesCipher(BitBlock masterKey64)
    {
        ArgumentNullException.ThrowIfNull(masterKey64);
        if (masterKey64.Length != 64)
            throw new ArgumentException($"Master key must be exactly 64 bits (got {masterKey64.Length}).", nameof(masterKey64));

        _roundKeys = GenerateKeySchedule(masterKey64);
    }

    /// <summary>
    /// Derives the 16 48-bit subkeys Kn using PC-1, round shifts, and PC-2.
    /// </summary>
    public static BitBlock[] GenerateKeySchedule(BitBlock masterKey64)
    {
        // 1. PC-1: 64 bits -> 56 bits (drops 8 parity bits: 8, 16, 24, 32, 40, 48, 56, 64)
        BitBlock kPlus = masterKey64.Permute(DesTables.PC1);

        // 2. Split into two 28-bit halves: C0 and D0
        var (c, d) = kPlus.Split();

        BitBlock[] subkeys = new BitBlock[16];

        // 3. 16 Rounds of left shifts and PC-2 compression
        for (int round = 0; round < 16; round++)
        {
            int shift = DesTables.SHIFTS[round];
            c = c.CircularLeftShift(shift);
            d = d.CircularLeftShift(shift);

            // Concatenate Cn and Dn (56 bits)
            BitBlock cdCombined = BitBlock.Concat(c, d);

            // PC-2: 56 bits -> 48 bits
            subkeys[round] = cdCombined.Permute(DesTables.PC2);
        }

        return subkeys;
    }

    /// <summary>
    /// Evaluates the DES Feistel round function f(R_{n-1}, Kn).
    /// Steps: Expansion E (32->48) -> XOR with Kn -> 8 S-Boxes (48->32) -> P-box (32->32).
    /// </summary>
    public static (BitBlock FeistelOutput, BitBlock SboxOutput, BitBlock ExpandedR, BitBlock XorSubkey) 
        ComputeFeistelFunction(BitBlock rPrev, BitBlock subkey48)
    {
        if (rPrev.Length != 32)
            throw new ArgumentException($"R_{{n-1}} must be 32 bits (got {rPrev.Length}).", nameof(rPrev));
        if (subkey48.Length != 48)
            throw new ArgumentException($"Subkey must be 48 bits (got {subkey48.Length}).", nameof(subkey48));

        // 1. Expansion E: 32 bits -> 48 bits
        BitBlock expandedR = rPrev.Permute(DesTables.E);

        // 2. XOR with round subkey: 48 bits
        BitBlock xorSubkey = expandedR ^ subkey48;

        // 3. S-box substitution: 8 boxes x 6 bits -> 8 boxes x 4 bits = 32 bits
        bool[] sboxOutputBits = new bool[32];
        for (int s = 0; s < 8; s++)
        {
            // Extract 6 bits for box s
            int b1 = xorSubkey[s * 6 + 0] ? 1 : 0;
            int b2 = xorSubkey[s * 6 + 1] ? 1 : 0;
            int b3 = xorSubkey[s * 6 + 2] ? 1 : 0;
            int b4 = xorSubkey[s * 6 + 3] ? 1 : 0;
            int b5 = xorSubkey[s * 6 + 4] ? 1 : 0;
            int b6 = xorSubkey[s * 6 + 5] ? 1 : 0;

            int row = (b1 << 1) | b6;
            int col = (b2 << 3) | (b3 << 2) | (b4 << 1) | b5;

            int val = DesTables.S_BOXES[s, row, col];
            for (int bit = 0; bit < 4; bit++)
            {
                sboxOutputBits[s * 4 + bit] = ((val >> (3 - bit)) & 1) == 1;
            }
        }

        BitBlock sboxOutput = new(sboxOutputBits);

        // 4. P-box permutation: 32 bits -> 32 bits
        BitBlock feistelOutput = PBoxPermutation.Permute(sboxOutput);

        return (feistelOutput, sboxOutput, expandedR, xorSubkey);
    }

    /// <summary>
    /// Executes a single full DES round k, showing the complete flow including Task 2.8.
    /// </summary>
    public static void SimulateRound(int roundK, BitBlock lPrev, BitBlock rPrev, BitBlock subkey48)
    {
        Console.WriteLine($"\n=======================================================");
        Console.WriteLine($"      SIMULATING FULL DES ROUND {roundK} OF 16         ");
        Console.WriteLine($"=======================================================");
        Console.WriteLine($"  Input L_{roundK - 1}:  0x{lPrev.ToHexString()}  ({lPrev.ToSpacedBinaryString(4)})");
        Console.WriteLine($"  Input R_{roundK - 1}:  0x{rPrev.ToHexString()}  ({rPrev.ToSpacedBinaryString(4)})");
        Console.WriteLine($"  Subkey K_{roundK}: 0x{subkey48.ToHexString()}  ({subkey48.ToSpacedBinaryString(6)})");

        var (f, sboxOut, expandedR, xorSubkey) = ComputeFeistelFunction(rPrev, subkey48);

        Console.WriteLine($"\n  [Step A] Expansion E(R_{roundK - 1}) (32 -> 48 bits):");
        Console.WriteLine($"    {expandedR.ToSpacedBinaryString(6)}");

        Console.WriteLine($"\n  [Step B] XOR with Subkey K_{roundK} (48 bits):");
        Console.WriteLine($"    E(R) ^ K: {xorSubkey.ToSpacedBinaryString(6)}");

        Console.WriteLine($"\n  [Step C] S-Box Substitution (8 boxes -> 32 bits):");
        for (int s = 0; s < 8; s++)
        {
            string b6 = "";
            for (int bit = 0; bit < 6; bit++) b6 += xorSubkey[s * 6 + bit] ? '1' : '0';
            string b4 = "";
            for (int bit = 0; bit < 4; bit++) b4 += sboxOut[s * 4 + bit] ? '1' : '0';
            Console.WriteLine($"    S{s + 1}({b6}) = {b4} (0x{Convert.ToInt32(b4, 2):X})");
        }
        Console.WriteLine($"  Concatenated S-Box Output S: 0x{sboxOut.ToHexString()} ({sboxOut.ToSpacedBinaryString(4)})");

        Console.WriteLine($"\n  >>> NOTE: TASK 2.8 TAKES OVER FROM HERE: <<<");
        var task28 = RoundFeistelCalculator.ComputeR(roundK, lPrev, sboxOut);
        foreach (var step in task28.Steps)
        {
            Console.WriteLine($"    {step}");
        }

        Console.WriteLine($"\n  Round {roundK} Next Half States:");
        Console.WriteLine($"    L_{roundK} = R_{roundK - 1} = 0x{rPrev.ToHexString()}");
        Console.WriteLine($"    R_{roundK} = 0x{task28.R_Current.ToHexString()}");
        Console.WriteLine($"=======================================================\n");
    }

    /// <summary>
    /// Encrypts a 64-bit plaintext block using full 16-round DES.
    /// </summary>
    public BitBlock EncryptBlock(BitBlock plaintext64, out List<string> roundLogs)
    {
        if (plaintext64.Length != 64)
            throw new ArgumentException($"Block must be 64 bits (got {plaintext64.Length}).", nameof(plaintext64));

        roundLogs = new List<string>();
        roundLogs.Add($"Initial Plaintext M: 0x{plaintext64.ToHexString()} ({plaintext64.ToSpacedBinaryString(4)})");

        // 1. Initial Permutation (IP)
        BitBlock ipBlock = plaintext64.Permute(DesTables.IP);
        roundLogs.Add($"After Initial Permutation IP: 0x{ipBlock.ToHexString()}");

        var (l, r) = ipBlock.Split();
        roundLogs.Add($"L0: 0x{l.ToHexString()} | R0: 0x{r.ToHexString()}");

        // 2. 16 Feistel rounds
        for (int round = 1; round <= 16; round++)
        {
            BitBlock subkey = _roundKeys[round - 1];
            var (f, sboxOut, _, _) = ComputeFeistelFunction(r, subkey);
            BitBlock nextR = l ^ f;
            BitBlock nextL = r;

            roundLogs.Add($"Round {round,2}: L={nextL.ToHexString()} R={nextR.ToHexString()} | S-Box Out: {sboxOut.ToHexString()} | f: {f.ToHexString()} | Subkey: {subkey.ToHexString()}");

            l = nextL;
            r = nextR;
        }

        // 3. Final Swap: R16 L16
        BitBlock preOutput = BitBlock.Concat(r, l);
        roundLogs.Add($"After Final 16-Round Swap (R16 L16): 0x{preOutput.ToHexString()}");

        // 4. Inverse Initial Permutation (IP^-1)
        BitBlock ciphertext = preOutput.Permute(DesTables.IP_INV);
        roundLogs.Add($"Final Ciphertext C (after IP^-1): 0x{ciphertext.ToHexString()}");

        return ciphertext;
    }

    /// <summary>
    /// Decrypts a 64-bit ciphertext block using full 16-round DES with reversed subkey schedule.
    /// </summary>
    public BitBlock DecryptBlock(BitBlock ciphertext64, out List<string> roundLogs)
    {
        if (ciphertext64.Length != 64)
            throw new ArgumentException($"Block must be 64 bits (got {ciphertext64.Length}).", nameof(ciphertext64));

        roundLogs = new List<string>();
        roundLogs.Add($"Initial Ciphertext C: 0x{ciphertext64.ToHexString()}");

        // 1. Initial Permutation (IP)
        BitBlock ipBlock = ciphertext64.Permute(DesTables.IP);
        var (l, r) = ipBlock.Split();

        // 2. 16 Feistel rounds in reverse key order (K16 down to K1)
        for (int round = 1; round <= 16; round++)
        {
            BitBlock subkey = _roundKeys[16 - round]; // Reversed subkeys!
            var (f, _, _, _) = ComputeFeistelFunction(r, subkey);
            BitBlock nextR = l ^ f;
            BitBlock nextL = r;

            roundLogs.Add($"Decryption Round {round,2}: L={nextL.ToHexString()} R={nextR.ToHexString()} (Using K_{17 - round})");

            l = nextL;
            r = nextR;
        }

        // 3. Final Swap: R16 L16
        BitBlock preOutput = BitBlock.Concat(r, l);

        // 4. Inverse Initial Permutation (IP^-1)
        BitBlock plaintext = preOutput.Permute(DesTables.IP_INV);
        roundLogs.Add($"Decrypted Plaintext M: 0x{plaintext.ToHexString()}");

        return plaintext;
    }
}

