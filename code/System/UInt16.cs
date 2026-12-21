// namespace: System
// kind: struct
// source: dump.cs lines 53644-53750

public struct UInt16 : IComparable, IFormattable, IConvertible, IComparable<ushort>, IEquatable<ushort> // TypeDefIndex: 326
{
	// Fields
	private ushort m_value; // 0x0
	public const ushort MaxValue = 65535;
	public const ushort MinValue = 0;

	// Methods

	// RVA: 0xF5F588 Offset: 0xF5F588 VA: 0xF5F588 Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0xF5F590 Offset: 0xF5F590 VA: 0xF5F590 Slot: 23
	public int CompareTo(ushort value) { }

	// RVA: 0xF5F59C Offset: 0xF5F59C VA: 0xF5F59C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF5F5A4 Offset: 0xF5F5A4 VA: 0xF5F5A4 Slot: 24
	public bool Equals(ushort obj) { }

	// RVA: 0xF5F5B4 Offset: 0xF5F5B4 VA: 0xF5F5B4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF5F5BC Offset: 0xF5F5BC VA: 0xF5F5BC Slot: 3
	public override string ToString() { }

	// RVA: 0xF5F5F0 Offset: 0xF5F5F0 VA: 0xF5F5F0 Slot: 21
	public string ToString(IFormatProvider provider) { }

	// RVA: 0xF5F628 Offset: 0xF5F628 VA: 0xF5F628
	public string ToString(string format) { }

	// RVA: 0xF5F660 Offset: 0xF5F660 VA: 0xF5F660 Slot: 5
	public string ToString(string format, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD98620 Offset: 0xD98620 VA: 0xD98620
	// RVA: 0x2852A6C Offset: 0x2852A6C VA: 0x2852A6C
	public static ushort Parse(string s, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD98634 Offset: 0xD98634 VA: 0xD98634
	// RVA: 0x2852C14 Offset: 0x2852C14 VA: 0x2852C14
	public static ushort Parse(string s, NumberStyles style, IFormatProvider provider) { }

	// RVA: 0x2852AA0 Offset: 0x2852AA0 VA: 0x2852AA0
	private static ushort Parse(string s, NumberStyles style, NumberFormatInfo info) { }

	[CLSCompliantAttribute] // RVA: 0xD98648 Offset: 0xD98648 VA: 0xD98648
	// RVA: 0x2852C64 Offset: 0x2852C64 VA: 0x2852C64
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out ushort result) { }

	// RVA: 0x2852CFC Offset: 0x2852CFC VA: 0x2852CFC
	private static bool TryParse(string s, NumberStyles style, NumberFormatInfo info, out ushort result) { }

	// RVA: 0xF5F69C Offset: 0xF5F69C VA: 0xF5F69C Slot: 6
	public TypeCode GetTypeCode() { }

	// RVA: 0xF5F6A4 Offset: 0xF5F6A4 VA: 0xF5F6A4 Slot: 7
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0xF5F6AC Offset: 0xF5F6AC VA: 0xF5F6AC Slot: 8
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0xF5F6B4 Offset: 0xF5F6B4 VA: 0xF5F6B4 Slot: 9
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0xF5F6BC Offset: 0xF5F6BC VA: 0xF5F6BC Slot: 10
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0xF5F6C4 Offset: 0xF5F6C4 VA: 0xF5F6C4 Slot: 11
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0xF5F6CC Offset: 0xF5F6CC VA: 0xF5F6CC Slot: 12
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0xF5F6D4 Offset: 0xF5F6D4 VA: 0xF5F6D4 Slot: 13
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0xF5F6DC Offset: 0xF5F6DC VA: 0xF5F6DC Slot: 14
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0xF5F6E4 Offset: 0xF5F6E4 VA: 0xF5F6E4 Slot: 15
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0xF5F6EC Offset: 0xF5F6EC VA: 0xF5F6EC Slot: 16
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0xF5F6F4 Offset: 0xF5F6F4 VA: 0xF5F6F4 Slot: 17
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0xF5F6FC Offset: 0xF5F6FC VA: 0xF5F6FC Slot: 18
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0xF5F704 Offset: 0xF5F704 VA: 0xF5F704 Slot: 19
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0xF5F70C Offset: 0xF5F70C VA: 0xF5F70C Slot: 20
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0xF5F718 Offset: 0xF5F718 VA: 0xF5F718 Slot: 22
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8E5AC Offset: 0xD8E5AC VA: 0xD8E5AC
[CLSCompliantAttribute] // RVA: 0xD8E5AC Offset: 0xD8E5AC VA: 0xD8E5AC
[Serializable]
