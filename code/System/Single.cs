// namespace: System
// kind: struct
// source: dump.cs lines 51306-51434

public struct Single : IComparable, IFormattable, IConvertible, IComparable<float>, IEquatable<float> // TypeDefIndex: 299
{
	// Fields
	internal float m_value; // 0x0
	public const float MinValue = -3.4028235E+38;
	public const float Epsilon = 1E-45;
	public const float MaxValue = 3.4028235E+38;
	public const float PositiveInfinity = Infinity;
	public const float NegativeInfinity = -Infinity;
	public const float NaN = NaN;

	// Methods

	// RVA: 0x207D110 Offset: 0x207D110 VA: 0x207D110
	public static bool IsInfinity(float f) { }

	// RVA: 0x207D128 Offset: 0x207D128 VA: 0x207D128
	public static bool IsPositiveInfinity(float f) { }

	// RVA: 0x207D13C Offset: 0x207D13C VA: 0x207D13C
	public static bool IsNegativeInfinity(float f) { }

	[ReliabilityContractAttribute] // RVA: 0xD983D8 Offset: 0xD983D8 VA: 0xD983D8
	// RVA: 0x207D14C Offset: 0x207D14C VA: 0x207D14C
	public static bool IsNaN(float f) { }

	// RVA: 0x207D164 Offset: 0x207D164 VA: 0x207D164
	public static bool IsFinite(float f) { }

	// RVA: 0xF4BAE4 Offset: 0xF4BAE4 VA: 0xF4BAE4 Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0xF4BAEC Offset: 0xF4BAEC VA: 0xF4BAEC Slot: 23
	public int CompareTo(float value) { }

	// RVA: 0xF4BB48 Offset: 0xF4BB48 VA: 0xF4BB48 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF4BB50 Offset: 0xF4BB50 VA: 0xF4BB50 Slot: 24
	public bool Equals(float obj) { }

	// RVA: 0xF4BB9C Offset: 0xF4BB9C VA: 0xF4BB9C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF4BBB0 Offset: 0xF4BBB0 VA: 0xF4BBB0 Slot: 3
	public override string ToString() { }

	// RVA: 0xF4BBE4 Offset: 0xF4BBE4 VA: 0xF4BBE4 Slot: 21
	public string ToString(IFormatProvider provider) { }

	// RVA: 0xF4BC1C Offset: 0xF4BC1C VA: 0xF4BC1C
	public string ToString(string format) { }

	// RVA: 0xF4BC5C Offset: 0xF4BC5C VA: 0xF4BC5C Slot: 5
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x207D4FC Offset: 0x207D4FC VA: 0x207D4FC
	public static float Parse(string s) { }

	// RVA: 0x207D538 Offset: 0x207D538 VA: 0x207D538
	public static float Parse(string s, IFormatProvider provider) { }

	// RVA: 0x207D570 Offset: 0x207D570 VA: 0x207D570
	public static float Parse(string s, NumberStyles style, IFormatProvider provider) { }

	// RVA: 0x207D530 Offset: 0x207D530 VA: 0x207D530
	private static float Parse(string s, NumberStyles style, NumberFormatInfo info) { }

	// RVA: 0x207D5C4 Offset: 0x207D5C4 VA: 0x207D5C4
	public static bool TryParse(string s, out float result) { }

	// RVA: 0x207D6B4 Offset: 0x207D6B4 VA: 0x207D6B4
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out float result) { }

	// RVA: 0x207D5FC Offset: 0x207D5FC VA: 0x207D5FC
	private static bool TryParse(string s, NumberStyles style, NumberFormatInfo info, out float result) { }

	// RVA: 0xF4BCA0 Offset: 0xF4BCA0 VA: 0xF4BCA0 Slot: 6
	public TypeCode GetTypeCode() { }

	// RVA: 0xF4BCA8 Offset: 0xF4BCA8 VA: 0xF4BCA8 Slot: 7
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0xF4BCB0 Offset: 0xF4BCB0 VA: 0xF4BCB0 Slot: 8
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0xF4BCBC Offset: 0xF4BCBC VA: 0xF4BCBC Slot: 9
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0xF4BCC4 Offset: 0xF4BCC4 VA: 0xF4BCC4 Slot: 10
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0xF4BCCC Offset: 0xF4BCCC VA: 0xF4BCCC Slot: 11
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0xF4BCD4 Offset: 0xF4BCD4 VA: 0xF4BCD4 Slot: 12
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0xF4BCDC Offset: 0xF4BCDC VA: 0xF4BCDC Slot: 13
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0xF4BCE4 Offset: 0xF4BCE4 VA: 0xF4BCE4 Slot: 14
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0xF4BCEC Offset: 0xF4BCEC VA: 0xF4BCEC Slot: 15
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0xF4BCF4 Offset: 0xF4BCF4 VA: 0xF4BCF4 Slot: 16
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0xF4BCFC Offset: 0xF4BCFC VA: 0xF4BCFC Slot: 17
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0xF4BD04 Offset: 0xF4BD04 VA: 0xF4BD04 Slot: 18
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0xF4BD0C Offset: 0xF4BD0C VA: 0xF4BD0C Slot: 19
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0xF4BD14 Offset: 0xF4BD14 VA: 0xF4BD14 Slot: 20
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0xF4BD20 Offset: 0xF4BD20 VA: 0xF4BD20 Slot: 22
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8E200 Offset: 0xD8E200 VA: 0xD8E200
[Serializable]
