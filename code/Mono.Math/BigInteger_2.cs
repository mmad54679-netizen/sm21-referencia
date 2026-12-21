// namespace: Mono.Math
// kind: class
// source: dump.cs lines 172462-172610

public class BigInteger // TypeDefIndex: 1671
{
	// Fields
	private uint length; // 0x10
	private uint[] data; // 0x18
	internal static readonly uint[] smallPrimes; // 0x0
	private static RandomNumberGenerator rng; // 0x8

	// Properties
	private static RandomNumberGenerator Rng { get; }

	// Methods

	[CLSCompliantAttribute] // RVA: 0xD9D424 Offset: 0xD9D424 VA: 0xD9D424
	// RVA: 0x2564AD0 Offset: 0x2564AD0 VA: 0x2564AD0
	public void .ctor(BigInteger.Sign sign, uint len) { }

	// RVA: 0x2564B4C Offset: 0x2564B4C VA: 0x2564B4C
	public void .ctor(BigInteger bi) { }

	[CLSCompliantAttribute] // RVA: 0xD9D438 Offset: 0xD9D438 VA: 0xD9D438
	// RVA: 0x2564BFC Offset: 0x2564BFC VA: 0x2564BFC
	public void .ctor(BigInteger bi, uint len) { }

	// RVA: 0x2564CE4 Offset: 0x2564CE4 VA: 0x2564CE4
	public void .ctor(byte[] inData) { }

	[CLSCompliantAttribute] // RVA: 0xD9D44C Offset: 0xD9D44C VA: 0xD9D44C
	// RVA: 0x2564FD8 Offset: 0x2564FD8 VA: 0x2564FD8
	public void .ctor(uint ui) { }

	[CLSCompliantAttribute] // RVA: 0xD9D460 Offset: 0xD9D460 VA: 0xD9D460
	// RVA: 0x2565070 Offset: 0x2565070 VA: 0x2565070
	public static BigInteger op_Implicit(uint value) { }

	// RVA: 0x25650D0 Offset: 0x25650D0 VA: 0x25650D0
	public static BigInteger op_Implicit(int value) { }

	// RVA: 0x2565170 Offset: 0x2565170 VA: 0x2565170
	public static BigInteger op_Subtraction(BigInteger bi1, BigInteger bi2) { }

	[CLSCompliantAttribute] // RVA: 0xD9D474 Offset: 0xD9D474 VA: 0xD9D474
	// RVA: 0x256567C Offset: 0x256567C VA: 0x256567C
	public static uint op_Modulus(BigInteger bi, uint ui) { }

	// RVA: 0x25656F8 Offset: 0x25656F8 VA: 0x25656F8
	public static BigInteger op_Modulus(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x2565C04 Offset: 0x2565C04 VA: 0x2565C04
	public static BigInteger op_Division(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x2565C38 Offset: 0x2565C38 VA: 0x2565C38
	public static BigInteger op_Multiply(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x2565EF8 Offset: 0x2565EF8 VA: 0x2565EF8
	public static BigInteger op_LeftShift(BigInteger bi1, int shiftVal) { }

	// RVA: 0x25660E0 Offset: 0x25660E0 VA: 0x25660E0
	public static BigInteger op_RightShift(BigInteger bi1, int shiftVal) { }

	// RVA: 0x2566294 Offset: 0x2566294 VA: 0x2566294
	private static RandomNumberGenerator get_Rng() { }

	// RVA: 0x256635C Offset: 0x256635C VA: 0x256635C
	public static BigInteger GenerateRandom(int bits, RandomNumberGenerator rng) { }

	// RVA: 0x25664E4 Offset: 0x25664E4 VA: 0x25664E4
	public static BigInteger GenerateRandom(int bits) { }

	// RVA: 0x2566550 Offset: 0x2566550 VA: 0x2566550
	public int BitCount() { }

	// RVA: 0x25665D0 Offset: 0x25665D0 VA: 0x25665D0
	public bool TestBit(int bitNum) { }

	[CLSCompliantAttribute] // RVA: 0xD9D488 Offset: 0xD9D488 VA: 0xD9D488
	// RVA: 0x25666A0 Offset: 0x25666A0 VA: 0x25666A0
	public void SetBit(uint bitNum) { }

	[CLSCompliantAttribute] // RVA: 0xD9D49C Offset: 0xD9D49C VA: 0xD9D49C
	// RVA: 0x25666A8 Offset: 0x25666A8 VA: 0x25666A8
	public void SetBit(uint bitNum, bool value) { }

	// RVA: 0x2566710 Offset: 0x2566710 VA: 0x2566710
	public int LowestSetBit() { }

	// RVA: 0x256679C Offset: 0x256679C VA: 0x256679C
	public byte[] GetBytes() { }

	[CLSCompliantAttribute] // RVA: 0xD9D4B0 Offset: 0xD9D4B0 VA: 0xD9D4B0
	// RVA: 0x25652F0 Offset: 0x25652F0 VA: 0x25652F0
	public static bool op_Equality(BigInteger bi1, uint ui) { }

	[CLSCompliantAttribute] // RVA: 0xD9D4C4 Offset: 0xD9D4C4 VA: 0xD9D4C4
	// RVA: 0x25668D8 Offset: 0x25668D8 VA: 0x25668D8
	public static bool op_Inequality(BigInteger bi1, uint ui) { }

	// RVA: 0x2566950 Offset: 0x2566950 VA: 0x2566950
	public static bool op_Equality(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x2566A20 Offset: 0x2566A20 VA: 0x2566A20
	public static bool op_Inequality(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x2566AF0 Offset: 0x2566AF0 VA: 0x2566AF0
	public static bool op_GreaterThan(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x2566B0C Offset: 0x2566B0C VA: 0x2566B0C
	public static bool op_LessThan(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x2566B24 Offset: 0x2566B24 VA: 0x2566B24
	public static bool op_GreaterThanOrEqual(BigInteger bi1, BigInteger bi2) { }

	// RVA: 0x2566B40 Offset: 0x2566B40 VA: 0x2566B40
	public static bool op_LessThanOrEqual(BigInteger bi1, BigInteger bi2) { }

	[CLSCompliantAttribute] // RVA: 0xD9D4D8 Offset: 0xD9D4D8 VA: 0xD9D4D8
	// RVA: 0x2566B5C Offset: 0x2566B5C VA: 0x2566B5C
	public string ToString(uint radix) { }

	[CLSCompliantAttribute] // RVA: 0xD9D4EC Offset: 0xD9D4EC VA: 0xD9D4EC
	// RVA: 0x2566BBC Offset: 0x2566BBC VA: 0x2566BBC
	public string ToString(uint radix, string characterSet) { }

	// RVA: 0x2564F74 Offset: 0x2564F74 VA: 0x2564F74
	private void Normalize() { }

	// RVA: 0x2566E40 Offset: 0x2566E40 VA: 0x2566E40 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2566EA4 Offset: 0x2566EA4 VA: 0x2566EA4 Slot: 3
	public override string ToString() { }

	// RVA: 0x2566EAC Offset: 0x2566EAC VA: 0x2566EAC Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x2567000 Offset: 0x2567000 VA: 0x2567000
	public BigInteger ModInverse(BigInteger modulus) { }

	// RVA: 0x2567528 Offset: 0x2567528 VA: 0x2567528
	public static BigInteger GeneratePseudoPrime(int bits) { }

	// RVA: 0x25675A4 Offset: 0x25675A4 VA: 0x25675A4
	public void Incr2() { }

	// RVA: 0x2567674 Offset: 0x2567674 VA: 0x2567674
	private static void .cctor() { }
}

// Namespace: 
