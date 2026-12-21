// namespace: System.Numerics
// kind: struct
// source: dump.cs lines 308413-308628

public struct BigInteger : IFormattable, IComparable, IComparable<BigInteger>, IEquatable<BigInteger> // TypeDefIndex: 4994
{
	// Fields
	internal readonly int _sign; // 0x0
	internal readonly uint[] _bits; // 0x8
	private static readonly BigInteger s_bnMinInt; // 0x0
	private static readonly BigInteger s_bnOneInt; // 0x10
	private static readonly BigInteger s_bnZeroInt; // 0x20
	private static readonly BigInteger s_bnMinusOneInt; // 0x30
	private static readonly byte[] s_success; // 0x40

	// Properties
	public static BigInteger Zero { get; }
	public bool IsZero { get; }

	// Methods

	// RVA: 0xF67D0C Offset: 0xF67D0C VA: 0xF67D0C
	public void .ctor(int value) { }

	[CLSCompliantAttribute] // RVA: 0xDF3A04 Offset: 0xDF3A04 VA: 0xDF3A04
	// RVA: 0xF67D14 Offset: 0xF67D14 VA: 0xF67D14
	public void .ctor(uint value) { }

	// RVA: 0xF67D1C Offset: 0xF67D1C VA: 0xF67D1C
	public void .ctor(long value) { }

	[CLSCompliantAttribute] // RVA: 0xDF3A18 Offset: 0xDF3A18 VA: 0xDF3A18
	// RVA: 0xF67D24 Offset: 0xF67D24 VA: 0xF67D24
	public void .ctor(ulong value) { }

	// RVA: 0xF67D2C Offset: 0xF67D2C VA: 0xF67D2C
	public void .ctor(float value) { }

	// RVA: 0xF67D38 Offset: 0xF67D38 VA: 0xF67D38
	public void .ctor(double value) { }

	// RVA: 0xF67D40 Offset: 0xF67D40 VA: 0xF67D40
	public void .ctor(Decimal value) { }

	[CLSCompliantAttribute] // RVA: 0xDF3A2C Offset: 0xDF3A2C VA: 0xDF3A2C
	// RVA: 0xF67D48 Offset: 0xF67D48 VA: 0xF67D48
	public void .ctor(byte[] value) { }

	// RVA: 0xF67D50 Offset: 0xF67D50 VA: 0xF67D50
	public void .ctor(ReadOnlySpan<byte> value) { }

	// RVA: 0xF67D84 Offset: 0xF67D84 VA: 0xF67D84
	internal void .ctor(int n, uint[] rgu) { }

	// RVA: 0xF67D90 Offset: 0xF67D90 VA: 0xF67D90
	internal void .ctor(uint[] value, bool negative) { }

	// RVA: 0x2B448B0 Offset: 0x2B448B0 VA: 0x2B448B0
	public static BigInteger get_Zero() { }

	// RVA: 0xF67D9C Offset: 0xF67D9C VA: 0xF67D9C
	public bool get_IsZero() { }

	// RVA: 0x2B44928 Offset: 0x2B44928 VA: 0x2B44928
	public static BigInteger Parse(string value, IFormatProvider provider) { }

	// RVA: 0x2B449C0 Offset: 0x2B449C0 VA: 0x2B449C0
	public static BigInteger Parse(string value, NumberStyles style, IFormatProvider provider) { }

	// RVA: 0xF67DAC Offset: 0xF67DAC VA: 0xF67DAC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF67DB4 Offset: 0xF67DB4 VA: 0xF67DB4 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF67DBC Offset: 0xF67DBC VA: 0xF67DBC
	public bool Equals(long other) { }

	// RVA: 0xF67DC4 Offset: 0xF67DC4 VA: 0xF67DC4 Slot: 7
	public bool Equals(BigInteger other) { }

	// RVA: 0xF67DCC Offset: 0xF67DCC VA: 0xF67DCC
	public int CompareTo(long other) { }

	// RVA: 0xF67DD4 Offset: 0xF67DD4 VA: 0xF67DD4 Slot: 6
	public int CompareTo(BigInteger other) { }

	// RVA: 0xF67DDC Offset: 0xF67DDC VA: 0xF67DDC Slot: 5
	public int CompareTo(object obj) { }

	// RVA: 0xF67DE4 Offset: 0xF67DE4 VA: 0xF67DE4
	public byte[] ToByteArray() { }

	// RVA: 0xF67E1C Offset: 0xF67E1C VA: 0xF67E1C
	private byte[] TryGetBytes(BigInteger.GetBytesMode mode, Span<byte> destination, ref int bytesWritten) { }

	// RVA: 0xF67E50 Offset: 0xF67E50 VA: 0xF67E50 Slot: 3
	public override string ToString() { }

	// RVA: 0xF67E84 Offset: 0xF67E84 VA: 0xF67E84
	public string ToString(IFormatProvider provider) { }

	// RVA: 0xF67EBC Offset: 0xF67EBC VA: 0xF67EBC Slot: 4
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x2B45CF0 Offset: 0x2B45CF0 VA: 0x2B45CF0
	private static BigInteger Add(uint[] leftBits, int leftSign, uint[] rightBits, int rightSign) { }

	// RVA: 0x2B460AC Offset: 0x2B460AC VA: 0x2B460AC
	public static BigInteger op_Subtraction(BigInteger left, BigInteger right) { }

	// RVA: 0x2B46174 Offset: 0x2B46174 VA: 0x2B46174
	private static BigInteger Subtract(uint[] leftBits, int leftSign, uint[] rightBits, int rightSign) { }

	// RVA: 0x2B465AC Offset: 0x2B465AC VA: 0x2B465AC
	public static BigInteger op_Implicit(byte value) { }

	[CLSCompliantAttribute] // RVA: 0xDF3A40 Offset: 0xDF3A40 VA: 0xDF3A40
	// RVA: 0x2B465D8 Offset: 0x2B465D8 VA: 0x2B465D8
	public static BigInteger op_Implicit(sbyte value) { }

	// RVA: 0x2B46604 Offset: 0x2B46604 VA: 0x2B46604
	public static BigInteger op_Implicit(short value) { }

	[CLSCompliantAttribute] // RVA: 0xDF3A54 Offset: 0xDF3A54 VA: 0xDF3A54
	// RVA: 0x2B46630 Offset: 0x2B46630 VA: 0x2B46630
	public static BigInteger op_Implicit(ushort value) { }

	// RVA: 0x2B4665C Offset: 0x2B4665C VA: 0x2B4665C
	public static BigInteger op_Implicit(int value) { }

	[CLSCompliantAttribute] // RVA: 0xDF3A68 Offset: 0xDF3A68 VA: 0xDF3A68
	// RVA: 0x2B46688 Offset: 0x2B46688 VA: 0x2B46688
	public static BigInteger op_Implicit(uint value) { }

	// RVA: 0x2B45E70 Offset: 0x2B45E70 VA: 0x2B45E70
	public static BigInteger op_Implicit(long value) { }

	[CLSCompliantAttribute] // RVA: 0xDF3A7C Offset: 0xDF3A7C VA: 0xDF3A7C
	// RVA: 0x2B43F38 Offset: 0x2B43F38 VA: 0x2B43F38
	public static BigInteger op_Implicit(ulong value) { }

	// RVA: 0x2B466B4 Offset: 0x2B466B4 VA: 0x2B466B4
	public static byte op_Explicit(BigInteger value) { }

	[CLSCompliantAttribute] // RVA: 0xDF3A90 Offset: 0xDF3A90 VA: 0xDF3A90
	// RVA: 0x2B46830 Offset: 0x2B46830 VA: 0x2B46830
	public static sbyte op_Explicit(BigInteger value) { }

	// RVA: 0x2B468C4 Offset: 0x2B468C4 VA: 0x2B468C4
	public static short op_Explicit(BigInteger value) { }

	[CLSCompliantAttribute] // RVA: 0xDF3AA4 Offset: 0xDF3AA4 VA: 0xDF3AA4
	// RVA: 0x2B46958 Offset: 0x2B46958 VA: 0x2B46958
	public static ushort op_Explicit(BigInteger value) { }

	// RVA: 0x2B46748 Offset: 0x2B46748 VA: 0x2B46748
	public static int op_Explicit(BigInteger value) { }

	[CLSCompliantAttribute] // RVA: 0xDF3AB8 Offset: 0xDF3AB8 VA: 0xDF3AB8
	// RVA: 0x2B469EC Offset: 0x2B469EC VA: 0x2B469EC
	public static uint op_Explicit(BigInteger value) { }

	// RVA: 0x2B46AA0 Offset: 0x2B46AA0 VA: 0x2B46AA0
	public static long op_Explicit(BigInteger value) { }

	[CLSCompliantAttribute] // RVA: 0xDF3ACC Offset: 0xDF3ACC VA: 0xDF3ACC
	// RVA: 0x2B46B8C Offset: 0x2B46B8C VA: 0x2B46B8C
	public static ulong op_Explicit(BigInteger value) { }

	// RVA: 0x2B46C50 Offset: 0x2B46C50 VA: 0x2B46C50
	public static float op_Explicit(BigInteger value) { }

	// RVA: 0x2B46CCC Offset: 0x2B46CCC VA: 0x2B46CCC
	public static double op_Explicit(BigInteger value) { }

	// RVA: 0x2B46F08 Offset: 0x2B46F08 VA: 0x2B46F08
	public static Decimal op_Explicit(BigInteger value) { }

	// RVA: 0x2B47058 Offset: 0x2B47058 VA: 0x2B47058
	public static BigInteger op_UnaryNegation(BigInteger value) { }

	// RVA: 0x2B47060 Offset: 0x2B47060 VA: 0x2B47060
	public static BigInteger op_Addition(BigInteger left, BigInteger right) { }

	// RVA: 0x2B47128 Offset: 0x2B47128 VA: 0x2B47128
	public static BigInteger op_Multiply(BigInteger left, BigInteger right) { }

	// RVA: 0x2B47594 Offset: 0x2B47594 VA: 0x2B47594
	public static bool op_LessThanOrEqual(BigInteger left, BigInteger right) { }

	// RVA: 0x2B475C8 Offset: 0x2B475C8 VA: 0x2B475C8
	public static bool op_Inequality(BigInteger left, BigInteger right) { }

	// RVA: 0x2B475FC Offset: 0x2B475FC VA: 0x2B475FC
	public static bool op_LessThan(BigInteger left, long right) { }

	// RVA: 0x2B47628 Offset: 0x2B47628 VA: 0x2B47628
	public static bool op_LessThanOrEqual(BigInteger left, long right) { }

	// RVA: 0x2B47658 Offset: 0x2B47658 VA: 0x2B47658
	public static bool op_Equality(BigInteger left, long right) { }

	// RVA: 0x2B47684 Offset: 0x2B47684 VA: 0x2B47684
	public static bool op_Inequality(BigInteger left, long right) { }

	// RVA: 0x2B476B4 Offset: 0x2B476B4 VA: 0x2B476B4
	public static bool op_LessThan(long left, BigInteger right) { }

	// RVA: 0x2B476E8 Offset: 0x2B476E8 VA: 0x2B476E8
	public static bool op_LessThanOrEqual(long left, BigInteger right) { }

	// RVA: 0x2B44CF8 Offset: 0x2B44CF8 VA: 0x2B44CF8
	internal static int GetDiffLength(uint[] rgu1, uint[] rgu2, int cu) { }

	// RVA: 0x2B4771C Offset: 0x2B4771C VA: 0x2B4771C
	private static void .cctor() { }
}

// Namespace: 
