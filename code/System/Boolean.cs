// namespace: System
// kind: struct
// source: dump.cs lines 44539-44635

public struct Boolean : IComparable, IConvertible, IComparable<bool>, IEquatable<bool> // TypeDefIndex: 179
{
	// Fields
	private bool m_value; // 0x0
	internal const int True = 1;
	internal const int False = 0;
	internal const string TrueLiteral = "True";
	internal const string FalseLiteral = "False";
	public static readonly string TrueString; // 0x0
	public static readonly string FalseString; // 0x8

	// Methods

	// RVA: 0xF4ADF4 Offset: 0xF4ADF4 VA: 0xF4ADF4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF4AE04 Offset: 0xF4AE04 VA: 0xF4AE04 Slot: 3
	public override string ToString() { }

	// RVA: 0xF4AE64 Offset: 0xF4AE64 VA: 0xF4AE64 Slot: 20
	public string ToString(IFormatProvider provider) { }

	// RVA: 0xF4AEC4 Offset: 0xF4AEC4 VA: 0xF4AEC4 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF4AECC Offset: 0xF4AECC VA: 0xF4AECC Slot: 23
	public bool Equals(bool obj) { }

	// RVA: 0xF4AEE0 Offset: 0xF4AEE0 VA: 0xF4AEE0 Slot: 4
	public int CompareTo(object obj) { }

	// RVA: 0xF4AEE8 Offset: 0xF4AEE8 VA: 0xF4AEE8 Slot: 22
	public int CompareTo(bool value) { }

	// RVA: 0x1FFC528 Offset: 0x1FFC528 VA: 0x1FFC528
	public static bool Parse(string value) { }

	// RVA: 0x1FFC638 Offset: 0x1FFC638 VA: 0x1FFC638
	public static bool TryParse(string value, out bool result) { }

	// RVA: 0x1FFC75C Offset: 0x1FFC75C VA: 0x1FFC75C
	private static string TrimWhiteSpaceAndNull(string value) { }

	// RVA: 0xF4AF08 Offset: 0xF4AF08 VA: 0xF4AF08 Slot: 5
	public TypeCode GetTypeCode() { }

	// RVA: 0xF4AF10 Offset: 0xF4AF10 VA: 0xF4AF10 Slot: 6
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0xF4AF20 Offset: 0xF4AF20 VA: 0xF4AF20 Slot: 7
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0xF4AF2C Offset: 0xF4AF2C VA: 0xF4AF2C Slot: 8
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0xF4AF34 Offset: 0xF4AF34 VA: 0xF4AF34 Slot: 9
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0xF4AF3C Offset: 0xF4AF3C VA: 0xF4AF3C Slot: 10
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0xF4AF44 Offset: 0xF4AF44 VA: 0xF4AF44 Slot: 11
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0xF4AF4C Offset: 0xF4AF4C VA: 0xF4AF4C Slot: 12
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0xF4AF54 Offset: 0xF4AF54 VA: 0xF4AF54 Slot: 13
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0xF4AF5C Offset: 0xF4AF5C VA: 0xF4AF5C Slot: 14
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0xF4AF64 Offset: 0xF4AF64 VA: 0xF4AF64 Slot: 15
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0xF4AF6C Offset: 0xF4AF6C VA: 0xF4AF6C Slot: 16
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0xF4AF74 Offset: 0xF4AF74 VA: 0xF4AF74 Slot: 17
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0xF4AF7C Offset: 0xF4AF7C VA: 0xF4AF7C Slot: 18
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0xF4AF84 Offset: 0xF4AF84 VA: 0xF4AF84 Slot: 19
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0xF4AF90 Offset: 0xF4AF90 VA: 0xF4AF90 Slot: 21
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	// RVA: 0x1FFD0F4 Offset: 0x1FFD0F4 VA: 0x1FFD0F4
	private static void .cctor() { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8D93C Offset: 0xD8D93C VA: 0xD8D93C
