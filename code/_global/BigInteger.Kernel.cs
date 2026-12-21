// namespace: (global)
// kind: class
// source: dump.cs lines 2965-3018

private sealed class BigInteger.Kernel // TypeDefIndex: 80
{
	// Methods

	// RVA: 0x20F6F70 Offset: 0x20F6F70 VA: 0x20F6F70
	public static BigInteger AddSameSign(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x20F7420 Offset: 0x20F7420 VA: 0x20F7420
	public static BigInteger Subtract(BigInteger big, BigInteger small) { }

	// RVA: 0x20F9FF8 Offset: 0x20F9FF8 VA: 0x20F9FF8
	public static void MinusEq(BigInteger big, BigInteger small) { }

	// RVA: 0x20FA118 Offset: 0x20FA118 VA: 0x20FA118
	public static void PlusEq(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x20F72D0 Offset: 0x20F72D0 VA: 0x20F72D0
	public static BigInteger.Sign Compare(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x20F919C Offset: 0x20F919C VA: 0x20F919C
	public static uint SingleByteDivideInPlace(BigInteger n, uint d) { }

	// RVA: 0x20F75E8 Offset: 0x20F75E8 VA: 0x20F75E8
	public static uint DwordMod(BigInteger n, uint d) { }

	// RVA: 0x20FA2A0 Offset: 0x20FA2A0 VA: 0x20FA2A0
	public static BigInteger[] DwordDivMod(BigInteger n, uint d) { }

	// RVA: 0x20F7698 Offset: 0x20F7698 VA: 0x20F7698
	public static BigInteger[] multiByteDivide(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x20F8078 Offset: 0x20F8078 VA: 0x20F8078
	public static BigInteger LeftShift(BigInteger bi, int n) { }

	// RVA: 0x20F8260 Offset: 0x20F8260 VA: 0x20F8260
	public static BigInteger RightShift(BigInteger bi, int n) { }

	// RVA: 0x20F7F64 Offset: 0x20F7F64 VA: 0x20F7F64
	public static BigInteger MultiplyByDword(BigInteger n, uint f) { }

	// RVA: 0x20F7D64 Offset: 0x20F7D64 VA: 0x20F7D64
	public static void Multiply(uint[] x, uint xOffset, uint xLen, uint[] y, uint yOffset, uint yLen, uint[] d, uint dOffset) { }

	// RVA: 0x20FA44C Offset: 0x20FA44C VA: 0x20FA44C
	public static void MultiplyMod2p32pmod(uint[] x, int xOffset, int xLen, uint[] y, int yOffest, int yLen, uint[] d, int dOffset, int mod) { }

	// RVA: 0x20FA57C Offset: 0x20FA57C VA: 0x20FA57C
	public static uint modInverse(BigInteger bi, uint modulus) { }

	// RVA: 0x20F9454 Offset: 0x20F9454 VA: 0x20F9454
	public static BigInteger modInverse(BigInteger bi, BigInteger modulus) { }
}

// Namespace: Mono.Math.Prime
