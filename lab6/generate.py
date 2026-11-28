"""Lab 6 - Hash functions and digital signatures (RSA and ElGamal signatures).

Student number k = 19  ->  i = (19 mod 24) + 1 = 20
  Task 2 (RSA signature, list 1):     i = 20 -> Whirlpool   (512-bit digest)
  Task 3 (ElGamal signature, list 2): i = 20 -> RIPEMD-320  (320-bit digest)

The message m is the plaintext recovered in Laboratory work nr. 2 (Variant 19),
read from ../lab2/report.tex and stored in message.txt (lines joined by one space).

Generates every secret value once (values.json), recomputes and checks every
step, writes out/*.txt listings for report.tex and lab6.wl (Wolfram script).

Run:  python3 generate.py          (reuse values.json)
      python3 generate.py --new    (draw fresh random secrets)
"""
import json
import math
import re
import secrets
import subprocess
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
from ripemd320 import ripemd320, TEST_VECTORS  # noqa: E402

OUT = HERE / "out"
VALUES = HERE / "values.json"
MESSAGE_FILE = HERE / "message.txt"
LAB2_REPORT = HERE.parent / "lab2" / "report.tex"

STUDENT_K = 19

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
    while True:
        c = secrets.randbits(bits) | (0b11 << (bits - 2)) | 1
        if math.gcd(c - 1, E_RSA) == 1 and is_probable_prime(c):
            return c


def rand_range(lo: int, hi: int) -> int:
    return lo + secrets.randbelow(hi - lo + 1)


def whirlpool(data: bytes) -> bytes:
    """Whirlpool via OpenSSL (legacy provider)."""
    res = subprocess.run(
        ["openssl", "dgst", "-provider", "legacy", "-provider", "default", "-whirlpool", "-binary"],
        input=data, capture_output=True, check=True)
    return res.stdout


def load_message() -> str:
    if not MESSAGE_FILE.exists():
        tex = LAB2_REPORT.read_text(encoding="utf-8")
        body = re.search(r"\\begin\{lstlisting\}\[caption=\{Fully Decrypted Plaintext[^\n]*\n(.*?)\\end\{lstlisting\}",
                         tex, re.S).group(1)
        text = " ".join(line.strip() for line in body.strip().splitlines())
        MESSAGE_FILE.write_text(text, encoding="ascii")
    return MESSAGE_FILE.read_text(encoding="ascii")


def new_values() -> dict:
    p = random_prime(1536)
    q = random_prime(1536)
    while q == p:
        q = random_prime(1536)
    while True:
        k = rand_range(2, P - 2)
        if math.gcd(k, P - 1) == 1:
            break
    return {"rsa_p": p, "rsa_q": q, "elg_x": rand_range(2, P - 2), "elg_k": k}


def wrap(n, width=80) -> str:
    s = str(n)
    return "\n".join(s[i:i + width] for i in range(0, len(s), width))


def main():
    # sanity checks of the hash implementations
    assert whirlpool(b"abc").hex() == (
        "4e2448a4c6f486bb16b6562c73b4020bf3043e3a731bce721ae1b303d97e6d4c"
        "7181eebdb6c57e277d0e34957114cbd6c797fc9d95d8b582d225292076d4eef5")
    for msg, ref in TEST_VECTORS.items():
        assert ripemd320(msg).hex() == ref

    i = (STUDENT_K % 24) + 1
    assert i == 20

    if "--new" in sys.argv or not VALUES.exists():
        VALUES.write_text(json.dumps({k: str(v) for k, v in new_values().items()}, indent=2))
    v = {k: int(x) for k, x in json.loads(VALUES.read_text()).items()}

    m_text = load_message()
    m = m_text.encode("ascii")
    out = {"m_len": len(m), "m_head": m_text[:60], "m_tail": m_text[-40:]}

    # ================= Task 2: RSA signature with Whirlpool =================
    hw = whirlpool(m)
    h1 = int.from_bytes(hw, "big")
    p, q = v["rsa_p"], v["rsa_q"]
    n = p * q
    assert n.bit_length() >= 3072
    phi = (p - 1) * (q - 1)
    e = E_RSA
    assert math.gcd(e, phi) == 1
    d = pow(e, -1, phi)
    assert h1 < n
    s_rsa = pow(h1, d, n)            # signature
    h1_check = pow(s_rsa, e, n)      # verification
    assert h1_check == h1
    # tampered message -> verification fails
    m_bad = m.replace(b"kerckhoffs", b"Kerckhoffs", 1)
    h1_bad = int.from_bytes(whirlpool(m_bad), "big")
    assert h1_bad != h1_check
    out.update(rsa_hash_hex=hw.hex().upper(), rsa_hash_dec=h1, rsa_hash_bits=len(hw) * 8,
               rsa_p=p, rsa_q=q, rsa_n=n, rsa_n_bits=n.bit_length(),
               rsa_p_bits=p.bit_length(), rsa_q_bits=q.bit_length(),
               rsa_phi=phi, rsa_d=d, rsa_s=s_rsa, rsa_verify=h1_check,
               rsa_bad_hash_hex=whirlpool(m_bad).hex().upper())

    # ================= Task 3: ElGamal signature with RIPEMD-320 =================
    hr = ripemd320(m)
    h2 = int.from_bytes(hr, "big")
    x, k = v["elg_x"], v["elg_k"]
    assert math.gcd(k, P - 1) == 1
    y = pow(G, x, P)
    r = pow(G, k, P)
    k_inv = pow(k, -1, P - 1)
    s_elg = ((h2 - x * r) * k_inv) % (P - 1)
    assert s_elg != 0
    lhs = pow(G, h2, P)
    rhs = (pow(y, r, P) * pow(r, s_elg, P)) % P
    assert 0 < r < P and lhs == rhs
    h2_bad = int.from_bytes(ripemd320(m_bad), "big")
    assert pow(G, h2_bad, P) != rhs
    out.update(elg_hash_hex=hr.hex().upper(), elg_hash_dec=h2, elg_hash_bits=len(hr) * 8,
               elg_x=x, elg_y=y, elg_k=k, elg_gcd=math.gcd(k, P - 1), elg_kinv=k_inv,
               elg_r=r, elg_s=s_elg, elg_lhs=lhs, elg_rhs=rhs,
               elg_bad_hash_hex=ripemd320(m_bad).hex().upper())

    OUT.mkdir(exist_ok=True)
    for name, val in out.items():
        if isinstance(val, int):
            text = wrap(val)
        elif name.endswith("_hex"):
            text = wrap(val, 64)        # 64 hex digits = 256 bits per line
        else:
            text = str(val)
        (OUT / f"{name}.txt").write_text(text)
    (HERE / "lab6.wl").write_text(wolfram_script(v, hw.hex(), hr.hex()))

    print(f"k = {STUDENT_K}, i = {i}: Task 2 -> Whirlpool, Task 3 -> RIPEMD-320")
    print(f"message: {len(m)} bytes, starts {m_text[:50]!r}")
    print(f"Whirlpool  = {hw.hex()}")
    print(f"RIPEMD-320 = {hr.hex()}")
    print(f"RSA: n has {n.bit_length()} bits; signature valid: {h1_check == h1}")
    print(f"ElGamal: signature valid: {lhs == rhs}")
    print("tampered message rejected by both schemes: True")


def wolfram_script(v: dict, whirl_hex: str, rmd_hex: str) -> str:
    return f'''(* ::Package:: *)
(* Lab 6 - Hash functions and digital signatures
   Iulian Pavlov, FAF-241, k = {STUDENT_K} -> i = (k mod 24) + 1 = 20
   Task 2: RSA signature, hash = Whirlpool   (list 1, item 20)
   Task 3: ElGamal signature, hash = RIPEMD-320 (list 2, item 20)
   Whirlpool and RIPEMD-320 are not built-in Hash[] types in Wolfram, so the digests of
   message.txt were computed externally (OpenSSL / ripemd320.py) and are pasted in hex below.
   useReportValues = True reproduces the report; False draws new random secrets. *)

useReportValues = True;

(* ================= Task 2: RSA signature (Whirlpool) ================= *)
hHex = "{whirl_hex}";
h = FromDigits[hHex, 16];                       (* hex digest -> decimal *)
Print["h = ", h, "  (", Length[IntegerDigits[h, 2]], " bits)"];
If[useReportValues,
  p = {v["rsa_p"]};
  q = {v["rsa_q"]},
  p = RandomPrime[{{2^1535 + 2^1534, 2^1536 - 1}}];
  q = RandomPrime[{{2^1535 + 2^1534, 2^1536 - 1}}]
];
n = p q;
Print["bits(n) = ", Length[IntegerDigits[n, 2]]];
phi = (p - 1) (q - 1);
e = {E_RSA};
Print["GCD[e, phi] = ", GCD[e, phi]];
d = PowerMod[e, -1, phi];
s = PowerMod[h, d, n];                          (* signature s = h^d mod n *)
Print["s = ", s];
hCheck = PowerMod[s, e, n];                     (* verification: s^e mod n *)
Print["s^e mod n == h : ", hCheck == h];

(* ================= Task 3: ElGamal signature (RIPEMD-320) ================= *)
pp = {P};
g = {G};
h2Hex = "{rmd_hex}";
h2 = FromDigits[h2Hex, 16];
Print["h2 = ", h2, "  (", Length[IntegerDigits[h2, 2]], " bits)"];
If[useReportValues,
  x = {v["elg_x"]};
  k = {v["elg_k"]},
  x = RandomInteger[{{2, pp - 2}}];
  k = RandomInteger[{{2, pp - 2}}];
  While[GCD[k, pp - 1] != 1, k = RandomInteger[{{2, pp - 2}}]]
];
y = PowerMod[g, x, pp];                          (* public key *)
Print["GCD[k, p-1] = ", GCD[k, pp - 1]];
r = PowerMod[g, k, pp];
kInv = PowerMod[k, -1, pp - 1];
s2 = Mod[(h2 - x r) kInv, pp - 1];
Print["r = ", r, "\\ns = ", s2];
lhs = PowerMod[g, h2, pp];
rhs = Mod[PowerMod[y, r, pp] PowerMod[r, s2, pp], pp];
Print["g^h == y^r r^s (mod p) : ", lhs == rhs];
'''


if __name__ == "__main__":
    main()
