// namespace: (global)
// kind: class
// source: dump.cs lines 172650-172697

private sealed class BigInteger.Kernel // TypeDefIndex: 1674
{
	// Methods

	// RVA: 0x25654B8 Offset: 0x25654B8 VA: 0x25654B8
	public static BigInteger Subtract(BigInteger big, BigInteger small) { }

	// RVA: 0x25676F0 Offset: 0x25676F0 VA: 0x25676F0
	public static void MinusEq(BigInteger big, BigInteger small) { }

	// RVA: 0x2567810 Offset: 0x2567810 VA: 0x2567810
	public static void PlusEq(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x2565368 Offset: 0x2565368 VA: 0x2565368
	public static BigInteger.Sign Compare(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x2566DA8 Offset: 0x2566DA8 VA: 0x2566DA8
	public static uint SingleByteDivideInPlace(BigInteger n, uint d) { }

	// RVA: 0x2565680 Offset: 0x2565680 VA: 0x2565680
	public static uint DwordMod(BigInteger n, uint d) { }

	// RVA: 0x2567998 Offset: 0x2567998 VA: 0x2567998
	public static BigInteger[] DwordDivMod(BigInteger n, uint d) { }

	// RVA: 0x2565730 Offset: 0x2565730 VA: 0x2565730
	public static BigInteger[] multiByteDivide(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x2565EFC Offset: 0x2565EFC VA: 0x2565EFC
	public static BigInteger LeftShift(BigInteger bi, int n) { }

	// RVA: 0x25660E4 Offset: 0x25660E4 VA: 0x25660E4
	public static BigInteger RightShift(BigInteger bi, int n) { }

	// RVA: 0x2565DFC Offset: 0x2565DFC VA: 0x2565DFC
	public static void Multiply(uint[] x, uint xOffset, uint xLen, uint[] y, uint yOffset, uint yLen, uint[] d, uint dOffset) { }

	// RVA: 0x2567B44 Offset: 0x2567B44 VA: 0x2567B44
	public static void MultiplyMod2p32pmod(uint[] x, int xOffset, int xLen, uint[] y, int yOffest, int yLen, uint[] d, int dOffset, int mod) { }

	// RVA: 0x2567C74 Offset: 0x2567C74 VA: 0x2567C74
	public static uint modInverse(BigInteger bi, uint modulus) { }

	// RVA: 0x2567004 Offset: 0x2567004 VA: 0x2567004
	public static BigInteger modInverse(BigInteger bi, BigInteger modulus) { }
}

// Namespace: Mono.Math.Prime
