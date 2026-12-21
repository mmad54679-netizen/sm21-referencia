// namespace: System
// kind: struct
// source: dump.cs lines 49484-49583

public struct Int64 : IComparable, IFormattable, IConvertible, IComparable<long>, IEquatable<long> // TypeDefIndex: 260
{
	// Fields
	internal long m_value; // 0x0
	public const long MaxValue = 9223372036854775807;
	public const long MinValue = -9223372036854775808;

	// Methods

	// RVA: 0xF4A0A0 Offset: 0xF4A0A0 VA: 0xF4A0A0 Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0xF4A0A8 Offset: 0xF4A0A8 VA: 0xF4A0A8 Slot: 23
	public int CompareTo(long value) { }

	// RVA: 0xF4A0BC Offset: 0xF4A0BC VA: 0xF4A0BC Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF4A0C4 Offset: 0xF4A0C4 VA: 0xF4A0C4 Slot: 24
	public bool Equals(long obj) { }

	// RVA: 0xF4A0D4 Offset: 0xF4A0D4 VA: 0xF4A0D4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF4A0E0 Offset: 0xF4A0E0 VA: 0xF4A0E0 Slot: 3
	public override string ToString() { }

	// RVA: 0xF4A114 Offset: 0xF4A114 VA: 0xF4A114 Slot: 21
	public string ToString(IFormatProvider provider) { }

	// RVA: 0xF4A14C Offset: 0xF4A14C VA: 0xF4A14C Slot: 5
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x1FA5A28 Offset: 0x1FA5A28 VA: 0x1FA5A28
	public static long Parse(string s) { }

	// RVA: 0x1FA5A5C Offset: 0x1FA5A5C VA: 0x1FA5A5C
	public static long Parse(string s, IFormatProvider provider) { }

	// RVA: 0x1FA5A94 Offset: 0x1FA5A94 VA: 0x1FA5A94
	public static long Parse(string s, NumberStyles style, IFormatProvider provider) { }

	// RVA: 0x1FA5AE8 Offset: 0x1FA5AE8 VA: 0x1FA5AE8
	public static bool TryParse(string s, out long result) { }

	// RVA: 0x1FA5B24 Offset: 0x1FA5B24 VA: 0x1FA5B24
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out long result) { }

	// RVA: 0xF4A188 Offset: 0xF4A188 VA: 0xF4A188 Slot: 6
	public TypeCode GetTypeCode() { }

	// RVA: 0xF4A190 Offset: 0xF4A190 VA: 0xF4A190 Slot: 7
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0xF4A198 Offset: 0xF4A198 VA: 0xF4A198 Slot: 8
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0xF4A1A0 Offset: 0xF4A1A0 VA: 0xF4A1A0 Slot: 9
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0xF4A1A8 Offset: 0xF4A1A8 VA: 0xF4A1A8 Slot: 10
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0xF4A1B0 Offset: 0xF4A1B0 VA: 0xF4A1B0 Slot: 11
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0xF4A1B8 Offset: 0xF4A1B8 VA: 0xF4A1B8 Slot: 12
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0xF4A1C0 Offset: 0xF4A1C0 VA: 0xF4A1C0 Slot: 13
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0xF4A1C8 Offset: 0xF4A1C8 VA: 0xF4A1C8 Slot: 14
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0xF4A1D0 Offset: 0xF4A1D0 VA: 0xF4A1D0 Slot: 15
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0xF4A1D8 Offset: 0xF4A1D8 VA: 0xF4A1D8 Slot: 16
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0xF4A1E0 Offset: 0xF4A1E0 VA: 0xF4A1E0 Slot: 17
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0xF4A1E8 Offset: 0xF4A1E8 VA: 0xF4A1E8 Slot: 18
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0xF4A1F0 Offset: 0xF4A1F0 VA: 0xF4A1F0 Slot: 19
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0xF4A1F8 Offset: 0xF4A1F8 VA: 0xF4A1F8 Slot: 20
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0xF4A204 Offset: 0xF4A204 VA: 0xF4A204 Slot: 22
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8DE30 Offset: 0xD8DE30 VA: 0xD8DE30
[Serializable]
