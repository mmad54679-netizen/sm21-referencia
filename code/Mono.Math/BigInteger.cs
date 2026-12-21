// namespace: Mono.Math
// kind: class
// source: dump.cs lines 2765-2926

internal class BigInteger // TypeDefIndex: 77
{
	// Fields
	private uint length; // 0x10
	private uint[] data; // 0x18
	internal static readonly uint[] smallPrimes; // 0x0
	private static RandomNumberGenerator rng; // 0x8

	// Properties
	private static RandomNumberGenerator Rng { get; }

	// Methods

	// RVA: 0x20F676C Offset: 0x20F676C VA: 0x20F676C
	public void .ctor(BigInteger.Sign sign, uint len) { }

	// RVA: 0x20F67E8 Offset: 0x20F67E8 VA: 0x20F67E8
	public void .ctor(BigInteger bi) { }

	// RVA: 0x20F6898 Offset: 0x20F6898 VA: 0x20F6898
	public void .ctor(BigInteger bi, uint len) { }

	// RVA: 0x20F6980 Offset: 0x20F6980 VA: 0x20F6980
	public void .ctor(byte[] inData) { }

	// RVA: 0x20F6C74 Offset: 0x20F6C74 VA: 0x20F6C74
	public void .ctor(uint ui) { }

	// RVA: 0x20F6D0C Offset: 0x20F6D0C VA: 0x20F6D0C
	public static BigInteger op_Implicit(uint value) { }

	// RVA: 0x20F6D6C Offset: 0x20F6D6C VA: 0x20F6D6C
	public static BigInteger op_Implicit(int value) { }

	// RVA: 0x20F6E0C Offset: 0x20F6E0C VA: 0x20F6E0C
	public static BigInteger op_Addition(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x20F7150 Offset: 0x20F7150 VA: 0x20F7150
	public static BigInteger op_Subtraction(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x20F75E4 Offset: 0x20F75E4 VA: 0x20F75E4
	public static uint op_Modulus(BigInteger bi, uint ui) { }

	// RVA: 0x20F7660 Offset: 0x20F7660 VA: 0x20F7660
	public static BigInteger op_Modulus(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x20F7B6C Offset: 0x20F7B6C VA: 0x20F7B6C
	public static BigInteger op_Division(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x20F7BA0 Offset: 0x20F7BA0 VA: 0x20F7BA0
	public static BigInteger op_Multiply(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x20F7E60 Offset: 0x20F7E60 VA: 0x20F7E60
	public static BigInteger op_Multiply(BigInteger bi, int i) { }

	// RVA: 0x20F8074 Offset: 0x20F8074 VA: 0x20F8074
	public static BigInteger op_LeftShift(BigInteger bi1, int shiftVal) { }

	// RVA: 0x20F825C Offset: 0x20F825C VA: 0x20F825C
	public static BigInteger op_RightShift(BigInteger bi1, int shiftVal) { }

	// RVA: 0x20F8410 Offset: 0x20F8410 VA: 0x20F8410
	private static RandomNumberGenerator get_Rng() { }

	// RVA: 0x20F84D8 Offset: 0x20F84D8 VA: 0x20F84D8
	public static BigInteger GenerateRandom(int bits, RandomNumberGenerator rng) { }

	// RVA: 0x20F8660 Offset: 0x20F8660 VA: 0x20F8660
	public static BigInteger GenerateRandom(int bits) { }

	// RVA: 0x20F86CC Offset: 0x20F86CC VA: 0x20F86CC
	public void Randomize(RandomNumberGenerator rng) { }

	// RVA: 0x20F8908 Offset: 0x20F8908 VA: 0x20F8908
	public void Randomize() { }

	// RVA: 0x20F8888 Offset: 0x20F8888 VA: 0x20F8888
	public int BitCount() { }

	// RVA: 0x20F8974 Offset: 0x20F8974 VA: 0x20F8974
	public bool TestBit(uint bitNum) { }

	// RVA: 0x20F89C4 Offset: 0x20F89C4 VA: 0x20F89C4
	public bool TestBit(int bitNum) { }

	// RVA: 0x20F8A94 Offset: 0x20F8A94 VA: 0x20F8A94
	public void SetBit(uint bitNum) { }

	// RVA: 0x20F8A9C Offset: 0x20F8A9C VA: 0x20F8A9C
	public void SetBit(uint bitNum, bool value) { }

	// RVA: 0x20F8B04 Offset: 0x20F8B04 VA: 0x20F8B04
	public int LowestSetBit() { }

	// RVA: 0x20F8B90 Offset: 0x20F8B90 VA: 0x20F8B90
	public byte[] GetBytes() { }

	// RVA: 0x20F6EF8 Offset: 0x20F6EF8 VA: 0x20F6EF8
	public static bool op_Equality(BigInteger bi1, uint ui) { }

	// RVA: 0x20F8CCC Offset: 0x20F8CCC VA: 0x20F8CCC
	public static bool op_Inequality(BigInteger bi1, uint ui) { }

	// RVA: 0x20F8D44 Offset: 0x20F8D44 VA: 0x20F8D44
	public static bool op_Equality(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x20F8E14 Offset: 0x20F8E14 VA: 0x20F8E14
	public static bool op_Inequality(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x20F8EE4 Offset: 0x20F8EE4 VA: 0x20F8EE4
	public static bool op_GreaterThan(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x20F8F00 Offset: 0x20F8F00 VA: 0x20F8F00
	public static bool op_LessThan(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x20F8F18 Offset: 0x20F8F18 VA: 0x20F8F18
	public static bool op_GreaterThanOrEqual(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x20F8F34 Offset: 0x20F8F34 VA: 0x20F8F34
	public static bool op_LessThanOrEqual(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x20F8F50 Offset: 0x20F8F50 VA: 0x20F8F50
	public string ToString(uint radix) { }

	// RVA: 0x20F8FB0 Offset: 0x20F8FB0 VA: 0x20F8FB0
	public string ToString(uint radix, string characterSet) { }

	// RVA: 0x20F6C10 Offset: 0x20F6C10 VA: 0x20F6C10
	private void Normalize() { }

	// RVA: 0x20F9234 Offset: 0x20F9234 VA: 0x20F9234
	public void Clear() { }

	// RVA: 0x20F9290 Offset: 0x20F9290 VA: 0x20F9290 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x20F92F4 Offset: 0x20F92F4 VA: 0x20F92F4 Slot: 3
	public override string ToString() { }

	// RVA: 0x20F92FC Offset: 0x20F92FC VA: 0x20F92FC Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x20F9450 Offset: 0x20F9450 VA: 0x20F9450
	public BigInteger ModInverse(BigInteger modulus) { }

	// RVA: 0x20F9978 Offset: 0x20F9978 VA: 0x20F9978
	public BigInteger ModPow(BigInteger exp, BigInteger n) { }

	// RVA: 0x20F9C00 Offset: 0x20F9C00 VA: 0x20F9C00
	public bool IsProbablePrime() { }

	// RVA: 0x20F9E30 Offset: 0x20F9E30 VA: 0x20F9E30
	public static BigInteger GeneratePseudoPrime(int bits) { }

	// RVA: 0x20F9EAC Offset: 0x20F9EAC VA: 0x20F9EAC
	public void Incr2() { }

	// RVA: 0x20F9F7C Offset: 0x20F9F7C VA: 0x20F9F7C
	private static void .cctor() { }
}

// Namespace: 
