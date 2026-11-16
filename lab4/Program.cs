namespace Lab4;

using System;
using System.Linq;

public static class Program
{
    public static void Main(string[] args)
    {
        if (args.Length > 0)
        {
            switch (args[0].ToLowerInvariant())
            {
                case "1":
                case "manual":
                    RunTask28Manual();
                    return;
                case "2":
                case "random":
                    RunTask28Random();
                    return;
                case "3":
                case "round":
                case "sim":
                    RunFullRoundSimulation();
                    return;
                case "4":
                case "test":
                case "tests":
                    RunAutomatedTests();
                    return;
            }
        }

        while (true)
        {
            Console.WriteLine("\n1. Calculate R_k (Manual input)");
            Console.WriteLine("2. Calculate R_k (Random input)");
            Console.WriteLine("3. Full DES round simulation");
            Console.WriteLine("4. Run automated verification tests");
            Console.WriteLine("5. Exit");
            Console.Write("Enter your choice (1-5): ");

            string? choice = Console.ReadLine()?.Trim();
            switch (choice)
            {
                case "1":
                    RunTask28Manual();
                    break;
                case "2":
                    RunTask28Random();
                    break;
                case "3":
                    RunFullRoundSimulation();
                    break;
                case "4":
                    RunAutomatedTests();
                    break;
                case "5":
                    Console.WriteLine("Goodbye!");
                    return;
                default:
                    Console.WriteLine("[Error] Invalid choice. Please select between 1 and 5.");
                    break;
            }
        }
    }

    /// <summary>
    /// Task 2.8 with user-provided parameters.
    /// </summary>
    public static void RunTask28Manual()
    {
        Console.WriteLine("\n--- Task 2.8: Calculate R_k = L_{k-1} ^ P(S) ---");
        Console.WriteLine("[Tip] Press Enter to accept default benchmark values.\n");

        int roundK = Logger.ReadRoundNumber("Enter round number k (1-16, default 1): ", defaultValue: 1);
        BitBlock lPrev = Logger.Read32BitBlock(
            $"Enter L_{roundK - 1} (8 hex chars or 32 binary bits, default 'CC00CCFF'): ",
            $"L_{roundK - 1}",
            defaultHex: "CC00CCFF"
        );
        BitBlock sboxOut = Logger.Read32BitBlock(
            "Enter S-Box Output S (8 hex chars or 32 binary bits, default '5C82B597'): ",
            "S-Box Output S",
            defaultHex: "5C82B597"
        );

        ExecuteAndDisplayTask28(roundK, lPrev, sboxOut);
    }

    /// <summary>
    /// Task 2.8 with cryptographically randomized parameters.
    /// </summary>
    public static void RunTask28Random()
    {
        Console.WriteLine("\n--- Task 2.8: Random Input Generation ---");

        int roundK = System.Security.Cryptography.RandomNumberGenerator.GetInt32(1, 17);
        BitBlock lPrev = BitBlock.Random(32);
        BitBlock sboxOut = BitBlock.Random(32);

        Console.WriteLine($"Generated Random Round k:   {roundK}");
        Console.WriteLine($"Generated Random L_{roundK - 1}:   0x{lPrev.ToHexString()} ({lPrev.ToSpacedBinaryString(4)})");
        Console.WriteLine($"Generated Random S-Box S: 0x{sboxOut.ToHexString()} ({sboxOut.ToSpacedBinaryString(4)})\n");

        ExecuteAndDisplayTask28(roundK, lPrev, sboxOut);
    }

    /// <summary>
    /// Task 2.8 using the official standard test vector from J. Orlin Grabbe / FIPS-46 (Round 1).
    /// </summary>
    public static void RunTask28Benchmark()
    {
        Logger.PrintHeader("TASK 2.8: STANDARD GRABBE / FIPS-46 BENCHMARK (ROUND 1)");
        Console.WriteLine("Reference: Plaintext M = 0123456789ABCDEF, Key K = 133457799BBCDFF1\n");

        int roundK = 1;
        // From Grabbe page 4: L0 after IP is 1100 1100 0000 0000 1100 1100 1111 1111 (0xCC00CCFF)
        BitBlock lPrev = BitBlock.FromHexString("CC00CCFF", 32);
        // From Grabbe page 9: S-box output for Round 1 is 0101 1100 1000 0010 1011 0101 1001 0111 (0x5C82B597)
        BitBlock sboxOut = BitBlock.FromHexString("5C82B597", 32);

        ExecuteAndDisplayTask28(roundK, lPrev, sboxOut);
    }

    private static void ExecuteAndDisplayTask28(int roundK, BitBlock lPrev, BitBlock sboxOut)
    {
        Console.WriteLine("\n--- Starting Detailed Step-by-Step Calculation ---");
        var result = RoundFeistelCalculator.ComputeR(roundK, lPrev, sboxOut);

        foreach (var step in result.Steps)
        {
            Console.WriteLine(step);
        }

        Console.WriteLine("\n" + new string('=', 65));
        Console.WriteLine($"RESULT: R_{roundK} = 0x{result.R_Current.ToHexString()}");
        Console.WriteLine(new string('=', 65) + "\n");
    }

    /// <summary>
    /// Simulates a complete DES round to show where L_{k-1} and S(B) come from in the algorithm.
    /// </summary>
    public static void RunFullRoundSimulation()
    {
        Console.WriteLine("\n--- Full DES Round Simulation ---");
        Console.WriteLine("[Tip] Press Enter to accept default benchmark values.\n");

        int roundK = Logger.ReadRoundNumber("Enter round number k to simulate (1-16, default 1): ", defaultValue: 1);
        BitBlock plaintext = Logger.Read64BitBlock(
            "Enter 64-bit Plaintext (16 hex chars, default '0123456789ABCDEF'): ", 
            "Plaintext", 
            defaultHex: "0123456789ABCDEF"
        );
        BitBlock masterKey = Logger.Read64BitBlock(
            "Enter 64-bit Master Key (16 hex chars, default '133457799BBCDFF1'): ", 
            "Key", 
            defaultHex: "133457799BBCDFF1"
        );

        var cipher = new DesCipher(masterKey);
        BitBlock subkey = cipher.RoundKeys[roundK - 1];

        // Perform IP on plaintext to get L0, R0
        BitBlock ip = plaintext.Permute(DesTables.IP);
        var (l, r) = ip.Split();

        // Advance to round k - 1 if k > 1
        for (int rIdx = 1; rIdx < roundK; rIdx++)
        {
            var (fR, _, _, _) = DesCipher.ComputeFeistelFunction(r, cipher.RoundKeys[rIdx - 1]);
            BitBlock nextR = l ^ fR;
            BitBlock nextL = r;
            l = nextL;
            r = nextR;
        }

        DesCipher.SimulateRound(roundK, l, r, subkey);
    }

    /// <summary>
    /// Runs full 16-round DES encryption and decryption.
    /// </summary>
    public static void RunFullDesEncryption()
    {
        Logger.PrintHeader("FULL 16-ROUND DES ENCRYPTION & DECRYPTION");

        Console.WriteLine("Choose parameter preset:");
        Console.WriteLine("  1. Standard Grabbe / FIPS-46 Test Vector (Plaintext=0123456789ABCDEF, Key=133457799BBCDFF1)");
        Console.WriteLine("  2. Custom Hexadecimal Plaintext & Key");
        int preset = Logger.ReadOption(1, 2);

        BitBlock plain;
        BitBlock key;

        if (preset == 1)
        {
            plain = BitBlock.FromHexString("0123456789ABCDEF", 64);
            key = BitBlock.FromHexString("133457799BBCDFF1", 64);
        }
        else
        {
            plain = Logger.Read64BitBlock("Enter 64-bit plaintext (16 hex characters): ", "Plaintext");
            key = Logger.Read64BitBlock("Enter 64-bit key (16 hex characters): ", "Key");
        }

        var cipher = new DesCipher(key);

        Console.WriteLine("\n--- ENCRYPTION TRACE (16 ROUNDS) ---");
        BitBlock cipherBlock = cipher.EncryptBlock(plain, out var encLogs);
        foreach (var log in encLogs)
        {
            Console.WriteLine($"  {log}");
        }

        Console.WriteLine("\n" + new string('=', 65));
        Console.WriteLine($"Plaintext:   0x{plain.ToHexString()}");
        Console.WriteLine($"Key:         0x{key.ToHexString()}");
        Console.WriteLine($"Ciphertext:  0x{cipherBlock.ToHexString()}");
        Console.WriteLine(new string('=', 65));

        Console.WriteLine("\n--- DECRYPTION TRACE (REVERSED SUBKEYS) ---");
        BitBlock decrypted = cipher.DecryptBlock(cipherBlock, out var decLogs);
        foreach (var log in decLogs)
        {
            Console.WriteLine($"  {log}");
        }

        Console.WriteLine($"\nDecrypted Plaintext: 0x{decrypted.ToHexString()}");
        Console.WriteLine($"Verification Status: {(plain == decrypted ? "SUCCESS (Exact Match!)" : "FAILED")}\n");
    }

    /// <summary>
    /// Automated test suite verifying Task 2.8, P-box, S-boxes, Key schedule, and full DES.
    /// </summary>
    public static void RunAutomatedTests()
    {
        Logger.PrintHeader("AUTOMATED CRYPTOGRAPHIC VERIFICATION TEST SUITE");

        int totalTests = 0;
        int passedTests = 0;

        // TEST 1: Task 2.8 Official Test Vector
        totalTests++;
        Console.WriteLine("[TEST 1] Task 2.8 Official Grabbe / FIPS-46 Round 1 Calculation");
        int round1 = 1;
        var l0 = BitBlock.FromHexString("CC00CCFF", 32);
        var sOut1 = BitBlock.FromHexString("5C82B597", 32);
        var expectedF1 = BitBlock.FromHexString("234AA9BB", 32);
        var expectedR1 = BitBlock.FromHexString("EF4A6544", 32);

        var taskResult1 = RoundFeistelCalculator.ComputeR(round1, l0, sOut1);
        bool test1FPass = taskResult1.FeistelF == expectedF1;
        bool test1RPass = taskResult1.R_Current == expectedR1;
        bool test1Pass = test1FPass && test1RPass;

        Console.WriteLine($"  L0:          0x{l0.ToHexString()}");
        Console.WriteLine($"  S-Box Out:   0x{sOut1.ToHexString()}");
        Console.WriteLine($"  Computed f:  0x{taskResult1.FeistelF.ToHexString()}  (Expected: 0x{expectedF1.ToHexString()}) -> {(test1FPass ? "OK" : "MISMATCH")}");
        Console.WriteLine($"  Computed R1: 0x{taskResult1.R_Current.ToHexString()}  (Expected: 0x{expectedR1.ToHexString()}) -> {(test1RPass ? "OK" : "MISMATCH")}");
        Console.WriteLine($"  Status:      {(test1Pass ? "PASS" : "FAIL")}\n");
        if (test1Pass) passedTests++;

        // TEST 2: P-Box Bijection & Range Verification
        totalTests++;
        Console.WriteLine("[TEST 2] P-Box Permutation Table Mathematical Structure");
        var sortedP = DesTables.P.OrderBy(x => x).ToArray();
        bool pIsBijection = sortedP.Length == 32 && sortedP.Select((val, idx) => val == idx + 1).All(b => b);
        Console.WriteLine($"  Table Length: {DesTables.P.Length} elements");
        Console.WriteLine($"  Contains exactly 1..32 with no duplicates: {pIsBijection}");
        Console.WriteLine($"  Status:       {(pIsBijection ? "PASS" : "FAIL")}\n");
        if (pIsBijection) passedTests++;

        // TEST 3: Bitwise XOR Involution Property
        totalTests++;
        Console.WriteLine("[TEST 3] Bitwise XOR Involution Property: (A ^ B) ^ B == A");
        var blockA = BitBlock.Random(32);
        var blockB = BitBlock.Random(32);
        var xor1 = blockA ^ blockB;
        var xor2 = xor1 ^ blockB;
        bool xorPass = xor2 == blockA;
        Console.WriteLine($"  Block A:        0x{blockA.ToHexString()}");
        Console.WriteLine($"  Block B:        0x{blockB.ToHexString()}");
        Console.WriteLine($"  (A ^ B) ^ B:    0x{xor2.ToHexString()}");
        Console.WriteLine($"  Status:         {(xorPass ? "PASS" : "FAIL")}\n");
        if (xorPass) passedTests++;

        // TEST 4: Key Schedule Subkey Generation Verification
        totalTests++;
        Console.WriteLine("[TEST 4] Key Schedule Subkey Generation (FIPS-46 Standard Key)");
        var testKey = BitBlock.FromHexString("133457799BBCDFF1", 64);
        var subkeys = DesCipher.GenerateKeySchedule(testKey);
        // Grabbe Page 3: K1 binary = 000110 110000 001011 101111 111111 000111 000001 110010
        // Grabbe Page 3: K16 binary = 110010 110011 110110 001011 000011 100001 011111 110101
        var expectedK1Bin = "000110110000001011101111111111000111000001110010";
        var expectedK16Bin = "110010110011110110001011000011100001011111110101";
        bool k1Match = subkeys[0].ToBinaryString() == expectedK1Bin;
        bool k16Match = subkeys[15].ToBinaryString() == expectedK16Bin;
        bool keySchedulePass = k1Match && k16Match && subkeys.Length == 16;
        Console.WriteLine($"  Subkeys Count: 16 subkeys derived");
        Console.WriteLine($"  K1  Verification: {(k1Match ? "PASS" : "FAIL")}");
        Console.WriteLine($"  K16 Verification: {(k16Match ? "PASS" : "FAIL")}");
        Console.WriteLine($"  Status:           {(keySchedulePass ? "PASS" : "FAIL")}\n");
        if (keySchedulePass) passedTests++;

        // TEST 5: Full 16-Round DES Encryption and Decryption Standard Benchmark
        totalTests++;
        Console.WriteLine("[TEST 5] Full 16-Round DES Encryption & Decryption Benchmark");
        var plain = BitBlock.FromHexString("0123456789ABCDEF", 64);
        var des = new DesCipher(testKey);
        var cipher = des.EncryptBlock(plain, out _);
        var decrypted = des.DecryptBlock(cipher, out _);

        var expectedCipher = BitBlock.FromHexString("85E813540F0AB405", 64);
        bool encMatch = cipher == expectedCipher;
        bool decMatch = decrypted == plain;
        bool desPass = encMatch && decMatch;

        Console.WriteLine($"  Plaintext:         0x{plain.ToHexString()}");
        Console.WriteLine($"  Expected Cipher:   0x{expectedCipher.ToHexString()}");
        Console.WriteLine($"  Actual Cipher:     0x{cipher.ToHexString()} -> {(encMatch ? "OK" : "FAIL")}");
        Console.WriteLine($"  Decrypted Plain:   0x{decrypted.ToHexString()} -> {(decMatch ? "OK" : "FAIL")}");
        Console.WriteLine($"  Status:            {(desPass ? "PASS" : "FAIL")}\n");
        if (desPass) passedTests++;

        Logger.PrintDivider();
        Console.WriteLine($"TEST SUMMARY: {passedTests} / {totalTests} Tests Passed ({(passedTests == totalTests ? "100% SUCCESS" : "SOME FAILED")})");
        Logger.PrintDivider();
        Console.WriteLine();
    }
}
