// namespace: System
// kind: struct
// source: dump.cs lines 44682-44790

public struct Byte : IComparable, IFormattable, IConvertible, IComparable<byte>, IEquatable<byte> // TypeDefIndex: 181
{
	// Fields
	private byte m_value; // 0x0
	public const byte MaxValue = 255;
	public const byte MinValue = 0;

	// Methods

	// RVA: 0xF4AF98 Offset: 0xF4AF98 VA: 0xF4AF98 Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0xF4AFA0 Offset: 0xF4AFA0 VA: 0xF4AFA0 Slot: 23
	public int CompareTo(byte value) { }

	// RVA: 0xF4AFAC Offset: 0xF4AFAC VA: 0xF4AFAC Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF4AFB4 Offset: 0xF4AFB4 VA: 0xF4AFB4 Slot: 24
	public bool Equals(byte obj) { }

	// RVA: 0xF4AFC4 Offset: 0xF4AFC4 VA: 0xF4AFC4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1FFD980 Offset: 0x1FFD980 VA: 0x1FFD980
	public static byte Parse(string s) { }

	// RVA: 0x1FFDB24 Offset: 0x1FFDB24 VA: 0x1FFDB24
	public static byte Parse(string s, NumberStyles style) { }

	// RVA: 0x1FFDB64 Offset: 0x1FFDB64 VA: 0x1FFDB64
	public static byte Parse(string s, IFormatProvider provider) { }

	// RVA: 0x1FFDB98 Offset: 0x1FFDB98 VA: 0x1FFDB98
	public static byte Parse(string s, NumberStyles style, IFormatProvider provider) { }

	// RVA: 0x1FFD9B0 Offset: 0x1FFD9B0 VA: 0x1FFD9B0
	private static byte Parse(string s, NumberStyles style, NumberFormatInfo info) { }

	// RVA: 0x1FFDBE8 Offset: 0x1FFDBE8 VA: 0x1FFDBE8
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out byte result) { }

	// RVA: 0x1FFDC40 Offset: 0x1FFDC40 VA: 0x1FFDC40
	private static bool TryParse(string s, NumberStyles style, NumberFormatInfo info, out byte result) { }

	// RVA: 0xF4AFCC Offset: 0xF4AFCC VA: 0xF4AFCC Slot: 3
	public override string ToString() { }

	// RVA: 0xF4B000 Offset: 0xF4B000 VA: 0xF4B000
	public string ToString(string format) { }

	// RVA: 0xF4B038 Offset: 0xF4B038 VA: 0xF4B038 Slot: 21
	public string ToString(IFormatProvider provider) { }

	// RVA: 0xF4B070 Offset: 0xF4B070 VA: 0xF4B070 Slot: 5
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0xF4B0AC Offset: 0xF4B0AC VA: 0xF4B0AC Slot: 6
	public TypeCode GetTypeCode() { }

	// RVA: 0xF4B0B4 Offset: 0xF4B0B4 VA: 0xF4B0B4 Slot: 7
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0xF4B0BC Offset: 0xF4B0BC VA: 0xF4B0BC Slot: 8
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0xF4B0C4 Offset: 0xF4B0C4 VA: 0xF4B0C4 Slot: 9
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0xF4B0CC Offset: 0xF4B0CC VA: 0xF4B0CC Slot: 10
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0xF4B0D4 Offset: 0xF4B0D4 VA: 0xF4B0D4 Slot: 11
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0xF4B0DC Offset: 0xF4B0DC VA: 0xF4B0DC Slot: 12
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0xF4B0E4 Offset: 0xF4B0E4 VA: 0xF4B0E4 Slot: 13
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0xF4B0EC Offset: 0xF4B0EC VA: 0xF4B0EC Slot: 14
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0xF4B0F4 Offset: 0xF4B0F4 VA: 0xF4B0F4 Slot: 15
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0xF4B0FC Offset: 0xF4B0FC VA: 0xF4B0FC Slot: 16
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0xF4B104 Offset: 0xF4B104 VA: 0xF4B104 Slot: 17
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0xF4B10C Offset: 0xF4B10C VA: 0xF4B10C Slot: 18
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0xF4B114 Offset: 0xF4B114 VA: 0xF4B114 Slot: 19
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0xF4B11C Offset: 0xF4B11C VA: 0xF4B11C Slot: 20
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0xF4B128 Offset: 0xF4B128 VA: 0xF4B128 Slot: 22
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8D964 Offset: 0xD8D964 VA: 0xD8D964
[Serializable]
