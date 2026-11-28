# Laboratory Work Nr. 5: Public-Key Cryptography
## RSA, ElGamal and the Diffie-Hellman Key Exchange

**Course:** Cryptography and Information Security  
**Student:** Iulian Pavlov, Group FAF-241  
**Evaluator:** Maia Zaica, University Assistant  
**Year:** 2026  

Full report: [report.pdf](report.pdf) · Wolfram script: [lab5.wl](lab5.wl) · Verification: [generate.py](generate.py)

## Message
`m = "Pavlov Iulian"` → ASCII hex `50 61 76 6C 6F 76 20 49 75 6C 69 61 6E` → decimal `6368416212412212631560287510894`

## Task 2.1 – RSA (n = 2048 bits)
1. `p, q = RandomPrime[{2^1023 + 2^1022, 2^1024 - 1}]` (1024 bits each)
2. `n = p q`, `phi = (p-1)(q-1)`
3. `e = 65537`, `GCD[e, phi] == 1`
4. `d = PowerMod[e, -1, phi]`
5. Encrypt `c = PowerMod[m, e, n]`; decrypt `PowerMod[c, d, n] == m` ✔

## Task 2.2 – ElGamal (RFC 3526 2048-bit prime, g = 2)
1. Private `x = RandomInteger[{2, p-2}]`, public `y = PowerMod[g, x, p]`
2. Ephemeral `k`; `c1 = g^k mod p`, `c2 = m·y^k mod p`
3. Decrypt `m = c2 · c1^(p-1-x) mod p` ✔

## Task 3 – Diffie-Hellman → AES-256
1. Alice `a`, Bob `b` random in [2, p-2]
2. `A = g^a mod p`, `B = g^b mod p` exchanged publicly
3. `K = B^a mod p = A^b mod p` ✔
4. AES-256 key = first 256 bits of K:  
   `9689531218538FBE582742CD4E6ECC5B8F5FF0D7B8350FDD19759DCBD737E8EF`

## Run
```bash
python3 generate.py          # re-verify everything, rewrite out/ and lab5.wl
wolframscript -file lab5.wl  # same computation in Wolfram
tectonic report.tex
```
