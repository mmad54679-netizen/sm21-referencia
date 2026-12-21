// namespace: System
// kind: struct
// source: dump.cs lines 53751-53855

public struct UInt32 : IComparable, IFormattable, IConvertible, IComparable<uint>, IEquatable<uint> // TypeDefIndex: 327
{
	// Fields
	private uint m_value; // 0x0
	public const uint MaxValue = 4294967295;
	public const uint MinValue = 0;

	// Methods

	// RVA: 0xF5F720 Offset: 0xF5F720 VA: 0xF5F720 Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0xF5F728 Offset: 0xF5F728 VA: 0xF5F728 Slot: 23
	public int CompareTo(uint value) { }

	// RVA: 0xF5F73C Offset: 0xF5F73C VA: 0xF5F73C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF5F744 Offset: 0xF5F744 VA: 0xF5F744 Slot: 24
	public bool Equals(uint obj) { }

	// RVA: 0xF5F754 Offset: 0xF5F754 VA: 0xF5F754 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF5F75C Offset: 0xF5F75C VA: 0xF5F75C Slot: 3
	public override string ToString() { }

	// RVA: 0xF5F790 Offset: 0xF5F790 VA: 0xF5F790 Slot: 21
	public string ToString(IFormatProvider provider) { }

	// RVA: 0xF5F7C8 Offset: 0xF5F7C8 VA: 0xF5F7C8
	public string ToString(string format) { }

	// RVA: 0xF5F800 Offset: 0xF5F800 VA: 0xF5F800 Slot: 5
	public string ToString(string format, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD9865C Offset: 0xD9865C VA: 0xD9865C
	// RVA: 0x2853694 Offset: 0x2853694 VA: 0x2853694
	public static uint Parse(string s) { }

	[CLSCompliantAttribute] // RVA: 0xD98670 Offset: 0xD98670 VA: 0xD98670
	// RVA: 0x28536C8 Offset: 0x28536C8 VA: 0x28536C8
	public static uint Parse(string s, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD98684 Offset: 0xD98684 VA: 0xD98684
	// RVA: 0x2853700 Offset: 0x2853700 VA: 0x2853700
	public static uint Parse(string s, NumberStyles style, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD98698 Offset: 0xD98698 VA: 0xD98698
	// RVA: 0x2853754 Offset: 0x2853754 VA: 0x2853754
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out uint result) { }

	// RVA: 0xF5F83C Offset: 0xF5F83C VA: 0xF5F83C Slot: 6
	public TypeCode GetTypeCode() { }

	// RVA: 0xF5F844 Offset: 0xF5F844 VA: 0xF5F844 Slot: 7
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0xF5F84C Offset: 0xF5F84C VA: 0xF5F84C Slot: 8
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0xF5F854 Offset: 0xF5F854 VA: 0xF5F854 Slot: 9
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0xF5F85C Offset: 0xF5F85C VA: 0xF5F85C Slot: 10
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0xF5F864 Offset: 0xF5F864 VA: 0xF5F864 Slot: 11
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0xF5F86C Offset: 0xF5F86C VA: 0xF5F86C Slot: 12
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0xF5F874 Offset: 0xF5F874 VA: 0xF5F874 Slot: 13
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0xF5F87C Offset: 0xF5F87C VA: 0xF5F87C Slot: 14
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0xF5F884 Offset: 0xF5F884 VA: 0xF5F884 Slot: 15
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0xF5F88C Offset: 0xF5F88C VA: 0xF5F88C Slot: 16
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0xF5F894 Offset: 0xF5F894 VA: 0xF5F894 Slot: 17
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0xF5F89C Offset: 0xF5F89C VA: 0xF5F89C Slot: 18
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0xF5F8A4 Offset: 0xF5F8A4 VA: 0xF5F8A4 Slot: 19
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0xF5F8AC Offset: 0xF5F8AC VA: 0xF5F8AC Slot: 20
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0xF5F8B8 Offset: 0xF5F8B8 VA: 0xF5F8B8 Slot: 22
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }
}

// Namespace: System
[CLSCompliantAttribute] // RVA: 0xD8E5EC Offset: 0xD8E5EC VA: 0xD8E5EC
[ComVisibleAttribute] // RVA: 0xD8E5EC Offset: 0xD8E5EC VA: 0xD8E5EC
[Serializable]
