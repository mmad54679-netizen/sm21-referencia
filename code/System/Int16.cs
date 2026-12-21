// namespace: System
// kind: struct
// source: dump.cs lines 49272-49377

public struct Int16 : IComparable, IFormattable, IConvertible, IComparable<short>, IEquatable<short> // TypeDefIndex: 258
{
	// Fields
	internal short m_value; // 0x0
	public const short MaxValue = 32767;
	public const short MinValue = -32768;

	// Methods

	// RVA: 0xF49D98 Offset: 0xF49D98 VA: 0xF49D98 Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0xF49DA0 Offset: 0xF49DA0 VA: 0xF49DA0 Slot: 23
	public int CompareTo(short value) { }

	// RVA: 0xF49DAC Offset: 0xF49DAC VA: 0xF49DAC Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF49DB4 Offset: 0xF49DB4 VA: 0xF49DB4 Slot: 24
	public bool Equals(short obj) { }

	// RVA: 0xF49DC4 Offset: 0xF49DC4 VA: 0xF49DC4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF49DD0 Offset: 0xF49DD0 VA: 0xF49DD0 Slot: 3
	public override string ToString() { }

	// RVA: 0xF49E04 Offset: 0xF49E04 VA: 0xF49E04 Slot: 21
	public string ToString(IFormatProvider provider) { }

	// RVA: 0xF49E3C Offset: 0xF49E3C VA: 0xF49E3C Slot: 5
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0xF49E74 Offset: 0xF49E74 VA: 0xF49E74
	private string ToString(string format, NumberFormatInfo info) { }

	// RVA: 0x1FA433C Offset: 0x1FA433C VA: 0x1FA433C
	public static short Parse(string s) { }

	// RVA: 0x1FA44F0 Offset: 0x1FA44F0 VA: 0x1FA44F0
	public static short Parse(string s, IFormatProvider provider) { }

	// RVA: 0x1FA4524 Offset: 0x1FA4524 VA: 0x1FA4524
	public static short Parse(string s, NumberStyles style, IFormatProvider provider) { }

	// RVA: 0x1FA436C Offset: 0x1FA436C VA: 0x1FA436C
	private static short Parse(string s, NumberStyles style, NumberFormatInfo info) { }

	// RVA: 0x1FA4574 Offset: 0x1FA4574 VA: 0x1FA4574
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out short result) { }

	// RVA: 0x1FA45CC Offset: 0x1FA45CC VA: 0x1FA45CC
	private static bool TryParse(string s, NumberStyles style, NumberFormatInfo info, out short result) { }

	// RVA: 0xF49E7C Offset: 0xF49E7C VA: 0xF49E7C Slot: 6
	public TypeCode GetTypeCode() { }

	// RVA: 0xF49E84 Offset: 0xF49E84 VA: 0xF49E84 Slot: 7
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0xF49E8C Offset: 0xF49E8C VA: 0xF49E8C Slot: 8
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0xF49E94 Offset: 0xF49E94 VA: 0xF49E94 Slot: 9
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0xF49E9C Offset: 0xF49E9C VA: 0xF49E9C Slot: 10
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0xF49EA4 Offset: 0xF49EA4 VA: 0xF49EA4 Slot: 11
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0xF49EAC Offset: 0xF49EAC VA: 0xF49EAC Slot: 12
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0xF49EB4 Offset: 0xF49EB4 VA: 0xF49EB4 Slot: 13
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0xF49EBC Offset: 0xF49EBC VA: 0xF49EBC Slot: 14
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0xF49EC4 Offset: 0xF49EC4 VA: 0xF49EC4 Slot: 15
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0xF49ECC Offset: 0xF49ECC VA: 0xF49ECC Slot: 16
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0xF49ED4 Offset: 0xF49ED4 VA: 0xF49ED4 Slot: 17
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0xF49EDC Offset: 0xF49EDC VA: 0xF49EDC Slot: 18
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0xF49EE4 Offset: 0xF49EE4 VA: 0xF49EE4 Slot: 19
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0xF49EEC Offset: 0xF49EEC VA: 0xF49EEC Slot: 20
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0xF49EF8 Offset: 0xF49EF8 VA: 0xF49EF8 Slot: 22
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8DE08 Offset: 0xD8DE08 VA: 0xD8DE08
[Serializable]
