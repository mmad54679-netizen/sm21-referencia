// namespace: System
// kind: struct
// source: dump.cs lines 51167-51272

public struct SByte : IComparable, IFormattable, IConvertible, IComparable<sbyte>, IEquatable<sbyte> // TypeDefIndex: 296
{
	// Fields
	private sbyte m_value; // 0x0
	public const sbyte MaxValue = 127;
	public const sbyte MinValue = -128;

	// Methods

	// RVA: 0xF495D0 Offset: 0xF495D0 VA: 0xF495D0 Slot: 4
	public int CompareTo(object obj) { }

	// RVA: 0xF495D8 Offset: 0xF495D8 VA: 0xF495D8 Slot: 23
	public int CompareTo(sbyte value) { }

	// RVA: 0xF495E4 Offset: 0xF495E4 VA: 0xF495E4 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF495EC Offset: 0xF495EC VA: 0xF495EC Slot: 24
	public bool Equals(sbyte obj) { }

	// RVA: 0xF495FC Offset: 0xF495FC VA: 0xF495FC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF49608 Offset: 0xF49608 VA: 0xF49608 Slot: 3
	public override string ToString() { }

	// RVA: 0xF4963C Offset: 0xF4963C VA: 0xF4963C Slot: 21
	public string ToString(IFormatProvider provider) { }

	// RVA: 0xF49674 Offset: 0xF49674 VA: 0xF49674 Slot: 5
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0xF496AC Offset: 0xF496AC VA: 0xF496AC
	private string ToString(string format, NumberFormatInfo info) { }

	[CLSCompliantAttribute] // RVA: 0xD9839C Offset: 0xD9839C VA: 0xD9839C
	// RVA: 0x1ECCAA8 Offset: 0x1ECCAA8 VA: 0x1ECCAA8
	public static sbyte Parse(string s, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD983B0 Offset: 0xD983B0 VA: 0xD983B0
	// RVA: 0x1ECCC60 Offset: 0x1ECCC60 VA: 0x1ECCC60
	public static sbyte Parse(string s, NumberStyles style, IFormatProvider provider) { }

	// RVA: 0x1ECCADC Offset: 0x1ECCADC VA: 0x1ECCADC
	private static sbyte Parse(string s, NumberStyles style, NumberFormatInfo info) { }

	[CLSCompliantAttribute] // RVA: 0xD983C4 Offset: 0xD983C4 VA: 0xD983C4
	// RVA: 0x1ECCCB0 Offset: 0x1ECCCB0 VA: 0x1ECCCB0
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out sbyte result) { }

	// RVA: 0x1ECCD08 Offset: 0x1ECCD08 VA: 0x1ECCD08
	private static bool TryParse(string s, NumberStyles style, NumberFormatInfo info, out sbyte result) { }

	// RVA: 0xF496B4 Offset: 0xF496B4 VA: 0xF496B4 Slot: 6
	public TypeCode GetTypeCode() { }

	// RVA: 0xF496BC Offset: 0xF496BC VA: 0xF496BC Slot: 7
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0xF496C4 Offset: 0xF496C4 VA: 0xF496C4 Slot: 8
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0xF496CC Offset: 0xF496CC VA: 0xF496CC Slot: 9
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0xF496D4 Offset: 0xF496D4 VA: 0xF496D4 Slot: 10
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0xF496DC Offset: 0xF496DC VA: 0xF496DC Slot: 11
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0xF496E4 Offset: 0xF496E4 VA: 0xF496E4 Slot: 12
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0xF496EC Offset: 0xF496EC VA: 0xF496EC Slot: 13
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0xF496F4 Offset: 0xF496F4 VA: 0xF496F4 Slot: 14
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0xF496FC Offset: 0xF496FC VA: 0xF496FC Slot: 15
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0xF49704 Offset: 0xF49704 VA: 0xF49704 Slot: 16
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0xF4970C Offset: 0xF4970C VA: 0xF4970C Slot: 17
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0xF49714 Offset: 0xF49714 VA: 0xF49714 Slot: 18
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0xF4971C Offset: 0xF4971C VA: 0xF4971C Slot: 19
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0xF49724 Offset: 0xF49724 VA: 0xF49724 Slot: 20
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0xF49730 Offset: 0xF49730 VA: 0xF49730 Slot: 22
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }
}

// Namespace: System
[AttributeUsageAttribute] // RVA: 0xD8E1A4 Offset: 0xD8E1A4 VA: 0xD8E1A4
[ComVisibleAttribute] // RVA: 0xD8E1A4 Offset: 0xD8E1A4 VA: 0xD8E1A4
