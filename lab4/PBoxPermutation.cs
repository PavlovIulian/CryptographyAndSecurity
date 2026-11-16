namespace Lab4;

using System;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// Domain model encapsulating the DES 32-bit P-box permutation operation.
/// Transforms the 32-bit S-box output S into the Feistel round function output f = P(S).
/// </summary>
public static class PBoxPermutation
{
    /// <summary>
    /// Permutes the 32-bit S-box output block using the DES P-box table.
    /// </summary>
    public static BitBlock Permute(BitBlock sboxOutput)
    {
        ArgumentNullException.ThrowIfNull(sboxOutput);
        if (sboxOutput.Length != 32)
            throw new ArgumentException($"S-box output must be exactly 32 bits (got {sboxOutput.Length}).", nameof(sboxOutput));

        return sboxOutput.Permute(DesTables.P);
    }

    /// <summary>
    /// Executes the P-box permutation with full step-by-step diagnostic logging.
    /// </summary>
    public static BitBlock PermuteWithTrace(BitBlock sboxOutput, out List<string> steps)
    {
        ArgumentNullException.ThrowIfNull(sboxOutput);
        if (sboxOutput.Length != 32)
            throw new ArgumentException($"S-box output must be exactly 32 bits (got {sboxOutput.Length}).", nameof(sboxOutput));

        steps = new List<string>();
        bool[] resultBits = new bool[32];

        steps.Add($"Input S-Box Output Block (32 bits):");
        steps.Add($"  Binary: {sboxOutput.ToSpacedBinaryString(4)}");
        steps.Add($"  Hex:    0x{sboxOutput.ToHexString()}");
        steps.Add(string.Empty);
        steps.Add("Permutation Mapping (Bit-by-Bit through Table P):");

        for (int outIdx0 = 0; outIdx0 < 32; outIdx0++)
        {
            int outBit1Based = outIdx0 + 1;
            int srcBit1Based = DesTables.P[outIdx0];
            bool bitVal = sboxOutput.GetBit1Based(srcBit1Based);
            resultBits[outIdx0] = bitVal;

            int srcSbox = (srcBit1Based - 1) / 4 + 1;
            int srcSboxBit = (srcBit1Based - 1) % 4 + 1;

            steps.Add($"  Output Bit {outBit1Based,2} <- Input Bit {srcBit1Based,2} (from S{srcSbox}[bit {srcSboxBit}]) = {(bitVal ? '1' : '0')}");
        }

        var permuted = new BitBlock(resultBits);
        steps.Add(string.Empty);
        steps.Add($"Result of P-Box Permutation f = P(S):");
        steps.Add($"  Binary: {permuted.ToSpacedBinaryString(4)}");
        steps.Add($"  Hex:    0x{permuted.ToHexString()}");

        return permuted;
    }

    /// <summary>
    /// Produces a human-readable analysis of how P-box diffuses the 8 S-box nibbles.
    /// </summary>
    public static string AnalyzeDiffusion()
    {
        var sb = new StringBuilder();
        sb.AppendLine("+------+-------------+------------------------------------------------------+");
        sb.AppendLine("| SBox | Input Bits  | Distributed to Output Positions in f = P(S)         |");
        sb.AppendLine("+------+-------------+------------------------------------------------------+");

        for (int s = 1; s <= 8; s++)
        {
            int startBit = (s - 1) * 4 + 1;
            int endBit = s * 4;
            var destinations = new List<string>();

            for (int b = startBit; b <= endBit; b++)
            {
                // Find where bit b goes in P
                for (int pIdx = 0; pIdx < 32; pIdx++)
                {
                    if (DesTables.P[pIdx] == b)
                    {
                        destinations.Add($"Bit {b}->Out {pIdx + 1}");
                    }
                }
            }

            sb.AppendLine($"|  S{s}  |  {startBit,2} .. {endBit,2}   | {string.Join(", ", destinations),-52} |");
        }
        sb.AppendLine("+------+-------------+------------------------------------------------------+");
        return sb.ToString();
    }
}

