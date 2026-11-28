"""Pure-Python RIPEMD-320 (Dobbertin, Bosselaers, Preneel).

RIPEMD-320 is RIPEMD-160 with the two parallel lines kept separate:
after each round one register is swapped between the lines
(round 1: B<->B', 2: D<->D', 3: A<->A', 4: C<->C', 5: E<->E'), and the final state is the
10 words h0..h9 (320 bits) instead of a combined 5-word state.
"""
import struct

R_L = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15,
       7, 4, 13, 1, 10, 6, 15, 3, 12, 0, 9, 5, 2, 14, 11, 8,
       3, 10, 14, 4, 9, 15, 8, 1, 2, 7, 0, 6, 13, 11, 5, 12,
       1, 9, 11, 10, 0, 8, 12, 4, 13, 3, 7, 15, 14, 5, 6, 2,
       4, 0, 5, 9, 7, 12, 2, 10, 14, 1, 3, 8, 11, 6, 15, 13]
R_R = [5, 14, 7, 0, 9, 2, 11, 4, 13, 6, 15, 8, 1, 10, 3, 12,
       6, 11, 3, 7, 0, 13, 5, 10, 14, 15, 8, 12, 4, 9, 1, 2,
       15, 5, 1, 3, 7, 14, 6, 9, 11, 8, 12, 2, 10, 0, 4, 13,
       8, 6, 4, 1, 3, 11, 15, 0, 5, 12, 2, 13, 9, 7, 10, 14,
       12, 15, 10, 4, 1, 5, 8, 7, 6, 2, 13, 14, 0, 3, 9, 11]
S_L = [11, 14, 15, 12, 5, 8, 7, 9, 11, 13, 14, 15, 6, 7, 9, 8,
       7, 6, 8, 13, 11, 9, 7, 15, 7, 12, 15, 9, 11, 7, 13, 12,
       11, 13, 6, 7, 14, 9, 13, 15, 14, 8, 13, 6, 5, 12, 7, 5,
       11, 12, 14, 15, 14, 15, 9, 8, 9, 14, 5, 6, 8, 6, 5, 12,
       9, 15, 5, 11, 6, 8, 13, 12, 5, 12, 13, 14, 11, 8, 5, 6]
S_R = [8, 9, 9, 11, 13, 15, 15, 5, 7, 7, 8, 11, 14, 14, 12, 6,
       9, 13, 15, 7, 12, 8, 9, 11, 7, 7, 12, 7, 6, 15, 13, 11,
       9, 7, 15, 11, 8, 6, 6, 14, 12, 13, 5, 14, 13, 13, 7, 5,
       15, 5, 8, 11, 14, 14, 6, 14, 6, 9, 12, 9, 12, 5, 15, 8,
       8, 5, 12, 9, 12, 5, 14, 6, 8, 13, 6, 5, 15, 13, 11, 11]
K_L = [0x00000000, 0x5A827999, 0x6ED9EBA1, 0x8F1BBCDC, 0xA953FD4E]
K_R = [0x50A28BE6, 0x5C4DD124, 0x6D703EF3, 0x7A6D76E9, 0x00000000]
IV = [0x67452301, 0xEFCDAB89, 0x98BADCFE, 0x10325476, 0xC3D2E1F0,
      0x76543210, 0xFEDCBA98, 0x89ABCDEF, 0x01234567, 0x3C2D1E0F]
M32 = 0xFFFFFFFF


def _rol(x, n):
    return ((x << n) | (x >> (32 - n))) & M32


def _f(j, x, y, z):
    if j < 16:
        return x ^ y ^ z
    if j < 32:
        return (x & y) | (~x & z)
    if j < 48:
        return (x | ~y) ^ z
    if j < 64:
        return (x & z) | (y & ~z)
    return x ^ (y | ~z)


def _pad(msg: bytes) -> bytes:
    bitlen = (8 * len(msg)) & 0xFFFFFFFFFFFFFFFF
    msg += b"\x80"
    msg += b"\x00" * ((56 - len(msg) % 64) % 64)
    return msg + struct.pack("<Q", bitlen)


def ripemd320(msg: bytes) -> bytes:
    h = IV[:]
    data = _pad(msg)
    for off in range(0, len(data), 64):
        X = struct.unpack("<16I", data[off:off + 64])
        a, b, c, d, e = h[0:5]
        a2, b2, c2, d2, e2 = h[5:10]
        for j in range(80):
            rnd = j // 16
            t = (_rol((a + (_f(j, b, c, d) & M32) + X[R_L[j]] + K_L[rnd]) & M32, S_L[j]) + e) & M32
            a, e, d, c, b = e, d, _rol(c, 10), b, t
            t = (_rol((a2 + (_f(79 - j, b2, c2, d2) & M32) + X[R_R[j]] + K_R[rnd]) & M32, S_R[j]) + e2) & M32
            a2, e2, d2, c2, b2 = e2, d2, _rol(c2, 10), b2, t
            if j == 15:
                b, b2 = b2, b
            elif j == 31:
                d, d2 = d2, d
            elif j == 47:
                a, a2 = a2, a
            elif j == 63:
                c, c2 = c2, c
            elif j == 79:
                e, e2 = e2, e
        for i, v in enumerate((a, b, c, d, e, a2, b2, c2, d2, e2)):
            h[i] = (h[i] + v) & M32
    return struct.pack("<10I", *h)


TEST_VECTORS = {
    b"": "22d65d5661536cdc75c1fdf5c6de7b41b9f27325ebc61e8557177d705a0ec880151c3a32a00899b8",
    b"a": "ce78850638f92658a5a585097579926dda667a5716562cfcf6fbe77f63542f99b04705d6970dff5d",
    b"abc": "de4c01b3054f8930a79d09ae738e92301e5a17085beffdc1b8d116713e74f82fa942d64cdbc4682d",
}

if __name__ == "__main__":
    for m, ref in TEST_VECTORS.items():
        got = ripemd320(m).hex()
        print(repr(m), "OK" if got == ref else "FAIL", got)
