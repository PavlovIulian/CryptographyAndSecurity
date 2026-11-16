# Laboratory Work Nr. 4: Block Ciphers
## The Data Encryption Standard (DES) Algorithm & Variant 2.8 Implementation

**Course:** Cryptography and Information Security  
**Institution:** Technical University of Moldova (UTM)  
**Faculty:** Computers, Informatics and Microelectronics (FCIM)  
**Department:** Software and Automation Engineering (DISA)  
**Student:** Iulian Pavlov, Group FAF-241  
**Evaluator:** Maia Zaica, University Assistant  
**Year:** 2026  

---

## 1. Objectives

1. Study the theoretical foundations of symmetric block ciphers, the Feistel network paradigm, and Claude Shannon's foundational criteria of **Confusion** and **Diffusion**.
2. Analyze in full mathematical and algorithmic depth the complete **Data Encryption Standard (DES)** algorithm according to FIPS PUB 46-3:
   - Initial Permutation ($IP$) and Inverse Initial Permutation ($IP^{-1}$).
   - The 16-round subkey derivation schedule ($PC\text{-}1$, circular left shifts, and $PC\text{-}2$).
   - The Feistel round function $f(R_{n-1}, K_n)$ comprising expansion permutation $E$, subkey XOR addition, non-linear S-box substitution ($S_1 \dots S_8$), and P-box permutation $P$.
   - The Feistel state transition and decryption symmetry via reversed subkeys.
3. Design and implement a modular, clean solution in **C# .NET 10.0** specifically implementing **Variant 2.8**:
   $$\text{Calculate } R_k \text{ for round } k \text{ given } L_{k-1} \text{ and the 32-bit S-box output } S = S_1(B_1)\dots S_8(B_8).$$
4. Deconstruct and display all intermediate states and reference tables:
   - Display the standard $8 \times 4$ P-box permutation table in ASCII format.
   - Trace each bit mapped through table $P$: $f = P(S)$.
   - Detail the bitwise and nibble-by-nibble XOR addition: $R_k = L_{k-1} \oplus f$.
   - Provide dual input modes: interactive user input (hexadecimal or binary) and cryptographically strong random generation.
5. Provide full architectural context to answer all oral questions during the laboratory defense:
   - Educational **Full Round Simulator** displaying the origin of $L_{k-1}, R_{k-1}, K_k, E(R_{k-1})$, and the S-box outputs.
   - Complete 16-round DES encryption and decryption engine verified against the official FIPS PUB 46-3 / J. Orlin Grabbe test vectors.

---

## 2. Theoretical Background: Block Ciphers and DES

### 2.1 Block Ciphers vs. Stream Ciphers
- **Stream Ciphers:** Encrypt continuous data streams bit-by-bit or byte-by-byte using a pseudo-random keystream generator (e.g., ChaCha20, RC4).
- **Block Ciphers:** Partition plaintext into fixed-size contiguous blocks of $b$ bits (for DES, $b = 64$) and encrypt each block under the control of a secret key $K$ of length $k$ bits (for DES, $k = 56$ effective bits).

### 2.2 Shannon's Fundamental Principles
- **Confusion:** Masks the mathematical and statistical relationship between the ciphertext and key bits. In DES, confusion is achieved via the **8 non-linear S-boxes**.
- **Diffusion:** Spreads the statistical influence of each individual plaintext bit over many ciphertext bits. In DES, diffusion is provided by **bit permutations** (Expansion table $E$ and Permutation table $P$).
- **Strict Avalanche Criterion (SAC):** If a single bit in the plaintext or key is complemented, each bit of the resulting ciphertext should change with probability $p \approx 0.5$.

### 2.3 The Feistel Cipher Network
A Feistel network splits an input block into two 32-bit halves $(L_{n-1}, R_{n-1})$ and iteratively computes:
$$L_n = R_{n-1}$$
$$R_n = L_{n-1} \oplus f(R_{n-1}, K_n)$$

#### Inherent Reversibility Property
The round function $f$ does not need to be invertible. Decryption uses the exact same function with subkeys in reverse order ($K_{16}, K_{15}, \dots, K_1$):
$$R_{n-1} = L_n$$
$$L_{n-1} = R_n \oplus f(R_{n-1}, K_n) = (L_{n-1} \oplus f) \oplus f = L_{n-1}$$
because bitwise XOR is an involution ($x \oplus x = 0$).

### 2.4 Overall Flow of DES (64-bit Block, 16 Rounds)
1. **Initial Permutation ($IP$):** Transposes the 64-bit plaintext $M \to (L_0, R_0)$.
2. **16 Feistel Rounds:** Evaluates $L_n = R_{n-1}$ and $R_n = L_{n-1} \oplus f(R_{n-1}, K_n)$.
3. **Pre-Output Swap:** After round 16, halves are swapped: $R_{16} \parallel L_{16}$.
4. **Final Permutation ($IP^{-1}$):** Inverse transposition: $C = IP^{-1}(R_{16} \parallel L_{16})$.

### 2.5 Key Schedule (64-bit Key $\to$ 16 Subkeys of 48 Bits)
1. **PC-1 (Permuted Choice 1):** Drops 8 parity bits (bits 8, 16, 24, 32, 40, 48, 56, 64), yielding 56 bits split into two 28-bit halves: $C_0$ and $D_0$.
2. **Left Shifts:** Each half is circularly shifted left by $s_n$ bits per round:
   - Rounds 1, 2, 9, 16: shift by 1 bit.
   - Rounds 3–8, 10–15: shift by 2 bits.
   - Total shifts = $4 \times 1 + 12 \times 2 = 28$ bits (returns to $C_0, D_0$).
3. **PC-2 (Permuted Choice 2):** Compresses concatenated $C_n \parallel D_n$ (56 bits) into 48-bit subkey $K_n$.

### 2.6 The Feistel Round Function $f(R_{n-1}, K_n)$
1. **Expansion $E$ ($32 \to 48$ bits):** Duplicates 16 outer bits.
2. **Subkey XOR ($48 \text{ bits}$):** $A = E(R_{n-1}) \oplus K_n$.
3. **S-Box Substitution ($48 \to 32$ bits):** 8 boxes ($S_1 \dots S_8$). Each 6-bit chunk $B_j = b_1 b_2 b_3 b_4 b_5 b_6$:
   - Row: $r = (b_1 b_6)_2 \in \{0, 1, 2, 3\}$.
   - Column: $c = (b_2 b_3 b_4 b_5)_2 \in \{0, \dots, 15\}$.
   - Yields 4-bit nibble $S_j[r, c]$.
   - Concatenation gives 32-bit output: $S = S_1(B_1)\dots S_8(B_8)$.
4. **P-Box Permutation $P$ ($32 \to 32$ bits):** $f(R_{n-1}, K_n) = P(S)$.

---

## 3. Mathematical and Algorithmic Model for Variant 2.8

### 3.1 Variant 2.8 Formulation
$$\text{Given: } \text{Round } k \in [1, 16], \quad L_{k-1} \in \{0, 1\}^{32}, \quad S = S_1(B_1)\dots S_8(B_8) \in \{0, 1\}^{32}$$
$$\text{Compute: } R_k = L_{k-1} \oplus f(R_{k-1}, K_k) = L_{k-1} \oplus P(S)$$

### 3.2 The 32-Bit Permutation Table $P$
The official 1-indexed permutation table $P$ is structured as follows:

```
+-----+---------------------------+
| Row |   P-Box Permutation (P)   |
+-----+---------------------------+
|  1  |  16    7   20   21        |
|  2  |  29   12   28   17        |
|  3  |   1   15   23   26        |
|  4  |   5   18   31   10        |
|  5  |   2    8   24   14        |
|  6  |  32   27    3    9        |
|  7  |  19   13   30    6        |
|  8  |  22   11    4   25        |
+-----+---------------------------+
```

### 3.3 Diffusion Analysis of Table $P$
| S-Box | Input Bit Range | Destination in Output $f = P(S)$ |
|:---:|:---:|:---|
| **$S_1$** | Bits 1 .. 4 | Out 9 ($b_1$), Out 17 ($b_2$), Out 23 ($b_3$), Out 31 ($b_4$) |
| **$S_2$** | Bits 5 .. 8 | Out 13 ($b_5$), Out 28 ($b_6$), Out 2 ($b_7$), Out 18 ($b_8$) |
| **$S_3$** | Bits 9 .. 12 | Out 24 ($b_9$), Out 16 ($b_{10}$), Out 30 ($b_{11}$), Out 6 ($b_{12}$) |
| **$S_4$** | Bits 13 .. 16 | Out 26 ($b_{13}$), Out 20 ($b_{14}$), Out 10 ($b_{15}$), Out 1 ($b_{16}$) |
| **$S_5$** | Bits 17 .. 20 | Out 8 ($b_{17}$), Out 14 ($b_{18}$), Out 25 ($b_{19}$), Out 3 ($b_{20}$) |
| **$S_6$** | Bits 21 .. 24 | Out 4 ($b_{21}$), Out 29 ($b_{22}$), Out 11 ($b_{23}$), Out 19 ($b_{24}$) |
| **$S_7$** | Bits 25 .. 28 | Out 32 ($b_{25}$), Out 12 ($b_{26}$), Out 22 ($b_{27}$), Out 7 ($b_{28}$) |
| **$S_8$** | Bits 29 .. 32 | Out 5 ($b_{29}$), Out 27 ($b_{30}$), Out 15 ($b_{31}$), Out 21 ($b_{32}$) |

**Cryptographic Significance:**
- The 4 bits from each S-box are routed to 4 **different** S-boxes in the subsequent round.
- No S-box feeds back into itself in the next round, preventing localization and ensuring the avalanche effect spreads rapidly across the entire 64-bit state within 3 rounds.

---

## 4. Project Architecture (C# .NET 10.0)

Adhering to the **Single Responsibility Principle (SRP)**:

```
lab4/
├── BitBlock.cs               <- Immutable bit-vector domain model (32/48/64 bits)
├── DesTables.cs              <- FIPS PUB 46-3 standard tables (P, IP, E, S-boxes, PC)
├── PBoxPermutation.cs        <- 32-bit P-box permutation engine and diffusion tracer
├── RoundFeistelCalculator.cs <- Core engine implementing Variant 2.8
├── DesCipher.cs              <- Full DES engine (Key schedule, rounds, Enc/Dec)
├── Logger.cs                 <- User input validation, hex/binary parsing, formatting
├── Program.cs                <- CLI menu and automated verification test runner
├── report.tex                <- Full academic LaTeX report matching UTM FCIM standards
└── Report.md                 <- Markdown report
```

### Class Responsibilities
1. **`BitBlock`**: Immutable representation of bit sequences. Provides 1-based indexing (`GetBit1Based`), binary string formatting, hex conversion, permutation through arbitrary tables, XOR operator overloading (`^`), splitting, and circular shifts.
2. **`DesTables`**: Contains all static DES constant tables ($P, IP, IP^{-1}, E, PC1, PC2, S_1 \dots S_8, \text{SHIFTS}$) and ASCII table rendering.
3. **`PBoxPermutation`**: Executes the 32-bit permutation $f = P(S)$, logs individual bit movements, and computes diffusion metrics.
4. **`RoundFeistelCalculator`**: Implements Variant 2.8, coordinates the P-box permutation and XOR addition, and generates aligned tabular logs.
5. **`DesCipher`**: Full educational and production-grade DES implementation supporting 16-round key schedule derivation, single-round step simulation, and full 64-bit block encryption/decryption.
6. **`Logger`**: Input reading and validation (validating round numbers 1–16, hex strings, binary strings), displaying actionable suggestions upon invalid inputs.
7. **`Program`**: CLI entry point with interactive menu, command-line flags, and automated test suite.

---

## 5. Step-by-Step Numerical Walkthrough: Standard Grabbe Benchmark

Using the standard benchmark from J. Orlin Grabbe / FIPS PUB 46-3:
- **Plaintext $M$:** `0123456789ABCDEF`
- **Master Key $K$:** `133457799BBCDFF1`
- **Round $k = 1$:**
  - $L_0$ after Initial Permutation ($IP$): `CC00CCFF` (`1100 1100 0000 0000 1100 1100 1111 1111`)
  - S-Box Output $S$ in Round 1: `5C82B597` (`0101 1100 1000 0010 1011 0101 1001 0111`)

### Step 1: 32-Bit Permutation $f = P(S)$
Tracing bits through table $P$:
- Output Bit 1 <- Input Bit 16 (from $S_4$, bit 4) = 0
- Output Bit 2 <- Input Bit 7 (from $S_2$, bit 3) = 0
- Output Bit 3 <- Input Bit 20 (from $S_5$, bit 4) = 1
- Output Bit 4 <- Input Bit 21 (from $S_6$, bit 1) = 0  $\implies \mathbf{0010_2 = 0x2}$
- Output Bit 5 <- Input Bit 29 (from $S_8$, bit 1) = 0
- Output Bit 6 <- Input Bit 12 (from $S_3$, bit 4) = 0
- Output Bit 7 <- Input Bit 28 (from $S_7$, bit 4) = 1
- Output Bit 8 <- Input Bit 17 (from $S_5$, bit 1) = 1  $\implies \mathbf{0011_2 = 0x3}$
- Output Bit 9 <- Input Bit 1 (from $S_1$, bit 1) = 0
- Output Bit 10 <- Input Bit 15 (from $S_4$, bit 3) = 1
- Output Bit 11 <- Input Bit 23 (from $S_6$, bit 3) = 0
- Output Bit 12 <- Input Bit 26 (from $S_7$, bit 2) = 0 $\implies \mathbf{0100_2 = 0x4}$
- Output Bit 13 <- Input Bit 5 (from $S_2$, bit 1) = 1
- Output Bit 14 <- Input Bit 18 (from $S_5$, bit 2) = 0
- Output Bit 15 <- Input Bit 31 (from $S_8$, bit 3) = 1
- Output Bit 16 <- Input Bit 10 (from $S_3$, bit 2) = 0 $\implies \mathbf{1010_2 = 0xA}$
- Output Bit 17 <- Input Bit 2 (from $S_1$, bit 2) = 1
- Output Bit 18 <- Input Bit 8 (from $S_2$, bit 4) = 0
- Output Bit 19 <- Input Bit 24 (from $S_6$, bit 4) = 1
- Output Bit 20 <- Input Bit 14 (from $S_4$, bit 2) = 0 $\implies \mathbf{1010_2 = 0xA}$
- Output Bit 21 <- Input Bit 32 (from $S_8$, bit 4) = 1
- Output Bit 22 <- Input Bit 27 (from $S_7$, bit 3) = 0
- Output Bit 23 <- Input Bit 3 (from $S_1$, bit 3) = 0
- Output Bit 24 <- Input Bit 9 (from $S_3$, bit 1) = 1  $\implies \mathbf{1001_2 = 0x9}$
- Output Bit 25 <- Input Bit 19 (from $S_5$, bit 3) = 1
- Output Bit 26 <- Input Bit 13 (from $S_4$, bit 1) = 0
- Output Bit 27 <- Input Bit 30 (from $S_8$, bit 2) = 1
- Output Bit 28 <- Input Bit 6 (from $S_2$, bit 2) = 1  $\implies \mathbf{1011_2 = 0xB}$
- Output Bit 29 <- Input Bit 22 (from $S_6$, bit 2) = 1
- Output Bit 30 <- Input Bit 11 (from $S_3$, bit 3) = 0
- Output Bit 31 <- Input Bit 4 (from $S_1$, bit 4) = 1
- Output Bit 32 <- Input Bit 25 (from $S_7$, bit 1) = 1 $\implies \mathbf{1011_2 = 0xB}$

$$\mathbf{f = P(S) = 0x234AA9BB} \quad (0010\ 0011\ 0100\ 1010\ 1010\ 1001\ 1011\ 1011_2)$$

### Step 2: Bitwise XOR Addition $R_1 = L_0 \oplus f$
```
+-----------------------------------------------------------------------------+
| Bitwise XOR Alignment for Round k = 1                                       |
+-----------------------------------------------------------------------------+
| L_0  (Binary) : 1100 1100 0000 0000 1100 1100 1111 1111  (0xCC00CCFF)       |
| f     (Binary) : 0010 0011 0100 1010 1010 1001 1011 1011  (0x234AA9BB)       |
|                  ------------------------------------------------           |
| R_1  (Binary) : 1110 1111 0100 1010 0110 0101 0100 0100  (0xEF4A6544)       |
+-----------------------------------------------------------------------------+
```

Nibble-by-nibble breakdown:
- Nibble 1: `C` ($1100_2$) $\oplus$ `2` ($0010_2$) = `E` ($1110_2$)
- Nibble 2: `C` ($1100_2$) $\oplus$ `3` ($0011_2$) = `F` ($1111_2$)
- Nibble 3: `0` ($0000_2$) $\oplus$ `4` ($0100_2$) = `4` ($0100_2$)
- Nibble 4: `0` ($0000_2$) $\oplus$ `A` ($1010_2$) = `A` ($1010_2$)
- Nibble 5: `C` ($1100_2$) $\oplus$ `A` ($1010_2$) = `6` ($0110_2$)
- Nibble 6: `C` ($1100_2$) $\oplus$ `9` ($1001_2$) = `5` ($0101_2$)
- Nibble 7: `F` ($1111_2$) $\oplus$ `B` ($1011_2$) = `4` ($0100_2$)
- Nibble 8: `F` ($1111_2$) $\oplus$ `B` ($1011_2$) = `4` ($0100_2$)

$$\mathbf{R_1 = 0xEF4A6544}$$

---

## 6. Execution Guide

To build and run the application:

```bash
cd "lab4"
export PATH=/home/sunflower/.dotnet:$PATH
export DOTNET_ROOT=/home/sunflower/.dotnet
export XDG_RUNTIME_DIR=/tmp
export TMPDIR=/tmp
```

### 1. Build Project
```bash
dotnet build
```

### 2. Interactive CLI Menu
```bash
dotnet run
```
Menu options:
1. `Calculate R_k (Manual input)` (Enter custom values, or press Enter for benchmark defaults)
2. `Calculate R_k (Random input)`
3. `Full DES round simulation`
4. `Run automated verification tests`
5. `Exit`

### 3. Direct CLI Shortcuts
- Manual mode: `dotnet run -- 1`
- Random mode: `dotnet run -- 2`
- Full DES round simulation: `dotnet run -- 3`
- Automated test suite: `dotnet run -- test`

---

## 7. Verification Test Suite Results

```text
=================================================================
  AUTOMATED CRYPTOGRAPHIC VERIFICATION TEST SUITE
=================================================================
[TEST 1] Task 2.8 Official Grabbe / FIPS-46 Round 1 Calculation
  L0:          0xCC00CCFF
  S-Box Out:   0x5C82B597
  Computed f:  0x234AA9BB  (Expected: 0x234AA9BB) -> OK
  Computed R1: 0xEF4A6544  (Expected: 0xEF4A6544) -> OK
  Status:      PASS

[TEST 2] P-Box Permutation Table Mathematical Structure
  Table Length: 32 elements
  Contains exactly 1..32 with no duplicates: True
  Status:       PASS

[TEST 3] Bitwise XOR Involution Property: (A ^ B) ^ B == A
  Block A:        0xCA2CA4FA
  Block B:        0x889CB46C
  (A ^ B) ^ B:    0xCA2CA4FA
  Status:         PASS

[TEST 4] Key Schedule Subkey Generation (FIPS-46 Standard Key)
  Subkeys Count: 16 subkeys derived
  K1  Verification: PASS
  K16 Verification: PASS
  Status:           PASS

[TEST 5] Full 16-Round DES Encryption & Decryption Benchmark
  Plaintext:         0x0123456789ABCDEF
  Expected Cipher:   0x85E813540F0AB405
  Actual Cipher:     0x85E813540F0AB405 -> OK
  Decrypted Plain:   0x0123456789ABCDEF -> OK
  Status:            PASS

-----------------------------------------------------------------
TEST SUMMARY: 5 / 5 Tests Passed (100% SUCCESS)
-----------------------------------------------------------------
```

---

## 8. Oral Defense Preparation: Key Algorithm Questions

| Question | Mathematical & Algorithmic Answer |
|:---|:---|
| **What is the mathematical role of Task 2.8 in DES?** | It completes the Feistel round $k$. Given $L_{k-1}$ and the S-box substitution output $S$, it computes the Feistel function $f = P(S)$ via the 32-bit permutation table $P$ and calculates the new right half $R_k = L_{k-1} \oplus f$. |
| **Why is the P-box permutation essential if S-boxes already provide confusion?** | S-boxes operate on isolated 6-bit chunks ($6 \to 4$). Without the P-box, bits would remain localized. The P-box distributes the 4 bits of each S-box to 4 different S-boxes in the next round, creating rapid **diffusion** (avalanche effect). |
| **Why doesn't the Feistel round function $f$ need to be invertible?** | Because of the XOR involution property: $(A \oplus B) \oplus B = A$. During decryption, XORing the received $R_n$ with $f(L_n, K_n)$ cancels out the $f$ term, cleanly restoring $L_{n-1}$. |
| **How many total shifts occur in the DES key schedule?** | 28 shifts in each register ($C$ and $D$). $4 \times 1 + 12 \times 2 = 28$ bits. Because each register has 28 bits, after 16 rounds both registers return exactly to their initial values $C_0$ and $D_0$. |
| **Why is DES considered insecure today?** | The 56-bit effective key length is too short ($2^{56} \approx 7.2 \times 10^{16}$ keys). Modern GPU clusters or FPGAs can brute-force the keyspace in hours or minutes. It has been replaced by AES (128/192/256-bit keys). |

---

## 9. Conclusions

- The Data Encryption Standard (DES) embodies the fundamental cryptographic principles of Feistel networks, Confusion, and Diffusion.
- **Variant 2.8** focuses directly on the P-box permutation and the final Feistel XOR state update: $R_k = L_{k-1} \oplus P(S)$.
- The clean C# .NET 10.0 implementation cleanly separates data structures, tables, permutation logic, and user interfaces, passing all standard FIPS PUB 46-3 verification benchmarks with 100% precision.

