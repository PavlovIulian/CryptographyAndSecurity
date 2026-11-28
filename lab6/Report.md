# Laboratory Work Nr. 6: Hash Functions and Digital Signatures
## RSA Signature (Whirlpool) and ElGamal Signature (RIPEMD-320)

**Course:** Cryptography and Information Security  
**Student:** Iulian Pavlov, Group FAF-241  
**Evaluator:** Maia Zaica, University Assistant  
**Year:** 2026  

Full report: [report.pdf](report.pdf) · Wolfram script: [lab6.wl](lab6.wl) · Verification: [generate.py](generate.py) · [ripemd320.py](ripemd320.py)

## Variant
k = 19 → i = (19 mod 24) + 1 = **20** → Task 2: **Whirlpool**, Task 3: **RIPEMD-320**

Message m = plaintext from Lab 2 ([message.txt](message.txt), 3939 bytes).

## Task 2 – RSA signature (n = 3072 bits)
- Whirlpool(m) = `60CDE05537492E8E46A6B4580C419A6BE35EF4C9B7E6E970805FBF31960703F12290DAFF74DB986523EE47DED622133045C090EDFD4DCE54AF2EBE0CAB7C467D`
- `p, q` 1536-bit primes, `n = p q`, `e = 65537`, `d = PowerMod[e, -1, phi]`
- Sign `s = PowerMod[h, d, n]`; verify `PowerMod[s, e, n] == h` ✔

## Task 3 – ElGamal signature (RFC 3526 2048-bit prime, g = 2)
- RIPEMD-320(m) = `002C05B20E69E1568495112AF808F09E3A5423098CA7ABAC7CC432A5DC5649B8A8B5842A986B566B`
- `y = g^x mod p`; `k` with `GCD[k, p-1] == 1`
- `r = g^k mod p`, `s = (h - x r) k^-1 mod (p-1)`
- Verify `g^h ≡ y^r r^s (mod p)` ✔

A one-letter change in m (`kerckhoffs` → `Kerckhoffs`) is rejected by both schemes.

## Run
```bash
python3 ripemd320.py         # RIPEMD-320 official test vectors
python3 generate.py          # re-verify everything, rewrite out/ and lab6.wl
wolframscript -file lab6.wl
tectonic report.tex
```
