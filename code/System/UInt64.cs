// namespace: System
// kind: struct
// source: dump.cs lines 53856-53959

public struct UInt64 : IComparable, IFormattable, IConvertible, IComparable<ulong>, IEquatable<ulong> // TypeDefIndex: 328
{
	// Fields
	private ulong m_value; // 0x0
	public const ulong MaxValue = 18446744073709551615;
	public const ulong MinValue = 0;

	// Methods

	// RVA: 0xF5F8C0 Offset: 0xF5F8C0 VA: 0xF5F8C0 Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0xF5F8C8 Offset: 0xF5F8C8 VA: 0xF5F8C8 Slot: 23
	public int CompareTo(ulong value) { }

	// RVA: 0xF5F8DC Offset: 0xF5F8DC VA: 0xF5F8DC Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF5F8E4 Offset: 0xF5F8E4 VA: 0xF5F8E4 Slot: 24
	public bool Equals(ulong obj) { }

	// RVA: 0xF5F8F4 Offset: 0xF5F8F4 VA: 0xF5F8F4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF5F900 Offset: 0xF5F900 VA: 0xF5F900 Slot: 3
	public override string ToString() { }

	// RVA: 0xF5F934 Offset: 0xF5F934 VA: 0xF5F934 Slot: 21
	public string ToString(IFormatProvider provider) { }

	// RVA: 0xF5F96C Offset: 0xF5F96C VA: 0xF5F96C
	public string ToString(string format) { }

	// RVA: 0xF5F9A4 Offset: 0xF5F9A4 VA: 0xF5F9A4 Slot: 5
	public string ToString(string format, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD986AC Offset: 0xD986AC VA: 0xD986AC
	// RVA: 0x28540F4 Offset: 0x28540F4 VA: 0x28540F4
	public static ulong Parse(string s) { }

	[CLSCompliantAttribute] // RVA: 0xD986C0 Offset: 0xD986C0 VA: 0xD986C0
	// RVA: 0x2854128 Offset: 0x2854128 VA: 0x2854128
	public static ulong Parse(string s, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD986D4 Offset: 0xD986D4 VA: 0xD986D4
	// RVA: 0x2854160 Offset: 0x2854160 VA: 0x2854160
	public static ulong Parse(string s, NumberStyles style, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD986E8 Offset: 0xD986E8 VA: 0xD986E8
	// RVA: 0x28541B4 Offset: 0x28541B4 VA: 0x28541B4
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out ulong result) { }

	// RVA: 0xF5F9E0 Offset: 0xF5F9E0 VA: 0xF5F9E0 Slot: 6
	public TypeCode GetTypeCode() { }

	// RVA: 0xF5F9E8 Offset: 0xF5F9E8 VA: 0xF5F9E8 Slot: 7
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0xF5F9F0 Offset: 0xF5F9F0 VA: 0xF5F9F0 Slot: 8
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0xF5F9F8 Offset: 0xF5F9F8 VA: 0xF5F9F8 Slot: 9
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0xF5FA00 Offset: 0xF5FA00 VA: 0xF5FA00 Slot: 10
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0xF5FA08 Offset: 0xF5FA08 VA: 0xF5FA08 Slot: 11
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0xF5FA10 Offset: 0xF5FA10 VA: 0xF5FA10 Slot: 12
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0xF5FA18 Offset: 0xF5FA18 VA: 0xF5FA18 Slot: 13
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0xF5FA20 Offset: 0xF5FA20 VA: 0xF5FA20 Slot: 14
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0xF5FA28 Offset: 0xF5FA28 VA: 0xF5FA28 Slot: 15
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0xF5FA30 Offset: 0xF5FA30 VA: 0xF5FA30 Slot: 16
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0xF5FA38 Offset: 0xF5FA38 VA: 0xF5FA38 Slot: 17
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0xF5FA40 Offset: 0xF5FA40 VA: 0xF5FA40 Slot: 18
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0xF5FA48 Offset: 0xF5FA48 VA: 0xF5FA48 Slot: 19
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0xF5FA50 Offset: 0xF5FA50 VA: 0xF5FA50 Slot: 20
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0xF5FA5C Offset: 0xF5FA5C VA: 0xF5FA5C Slot: 22
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8E62C Offset: 0xD8E62C VA: 0xD8E62C
[Serializable]
