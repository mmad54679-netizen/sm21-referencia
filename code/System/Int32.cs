// namespace: System
// kind: struct
// source: dump.cs lines 49378-49483

public struct Int32 : IComparable, IFormattable, IConvertible, IComparable<int>, IEquatable<int> // TypeDefIndex: 259
{
	// Fields
	internal int m_value; // 0x0
	public const int MaxValue = 2147483647;
	public const int MinValue = -2147483648;

	// Methods

	// RVA: 0xF49F00 Offset: 0xF49F00 VA: 0xF49F00 Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0xF49F08 Offset: 0xF49F08 VA: 0xF49F08 Slot: 23
	public int CompareTo(int value) { }

	// RVA: 0xF49F1C Offset: 0xF49F1C VA: 0xF49F1C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF49F24 Offset: 0xF49F24 VA: 0xF49F24 Slot: 24
	public bool Equals(int obj) { }

	// RVA: 0xF49F34 Offset: 0xF49F34 VA: 0xF49F34 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF49F3C Offset: 0xF49F3C VA: 0xF49F3C Slot: 3
	public override string ToString() { }

	// RVA: 0xF49F70 Offset: 0xF49F70 VA: 0xF49F70
	public string ToString(string format) { }

	// RVA: 0xF49FA8 Offset: 0xF49FA8 VA: 0xF49FA8 Slot: 21
	public string ToString(IFormatProvider provider) { }

	// RVA: 0xF49FE0 Offset: 0xF49FE0 VA: 0xF49FE0 Slot: 5
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x1FA4F80 Offset: 0x1FA4F80 VA: 0x1FA4F80
	public static int Parse(string s) { }

	// RVA: 0x1FA4FB4 Offset: 0x1FA4FB4 VA: 0x1FA4FB4
	public static int Parse(string s, NumberStyles style) { }

	// RVA: 0x1FA4FF8 Offset: 0x1FA4FF8 VA: 0x1FA4FF8
	public static int Parse(string s, IFormatProvider provider) { }

	// RVA: 0x1FA5030 Offset: 0x1FA5030 VA: 0x1FA5030
	public static int Parse(string s, NumberStyles style, IFormatProvider provider) { }

	// RVA: 0x1FA5084 Offset: 0x1FA5084 VA: 0x1FA5084
	public static bool TryParse(string s, out int result) { }

	// RVA: 0x1FA50C0 Offset: 0x1FA50C0 VA: 0x1FA50C0
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out int result) { }

	// RVA: 0xF4A01C Offset: 0xF4A01C VA: 0xF4A01C Slot: 6
	public TypeCode GetTypeCode() { }

	// RVA: 0xF4A024 Offset: 0xF4A024 VA: 0xF4A024 Slot: 7
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0xF4A02C Offset: 0xF4A02C VA: 0xF4A02C Slot: 8
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0xF4A034 Offset: 0xF4A034 VA: 0xF4A034 Slot: 9
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0xF4A03C Offset: 0xF4A03C VA: 0xF4A03C Slot: 10
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0xF4A044 Offset: 0xF4A044 VA: 0xF4A044 Slot: 11
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0xF4A04C Offset: 0xF4A04C VA: 0xF4A04C Slot: 12
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0xF4A054 Offset: 0xF4A054 VA: 0xF4A054 Slot: 13
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0xF4A05C Offset: 0xF4A05C VA: 0xF4A05C Slot: 14
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0xF4A064 Offset: 0xF4A064 VA: 0xF4A064 Slot: 15
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0xF4A06C Offset: 0xF4A06C VA: 0xF4A06C Slot: 16
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0xF4A074 Offset: 0xF4A074 VA: 0xF4A074 Slot: 17
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0xF4A07C Offset: 0xF4A07C VA: 0xF4A07C Slot: 18
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0xF4A084 Offset: 0xF4A084 VA: 0xF4A084 Slot: 19
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0xF4A08C Offset: 0xF4A08C VA: 0xF4A08C Slot: 20
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0xF4A098 Offset: 0xF4A098 VA: 0xF4A098 Slot: 22
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8DE1C Offset: 0xD8DE1C VA: 0xD8DE1C
[Serializable]
