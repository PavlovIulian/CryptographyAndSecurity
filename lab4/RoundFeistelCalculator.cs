namespace Lab4;

using System;
using System.Collections.Generic;
using System.Text;

/// <summary>
/// Result container holding all intermediate and final outputs of Task 2.8.
/// </summary>
public record Task28Result(
    int RoundK,
    BitBlock L_Prev,
    BitBlock SboxOutput,
    BitBlock FeistelF,
    BitBlock R_Current,
    List<string> Steps,
    string PTableAscii,
    string XorAlignmentAscii
);

/// <summary>
/// Core engine implementing Task 2.8:
/// "Să se calculeze R_i pentru runda k a algoritmului DES, dacă se cunoaște L_{k-1} și rezultatul aplicării cutiilor-S."
/// 
/// Formula:
///   f(R_{k-1}, K_k) = P(S_1(B_1) S_2(B_2) ... S_8(B_8))
///   R_k = L_{k-1} ^ f(R_{k-1}, K_k)
/// </summary>
public static class RoundFeistelCalculator
{
    /// <summary>
    /// Computes R_k from L_{k-1} and the 32-bit S-box output S, providing complete intermediate step-by-step logs.
    /// </summary>
    public static Task28Result ComputeR(int roundK, BitBlock lPrev, BitBlock sboxOutput)
    {
        ArgumentNullException.ThrowIfNull(lPrev);
        ArgumentNullException.ThrowIfNull(sboxOutput);

        if (roundK < 1 || roundK > 16)
            throw new ArgumentOutOfRangeException(nameof(roundK), $"Round index k must be between 1 and 16 (got {roundK}).");

        if (lPrev.Length != 32)
            throw new ArgumentException($"L_{{k-1}} must be exactly 32 bits (got {lPrev.Length}).", nameof(lPrev));

        if (sboxOutput.Length != 32)
            throw new ArgumentException($"S-box output must be exactly 32 bits (got {sboxOutput.Length}).", nameof(sboxOutput));

        var steps = new List<string>();

        // Step 1: Input details
        steps.Add($"[STEP 1] Input Parameters for Round k = {roundK}:");
        steps.Add($"  L_{{k-1}} (Left block from round {roundK - 1}):");
        steps.Add($"    Hex:    0x{lPrev.ToHexString()}");
        steps.Add($"    Binary: {lPrev.ToSpacedBinaryString(4)}");
        steps.Add($"  S-Box Output S = S1(B1)S2(B2)...S8(B8):");
        steps.Add($"    Hex:    0x{sboxOutput.ToHexString()}");
        steps.Add($"    Binary: {sboxOutput.ToSpacedBinaryString(4)}");
        steps.Add(string.Empty);

        // Step 2: Display P-Box Permutation Table
        string pTableAscii = DesTables.FormatPBoxTable();
        steps.Add("[STEP 2] Permutation Table P Applied to S-Box Output:");
        steps.Add(pTableAscii);

        // Step 3: Compute f = P(S) with bit trace
        steps.Add("[STEP 3] Performing 32-Bit Permutation f = P(S):");
        var feistelF = PBoxPermutation.PermuteWithTrace(sboxOutput, out var pSteps);
        foreach (var s in pSteps)
        {
            steps.Add($"  {s}");
        }
        steps.Add(string.Empty);

        // Step 4: Bitwise XOR operation L_{k-1} ^ f
        steps.Add($"[STEP 4] Computing R_{roundK} = L_{{{roundK - 1}}} ^ f(R_{{{roundK - 1}}}, K_{roundK}):");
        var rCurrent = lPrev ^ feistelF;

        var xorSb = new StringBuilder();
        xorSb.AppendLine("+-----------------------------------------------------------------------------+");
        xorSb.AppendLine($"| Bitwise XOR Alignment for Round k = {roundK,-2}                                      |");
        xorSb.AppendLine("+-----------------------------------------------------------------------------+");
        xorSb.AppendLine($"| L_{roundK - 1,-2} (Binary) : {lPrev.ToSpacedBinaryString(4)}  (0x{lPrev.ToHexString()}) |");
        xorSb.AppendLine($"| f     (Binary) : {feistelF.ToSpacedBinaryString(4)}  (0x{feistelF.ToHexString()}) |");
        xorSb.AppendLine("|                  ------------------------------------------------           |");
        xorSb.AppendLine($"| R_{roundK,-2} (Binary) : {rCurrent.ToSpacedBinaryString(4)}  (0x{rCurrent.ToHexString()}) |");
        xorSb.AppendLine("+-----------------------------------------------------------------------------+");

        string xorAlignmentAscii = xorSb.ToString();
        steps.Add(xorAlignmentAscii);

        // Detailed nibble-by-nibble breakdown
        steps.Add("Nibble-by-Nibble XOR Breakdown (8 nibbles, 4 bits each):");
        for (int nibble = 0; nibble < 8; nibble++)
        {
            int lVal = Convert.ToInt32(lPrev.ToHexString().Substring(nibble, 1), 16);
            int fVal = Convert.ToInt32(feistelF.ToHexString().Substring(nibble, 1), 16);
            int rVal = lVal ^ fVal;

            string lBin = Convert.ToString(lVal, 2).PadLeft(4, '0');
            string fBin = Convert.ToString(fVal, 2).PadLeft(4, '0');
            string rBin = Convert.ToString(rVal, 2).PadLeft(4, '0');

            steps.Add($"  Nibble {nibble + 1}: L[{nibble}]={lVal:X} ({lBin}) ^ f[{nibble}]={fVal:X} ({fBin}) => R_{roundK}[{nibble}]={rVal:X} ({rBin})");
        }
        steps.Add(string.Empty);

        // Step 5: Final conclusion
        steps.Add($"[FINAL RESULT FOR TASK 2.8]");
        steps.Add($"  Calculated R_{roundK}:");
        steps.Add($"    Hexadecimal: 0x{rCurrent.ToHexString()}");
        steps.Add($"    Binary:      {rCurrent.ToSpacedBinaryString(4)}");
        steps.Add($"    Decimal:     {rCurrent.ToUInt32()}");
        steps.Add($"  In DES Feistel iteration, the block entering round {roundK + 1} (or final swap) is:");
        steps.Add($"    (L_{roundK}, R_{roundK}) = (R_{roundK - 1}, 0x{rCurrent.ToHexString()})");

        return new Task28Result(
            roundK,
            lPrev,
            sboxOutput,
            feistelF,
            rCurrent,
            steps,
            pTableAscii,
            xorAlignmentAscii
        );
    }
}

