# Laboratory Work Nr. 3: Polyalphabetic Ciphers
## The Playfair Cipher in Romanian with Clean Architecture

**Course:** Cryptography and Information Security  
**Institution:** Technical University of Moldova (UTM)  
**Faculty:** Computers, Informatics and Microelectronics (FCIM)  
**Department:** Software and Automation Engineering (DISA)  
**Student:** Iulian Pavlov, Group FAF-241  
**Evaluator:** Maia Zaica, University Assistant  
**Year:** 2026  

---

## 1. Objectives
1. Study the theoretical foundations of polyalphabetic and digraphic substitution cryptosystems and their ability to flatten monoalphabetic frequency distributions.
2. Implement the **Playfair Cipher (Task 3.1)** tailored specifically for Romanian text processing on a $6 \times 5 = 30$ matrix ($J \mapsto I$).
3. Refactor the codebase into a decoupled, clean system adhering strictly to the **Single Responsibility Principle (SRP)**:
   - `Digram`: immutable record struct for character pairs.
   - `PlayfairMatrix`: $6 \times 5$ grid layout, key placement, $O(1)$ coordinate lookup, and grid rendering.
   - `TextPreprocessor`: text sanitization, $J \mapsto I$ normalization, digram partitioning, duplicate-letter filler injection (`X`/`Z`), and padding.
   - `PlayfairCipher`: core cryptographic transformation engine implementing the 3 geometric rules (Same Row, Same Column, Rectangle) for encryption and decryption.
   - `Logger`: input validation and diagnostic feedback in English.
   - `Program`: interactive CLI and automated test suite.
4. Enforce laboratory requirements: minimum key length $|K| \ge 7$, Romanian character range validation (including diacritics `Ă, Â, Î, Ș, Ț`), automatic whitespace stripping, and uppercase normalization.

---

## 2. Mathematical and Geometric Model

### 2.1 Adapted Romanian Playfair Matrix ($6 \times 5$)
- **Alphabet ($N = 30$ letters, $J \mapsto I$):**
  `A, Ă, Â, B, C, D, E, F, G, H, I, Î, K, L, M, N, O, P, Q, R, S, Ș, T, Ț, U, V, W, X, Y, Z`
- **Matrix Dimensions:** $6 \text{ rows} \times 5 \text{ columns} = 30 \text{ cells}$.
- **Matrix Construction:** Unique letters of the secret key are inserted row-by-row, followed by remaining alphabet letters in alphabetical order.
- **Geometric Transformation Rules for Digram $(p_1, p_2)$ at $(r_1, c_1)$ and $(r_2, c_2)$:**
  1. *Same Row Rule ($r_1 = r_2$):* Circular right shift: $(c + 1) \bmod 5$. Decryption shifts left: $(c - 1 + 5) \bmod 5$.
  2. *Same Column Rule ($c_1 = c_2$):* Circular downward shift: $(r + 1) \bmod 6$. Decryption shifts upward: $(r - 1 + 6) \bmod 6$.
  3. *Rectangle Rule ($r_1 \neq r_2, c_1 \neq c_2$):* Column swap: $c_1' = c_2, c_2' = c_1$. This rule is symmetric and self-inverting.

---

## 3. Project Architecture (C# .NET 10.0)

```
lab3/
├── Digram.cs              <- Immutable record struct representing character pair (First, Second)
├── PlayfairMatrix.cs      <- 6x5 grid storage, key expansion, O(1) dictionary lookups, display
├── TextPreprocessor.cs    <- Text sanitization, J->I mapping, duplicate-letter splitting, padding
├── PlayfairCipher.cs      <- Core encryption and decryption engine applying geometric rules
├── Alphabet.cs            <- Romanian standard and Playfair alphabet definitions
├── Logger.cs              <- Input reader and validation with English diagnostics
├── Program.cs             <- Interactive console menu and automated test runner
├── report.tex             <- Full academic LaTeX report matching UTM FCIM standards
├── report.pdf             <- Compiled PDF document
└── Report.md              <- Markdown report
```

---

## 4. Verification and Results

### 4.1 Test 1: Standard Academic Verification
- **Key:** `SECURITATE` ($|K| = 10 \ge 7$)
- **Plaintext:** `UNIVERSITATEA TEHNICA A MOLDOVEI`
- **Generated Playfair Matrix ($6 \times 5$):**
```
    |   0   1   2   3   4 
----+---------------------
  0 |   S   E   C   U   R
  1 |   I   T   A   Ă   Â
  2 |   B   D   F   G   H
  3 |   Î   K   L   M   N
  4 |   O   P   Q   Ș   Ț
  5 |   V   W   X   Y   Z
```
- **Step-by-Step Digram Transformations:**
  - `(UN) -> [RM]` (Rectangle rule, swap columns)
  - `(IV) -> [BS]` (Same column rule, shift down)
  - `(ER) -> [CS]` (Same row rule, shift right)
  - `(SI) -> [IB]` (Same column rule, shift down)
  - `(TA) -> [AĂ]` (Same row rule, shift right)
  - `(TE) -> [DT]` (Same column rule, shift down)
  - `(AT) -> [ĂA]` (Same row rule, shift right)
  - `(EH) -> [RD]` (Rectangle rule, swap columns)
  - `(NI) -> [ÎÂ]` (Rectangle rule, swap columns)
  - `(CA) -> [AF]` (Same column rule, shift down)
  - `(AM) -> [ĂL]` (Rectangle rule, swap columns)
  - `(OL) -> [QÎ]` (Rectangle rule, swap columns)
  - `(DO) -> [BP]` (Rectangle rule, swap columns)
  - `(VE) -> [WS]` (Rectangle rule, swap columns)
  - `(IX) -> [AV]` (Rectangle rule, swap columns)
- **Obtained Ciphertext:** `RMBSCSIBAĂDTĂARDÎÂAFĂLQÎBPWSAV`
- **Decrypted Text:** `UNIVERSITATEATEHNICAAMOLDOVEIX` $\to$ manual space reinsertion: `UNIVERSITATEA TEHNICA A MOLDOVEI`.

### 4.2 Test 2: Double-Letter Separation and Padding
- **Plaintext:** `FREEDOM`
- **Key:** `SECURITATE`
- **Digrams Formed:** `(FR), (EX), (ED), (OM)` (consecutive letters `EE` split by filler `X`).
- **Ciphertext:** `HCCWTKȘÎ`.

### 4.3 Input Validation Demonstrations
```text
Enter the key (at least 7 letters): SHORT
[Error] Key length must be at least 7 characters (you entered 5).
Enter the key (at least 7 letters): KEY123!
[Error] Key contains invalid character '1'.
[Suggestion] Permitted range: letters of the Romanian alphabet ('A'-'Z', 'a'-'z', including Ă, Â, Î, Ș, Ț).
Enter the key (at least 7 letters): SECURITATE
Enter the plaintext to encrypt: INVALID#TEXT123
[Error] Character '#' is not permitted!
[Suggestion] Permitted range: letters of the Romanian alphabet ('A'-'Z', 'a'-'z', including Ă, Â, Î, Ș, Ț).
Enter the plaintext to encrypt: SECURITATE
```

---

## 5. Execution Guide

- **Build Project:**
  ```bash
  cd "lab3"
  dotnet build
  ```
- **Interactive Menu:**
  ```bash
  dotnet run
  ```
- **Automated Tests:**
  ```bash
  dotnet run -- test
  ```
- **Recompile LaTeX PDF Report:**
  ```bash
  tectonic report.tex
  ```
