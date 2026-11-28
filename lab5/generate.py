"""Lab 5 - Public-key cryptography: RSA, ElGamal, Diffie-Hellman.

Generates every secret value once (values.json), then recomputes and checks
every step of the three algorithms with exact big-integer arithmetic.
It also writes:
  * out/*.txt  - the numbers, wrapped, for \\lstinputlisting in report.tex
  * lab5.wl    - the same computation as a Wolfram Language script, with the
                 secrets fixed, so wolframalpha / Mathematica gives the same output

Run:  python3 generate.py          (reuse values.json)
      python3 generate.py --new    (draw fresh random secrets)
"""
import json
import math
import secrets
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
OUT = HERE / "out"
VALUES = HERE / "values.json"

MESSAGE = "Pavlov Iulian"  # m = Nume Prenume

# 2048-bit prime given in the assignment (RFC 3526, MODP group 14), g = 2
P = int(
    "32317006071311007300153513477825163362488057133489075174588434139269"
    "80683413621000279205636264016468545855635793533081692882902308057347"
    "26252735547424612457410262025279165729728627063003252634282131457669"
    "31414223654220941111348629991657478268034230553086349050635557712219"
    "18789033272956969612974385624174123623722519734640269185579776797682"
    "30146253979330580152268587307611975324364674758554607150438968449403"
    "66130497697812854295958659597567051283852132784468522925504568272879"
    "11372009893187395914337417583782600027803497319855206060753323412260"
    "3254684088120031105907484281003994966956119696956248629032338072839127039"
)
G = 2
E_RSA = 65537


def is_probable_prime(n: int, rounds: int = 64) -> bool:
    if n < 2:
        return False
    for sp in (2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37):
        if n % sp == 0:
            return n == sp
    d, s = n - 1, 0
    while d % 2 == 0:
        d //= 2
        s += 1
    for _ in range(rounds):
        a = secrets.randbelow(n - 3) + 2
        x = pow(a, d, n)
        if x in (1, n - 1):
            continue
        for _ in range(s - 1):
            x = pow(x, 2, n)
            if x == n - 1:
                break
        else:
            return False
    return True


def random_prime(bits: int) -> int:
    """Prime with exactly `bits` bits and the top two bits set (so p*q has 2*bits bits)."""
    while True:
        c = secrets.randbits(bits) | (0b11 << (bits - 2)) | 1
        if math.gcd(c - 1, E_RSA) == 1 and is_probable_prime(c):
            return c


def rand_range(lo: int, hi: int) -> int:
    """Uniform integer in [lo, hi]."""
    return lo + secrets.randbelow(hi - lo + 1)


def new_values() -> dict:
    p = random_prime(1024)
    q = random_prime(1024)
    while q == p:
        q = random_prime(1024)
    while True:
        k = rand_range(2, P - 2)
        if math.gcd(k, P - 1) == 1:
            break
    return {
        "rsa_p": p,
        "rsa_q": q,
        "elg_x": rand_range(2, P - 2),   # ElGamal private key
        "elg_k": k,                      # ElGamal ephemeral key
        "dh_a": rand_range(2, P - 2),    # Alice's secret
        "dh_b": rand_range(2, P - 2),    # Bob's secret
    }


def wrap(n, width=80) -> str:
    s = str(n)
    return "\n".join(s[i:i + width] for i in range(0, len(s), width))


def main():
    if "--new" in sys.argv or not VALUES.exists():
        VALUES.write_text(json.dumps({k: str(v) for k, v in new_values().items()}, indent=2))
    v = {k: int(x) for k, x in json.loads(VALUES.read_text()).items()}
    assert is_probable_prime(P) and is_probable_prime((P - 1) // 2), "p must be a safe prime"

    out = {}

    # ---------------- message encoding ----------------
    m_bytes = MESSAGE.encode("ascii")
    m_hex = m_bytes.hex().upper()
    m = int(m_hex, 16)
    out["m_hex"] = " ".join(f"{b:02X}" for b in m_bytes)
    out["m_dec"] = m

    # ---------------- Task 2.1: RSA ----------------
    p, q = v["rsa_p"], v["rsa_q"]
    assert is_probable_prime(p) and is_probable_prime(q)
    n = p * q
    phi = (p - 1) * (q - 1)
    e = E_RSA
    assert math.gcd(e, phi) == 1
    d = pow(e, -1, phi)
    assert (e * d) % phi == 1
    assert m < n
    c = pow(m, e, n)
    m_rsa = pow(c, d, n)
    assert m_rsa == m
    out.update(rsa_p=p, rsa_q=q, rsa_n=n, rsa_phi=phi, rsa_d=d, rsa_c=c, rsa_m=m_rsa)
    out["rsa_n_bits"] = n.bit_length()
    out["rsa_p_bits"] = p.bit_length()
    out["rsa_q_bits"] = q.bit_length()

    # ---------------- Task 2.2: ElGamal ----------------
    x, k = v["elg_x"], v["elg_k"]
    y = pow(G, x, P)
    c1 = pow(G, k, P)
    s_shared = pow(y, k, P)            # y^k = g^(xk)
    c2 = (m * s_shared) % P
    s_dec = pow(c1, x, P)              # c1^x = g^(kx)
    assert s_dec == s_shared
    m_elg = (c2 * pow(c1, P - 1 - x, P)) % P  # c2 * c1^(-x)
    assert m_elg == m
    out.update(elg_x=x, elg_y=y, elg_k=k, elg_c1=c1, elg_c2=c2, elg_s=s_shared, elg_m=m_elg)

    # ---------------- Task 3: Diffie-Hellman ----------------
    a, b = v["dh_a"], v["dh_b"]
    A = pow(G, a, P)
    B = pow(G, b, P)
    K_alice = pow(B, a, P)
    K_bob = pow(A, b, P)
    assert K_alice == K_bob
    K = K_alice
    k_bin = bin(K)[2:]
    aes_bits = k_bin[:256]                         # first (most significant) 256 bits of K
    aes_key = int(aes_bits, 2)
    out.update(dh_a=a, dh_b=b, dh_pubA=A, dh_pubB=B, dh_KA=K_alice, dh_KB=K_bob)
    out["dh_K_bits"] = K.bit_length()
    out["aes_key_dec"] = aes_key
    out["aes_key_hex"] = f"{aes_key:064X}"
    out["aes_key_bin"] = "\n".join(aes_bits[i:i + 64] for i in range(0, 256, 64))

    # ---------------- write listings ----------------
    OUT.mkdir(exist_ok=True)
    for name, val in out.items():
        (OUT / f"{name}.txt").write_text(wrap(val) if isinstance(val, int) else str(val))

    (HERE / "lab5.wl").write_text(wolfram_script(v))

    print(f"m = {MESSAGE!r} -> hex {m_hex} -> dec {m}")
    print(f"RSA: n has {n.bit_length()} bits, decryption OK: {m_rsa == m}")
    print(f"ElGamal: decryption OK: {m_elg == m} -> {m_elg.to_bytes((m_elg.bit_length() + 7) // 8, 'big').decode()}")
    print(f"DH: K_A == K_B: {K_alice == K_bob}; K has {K.bit_length()} bits")
    print(f"AES-256 key = {out['aes_key_hex']}")


def wolfram_script(v: dict) -> str:
    return f'''(* ::Package:: *)
(* Lab 5 - Public-key cryptography (RSA, ElGamal, Diffie-Hellman)
   Iulian Pavlov, FAF-241.  Run in Mathematica, Wolfram Cloud, or `wolframscript -file lab5.wl`.
   useReportValues = True  -> reproduces exactly the numbers in the report.
   useReportValues = False -> draws fresh random secrets with RandomPrime / RandomInteger. *)

useReportValues = True;

(* ---------- message: ASCII -> hex -> decimal ---------- *)
msg = "{MESSAGE}";
codes = ToCharacterCode[msg];                      (* ASCII codes *)
Print["hex  = ", StringRiffle[IntegerString[codes, 16, 2], " "]];
m = FromDigits[codes, 256];                        (* same as reading the hex string in base 16 *)
Print["m    = ", m];

(* ================= Task 2.1: RSA ================= *)
If[useReportValues,
  p = {v["rsa_p"]};
  q = {v["rsa_q"]},
  p = RandomPrime[{{2^1023 + 2^1022, 2^1024 - 1}}];
  q = RandomPrime[{{2^1023 + 2^1022, 2^1024 - 1}}]
];
Print["PrimeQ[p] = ", PrimeQ[p], ", PrimeQ[q] = ", PrimeQ[q]];
n = p q;
Print["n = ", n, "\\nbits(n) = ", Length[IntegerDigits[n, 2]]];
phi = (p - 1) (q - 1);
e = {E_RSA};
Print["GCD[e, phi] = ", GCD[e, phi]];
d = PowerMod[e, -1, phi];
Print["d = ", d, "\\nMod[e d, phi] = ", Mod[e d, phi]];
c = PowerMod[m, e, n];
Print["c = ", c];
mRSA = PowerMod[c, d, n];
Print["decrypted = ", mRSA, " -> ", FromCharacterCode[IntegerDigits[mRSA, 256]]];

(* ================= Task 2.2: ElGamal ================= *)
pp = {P};
g = {G};
Print["bits(p) = ", Length[IntegerDigits[pp, 2]]];
If[useReportValues,
  x = {v["elg_x"]};
  k = {v["elg_k"]},
  x = RandomInteger[{{2, pp - 2}}];
  k = RandomInteger[{{2, pp - 2}}]
];
y = PowerMod[g, x, pp];                          (* public key *)
Print["y = ", y];
c1 = PowerMod[g, k, pp];
c2 = Mod[m PowerMod[y, k, pp], pp];
Print["c1 = ", c1, "\\nc2 = ", c2];
mElG = Mod[c2 PowerMod[c1, pp - 1 - x, pp], pp];  (* c2 * c1^(-x) mod p *)
Print["decrypted = ", mElG, " -> ", FromCharacterCode[IntegerDigits[mElG, 256]]];

(* ================= Task 3: Diffie-Hellman ================= *)
If[useReportValues,
  a = {v["dh_a"]};
  b = {v["dh_b"]},
  a = RandomInteger[{{2, pp - 2}}];
  b = RandomInteger[{{2, pp - 2}}]
];
A = PowerMod[g, a, pp];   (* Alice -> Bob *)
B = PowerMod[g, b, pp];   (* Bob -> Alice *)
Print["A = ", A, "\\nB = ", B];
KA = PowerMod[B, a, pp];
KB = PowerMod[A, b, pp];
Print["K_Alice == K_Bob : ", KA == KB, "\\nK = ", KA];
aesKey = FromDigits[Take[IntegerDigits[KA, 2], 256], 2];   (* first 256 bits of K *)
Print["AES-256 key (dec) = ", aesKey];
Print["AES-256 key (hex) = ", IntegerString[aesKey, 16, 64]];
'''


if __name__ == "__main__":
    main()
