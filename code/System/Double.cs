// namespace: System
// kind: struct
// source: dump.cs lines 47326-47457

public struct Double : IComparable, IFormattable, IConvertible, IComparable<double>, IEquatable<double> // TypeDefIndex: 208
{
	// Fields
	internal double m_value; // 0x0
	public const double MinValue = -1.7976931348623157E+308;
	public const double MaxValue = 1.7976931348623157E+308;
	public const double Epsilon = 5E-324;
	public const double NegativeInfinity = -Infinity;
	public const double PositiveInfinity = Infinity;
	public const double NaN = NaN;
	internal static double NegativeZero; // 0x0

	// Methods

	// RVA: 0x211F304 Offset: 0x211F304 VA: 0x211F304
	public static bool IsInfinity(double d) { }

	// RVA: 0x211F31C Offset: 0x211F31C VA: 0x211F31C
	public static bool IsPositiveInfinity(double d) { }

	// RVA: 0x211F330 Offset: 0x211F330 VA: 0x211F330
	public static bool IsNegativeInfinity(double d) { }

	[ReliabilityContractAttribute] // RVA: 0xD97C4C Offset: 0xD97C4C VA: 0xD97C4C
	// RVA: 0x211F344 Offset: 0x211F344 VA: 0x211F344
	public static bool IsNaN(double d) { }

	// RVA: 0x211F35C Offset: 0x211F35C VA: 0x211F35C
	public static bool IsFinite(double d) { }

	// RVA: 0xF4F004 Offset: 0xF4F004 VA: 0xF4F004 Slot: 4
	public int CompareTo(object value) { }

	// RVA: 0xF4F00C Offset: 0xF4F00C VA: 0xF4F00C Slot: 23
	public int CompareTo(double value) { }

	// RVA: 0xF4F014 Offset: 0xF4F014 VA: 0xF4F014 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF4F01C Offset: 0xF4F01C VA: 0xF4F01C Slot: 24
	public bool Equals(double obj) { }

	// RVA: 0xF4F024 Offset: 0xF4F024 VA: 0xF4F024 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF4F030 Offset: 0xF4F030 VA: 0xF4F030 Slot: 3
	public override string ToString() { }

	// RVA: 0xF4F064 Offset: 0xF4F064 VA: 0xF4F064
	public string ToString(string format) { }

	// RVA: 0xF4F0A4 Offset: 0xF4F0A4 VA: 0xF4F0A4 Slot: 21
	public string ToString(IFormatProvider provider) { }

	// RVA: 0xF4F0DC Offset: 0xF4F0DC VA: 0xF4F0DC Slot: 5
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x211F8C4 Offset: 0x211F8C4 VA: 0x211F8C4
	public static double Parse(string s) { }

	// RVA: 0x211F94C Offset: 0x211F94C VA: 0x211F94C
	public static double Parse(string s, IFormatProvider provider) { }

	// RVA: 0x211F9DC Offset: 0x211F9DC VA: 0x211F9DC
	public static double Parse(string s, NumberStyles style, IFormatProvider provider) { }

	// RVA: 0x211F944 Offset: 0x211F944 VA: 0x211F944
	private static double Parse(string s, NumberStyles style, NumberFormatInfo info) { }

	// RVA: 0x211FA7C Offset: 0x211FA7C VA: 0x211FA7C
	public static bool TryParse(string s, out double result) { }

	// RVA: 0x211FBCC Offset: 0x211FBCC VA: 0x211FBCC
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out double result) { }

	// RVA: 0x211FB08 Offset: 0x211FB08 VA: 0x211FB08
	private static bool TryParse(string s, NumberStyles style, NumberFormatInfo info, out double result) { }

	// RVA: 0xF4F120 Offset: 0xF4F120 VA: 0xF4F120 Slot: 6
	public TypeCode GetTypeCode() { }

	// RVA: 0xF4F128 Offset: 0xF4F128 VA: 0xF4F128 Slot: 7
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0xF4F130 Offset: 0xF4F130 VA: 0xF4F130 Slot: 8
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0xF4F13C Offset: 0xF4F13C VA: 0xF4F13C Slot: 9
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0xF4F144 Offset: 0xF4F144 VA: 0xF4F144 Slot: 10
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0xF4F14C Offset: 0xF4F14C VA: 0xF4F14C Slot: 11
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0xF4F154 Offset: 0xF4F154 VA: 0xF4F154 Slot: 12
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0xF4F15C Offset: 0xF4F15C VA: 0xF4F15C Slot: 13
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0xF4F164 Offset: 0xF4F164 VA: 0xF4F164 Slot: 14
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0xF4F16C Offset: 0xF4F16C VA: 0xF4F16C Slot: 15
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0xF4F174 Offset: 0xF4F174 VA: 0xF4F174 Slot: 16
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0xF4F17C Offset: 0xF4F17C VA: 0xF4F17C Slot: 17
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0xF4F184 Offset: 0xF4F184 VA: 0xF4F184 Slot: 18
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0xF4F18C Offset: 0xF4F18C VA: 0xF4F18C Slot: 19
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0xF4F194 Offset: 0xF4F194 VA: 0xF4F194 Slot: 20
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0xF4F1A0 Offset: 0xF4F1A0 VA: 0xF4F1A0 Slot: 22
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	// RVA: 0x212048C Offset: 0x212048C VA: 0x212048C
	private static void .cctor() { }
}

// Namespace: System
[Serializable]
