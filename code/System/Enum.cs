// namespace: System
// kind: class
// source: dump.cs lines 47498-47730

public abstract class Enum : ValueType, IComparable, IFormattable, IConvertible // TypeDefIndex: 211
{
	// Fields
	private static readonly char[] enumSeperatorCharArray; // 0x0
	private const string enumSeperator = ", ";

	// Methods

	// RVA: 0x21206F4 Offset: 0x21206F4 VA: 0x21206F4
	private static Enum.ValuesAndNames GetCachedValuesAndNames(RuntimeType enumType, bool getNames) { }

	// RVA: 0x2120880 Offset: 0x2120880 VA: 0x2120880
	private static string InternalFormattedHexString(object value) { }

	// RVA: 0x2120C8C Offset: 0x2120C8C VA: 0x2120C8C
	private static string InternalFormat(RuntimeType eT, object value) { }

	// RVA: 0x2120E90 Offset: 0x2120E90 VA: 0x2120E90
	private static string InternalFlagsFormat(RuntimeType eT, object value) { }

	// RVA: 0x2121088 Offset: 0x2121088 VA: 0x2121088
	internal static ulong ToUInt64(object value) { }

	// RVA: 0x2121210 Offset: 0x2121210 VA: 0x2121210
	private static int InternalCompareTo(object o1, object o2) { }

	// RVA: 0x2121214 Offset: 0x2121214 VA: 0x2121214
	internal static RuntimeType InternalGetUnderlyingType(RuntimeType enumType) { }

	// RVA: 0x2120844 Offset: 0x2120844 VA: 0x2120844
	private static bool GetEnumValuesAndNames(RuntimeType enumType, out ulong[] values, out string[] names) { }

	// RVA: 0x2121218 Offset: 0x2121218 VA: 0x2121218
	private static object InternalBoxEnum(RuntimeType enumType, long value) { }

	// RVA: -1 Offset: -1
	public static bool TryParse<TEnum>(string value, out TEnum result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16A5BF0 Offset: 0x16A5BF0 VA: 0x16A5BF0
	|-Enum.TryParse<MessageID>
	|-Enum.TryParse<Int32Enum>
	*/

	// RVA: -1 Offset: -1
	public static bool TryParse<TEnum>(string value, bool ignoreCase, out TEnum result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16A5A98 Offset: 0x16A5A98 VA: 0x16A5A98
	|-Enum.TryParse<Int32Enum>
	*/

	[ComVisibleAttribute] // RVA: 0xD97C64 Offset: 0xD97C64 VA: 0xD97C64
	// RVA: 0x212121C Offset: 0x212121C VA: 0x212121C
	public static object Parse(Type enumType, string value) { }

	[ComVisibleAttribute] // RVA: 0xD97C78 Offset: 0xD97C78 VA: 0xD97C78
	// RVA: 0x2121294 Offset: 0x2121294 VA: 0x2121294
	public static object Parse(Type enumType, string value, bool ignoreCase) { }

	// RVA: 0x21213C8 Offset: 0x21213C8 VA: 0x21213C8
	private static bool TryParseEnum(Type enumType, string value, bool ignoreCase, ref Enum.EnumResult parseResult) { }

	[ComVisibleAttribute] // RVA: 0xD97C8C Offset: 0xD97C8C VA: 0xD97C8C
	// RVA: 0x211B7B0 Offset: 0x211B7B0 VA: 0x211B7B0
	public static Type GetUnderlyingType(Type enumType) { }

	[ComVisibleAttribute] // RVA: 0xD97CA0 Offset: 0xD97CA0 VA: 0xD97CA0
	// RVA: 0x2122380 Offset: 0x2122380 VA: 0x2122380
	public static Array GetValues(Type enumType) { }

	// RVA: 0x2122448 Offset: 0x2122448 VA: 0x2122448
	internal static ulong[] InternalGetValues(RuntimeType enumType) { }

	[ComVisibleAttribute] // RVA: 0xD97CB4 Offset: 0xD97CB4 VA: 0xD97CB4
	// RVA: 0x2120DB8 Offset: 0x2120DB8 VA: 0x2120DB8
	public static string GetName(Type enumType, object value) { }

	[ComVisibleAttribute] // RVA: 0xD97CC8 Offset: 0xD97CC8 VA: 0xD97CC8
	// RVA: 0x21224C0 Offset: 0x21224C0 VA: 0x21224C0
	public static string[] GetNames(Type enumType) { }

	// RVA: 0x2122588 Offset: 0x2122588 VA: 0x2122588
	internal static string[] InternalGetNames(RuntimeType enumType) { }

	[ComVisibleAttribute] // RVA: 0xD97CDC Offset: 0xD97CDC VA: 0xD97CDC
	// RVA: 0x2121CB4 Offset: 0x2121CB4 VA: 0x2121CB4
	public static object ToObject(Type enumType, object value) { }

	[ComVisibleAttribute] // RVA: 0xD97CF0 Offset: 0xD97CF0 VA: 0xD97CF0
	// RVA: 0x21235C4 Offset: 0x21235C4 VA: 0x21235C4
	public static bool IsDefined(Type enumType, object value) { }

	[ComVisibleAttribute] // RVA: 0xD97D04 Offset: 0xD97D04 VA: 0xD97D04
	// RVA: 0x212369C Offset: 0x212369C VA: 0x212369C
	public static string Format(Type enumType, object value, string format) { }

	// RVA: 0x2123CA0 Offset: 0x2123CA0 VA: 0x2123CA0
	private object get_value() { }

	// RVA: 0x2123C6C Offset: 0x2123C6C VA: 0x2123C6C
	internal object GetValue() { }

	// RVA: 0x2123CA4 Offset: 0x2123CA4 VA: 0x2123CA4
	private bool InternalHasFlag(Enum flags) { }

	// RVA: 0x2123CA8 Offset: 0x2123CA8 VA: 0x2123CA8
	private int get_hashcode() { }

	// RVA: 0x2123CAC Offset: 0x2123CAC VA: 0x2123CAC Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x2123CB4 Offset: 0x2123CB4 VA: 0x2123CB4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2123CB8 Offset: 0x2123CB8 VA: 0x2123CB8 Slot: 3
	public override string ToString() { }

	[ObsoleteAttribute] // RVA: 0xD97D18 Offset: 0xD97D18 VA: 0xD97D18
	// RVA: 0x2123D88 Offset: 0x2123D88 VA: 0x2123D88 Slot: 5
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x2123FB4 Offset: 0x2123FB4 VA: 0x2123FB4 Slot: 4
	public int CompareTo(object target) { }

	// RVA: 0x2123D8C Offset: 0x2123D8C VA: 0x2123D8C
	public string ToString(string format) { }

	[ObsoleteAttribute] // RVA: 0xD97D50 Offset: 0xD97D50 VA: 0xD97D50
	// RVA: 0x21241B0 Offset: 0x21241B0 VA: 0x21241B0 Slot: 21
	public string ToString(IFormatProvider provider) { }

	// RVA: 0x21241BC Offset: 0x21241BC VA: 0x21241BC
	public bool HasFlag(Enum flag) { }

	// RVA: 0x2124368 Offset: 0x2124368 VA: 0x2124368 Slot: 6
	public TypeCode GetTypeCode() { }

	// RVA: 0x2124730 Offset: 0x2124730 VA: 0x2124730 Slot: 7
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0x21247DC Offset: 0x21247DC VA: 0x21247DC Slot: 8
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0x2124888 Offset: 0x2124888 VA: 0x2124888 Slot: 9
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0x2124934 Offset: 0x2124934 VA: 0x2124934 Slot: 10
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0x21249E0 Offset: 0x21249E0 VA: 0x21249E0 Slot: 11
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0x2124A8C Offset: 0x2124A8C VA: 0x2124A8C Slot: 12
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0x2124B38 Offset: 0x2124B38 VA: 0x2124B38 Slot: 13
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0x2124BE4 Offset: 0x2124BE4 VA: 0x2124BE4 Slot: 14
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0x2124C90 Offset: 0x2124C90 VA: 0x2124C90 Slot: 15
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0x2124D3C Offset: 0x2124D3C VA: 0x2124D3C Slot: 16
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0x2124DE8 Offset: 0x2124DE8 VA: 0x2124DE8 Slot: 17
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0x2124E94 Offset: 0x2124E94 VA: 0x2124E94 Slot: 18
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0x2124F40 Offset: 0x2124F40 VA: 0x2124F40 Slot: 19
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0x2124FEC Offset: 0x2124FEC VA: 0x2124FEC Slot: 20
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0x21250D8 Offset: 0x21250D8 VA: 0x21250D8 Slot: 22
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	[CLSCompliantAttribute] // RVA: 0xD97D88 Offset: 0xD97D88 VA: 0xD97D88
	[ComVisibleAttribute] // RVA: 0xD97D88 Offset: 0xD97D88 VA: 0xD97D88
	// RVA: 0x21227C0 Offset: 0x21227C0 VA: 0x21227C0
	public static object ToObject(Type enumType, sbyte value) { }

	[ComVisibleAttribute] // RVA: 0xD97DC8 Offset: 0xD97DC8 VA: 0xD97DC8
	// RVA: 0x2122980 Offset: 0x2122980 VA: 0x2122980
	public static object ToObject(Type enumType, short value) { }

	[ComVisibleAttribute] // RVA: 0xD97DDC Offset: 0xD97DDC VA: 0xD97DDC
	// RVA: 0x2122600 Offset: 0x2122600 VA: 0x2122600
	public static object ToObject(Type enumType, int value) { }

	[ComVisibleAttribute] // RVA: 0xD97DF0 Offset: 0xD97DF0 VA: 0xD97DF0
	// RVA: 0x2122EC0 Offset: 0x2122EC0 VA: 0x2122EC0
	public static object ToObject(Type enumType, byte value) { }

	[CLSCompliantAttribute] // RVA: 0xD97E04 Offset: 0xD97E04 VA: 0xD97E04
	[ComVisibleAttribute] // RVA: 0xD97E04 Offset: 0xD97E04 VA: 0xD97E04
	// RVA: 0x2123080 Offset: 0x2123080 VA: 0x2123080
	public static object ToObject(Type enumType, ushort value) { }

	[CLSCompliantAttribute] // RVA: 0xD97E44 Offset: 0xD97E44 VA: 0xD97E44
	[ComVisibleAttribute] // RVA: 0xD97E44 Offset: 0xD97E44 VA: 0xD97E44
	// RVA: 0x2122D00 Offset: 0x2122D00 VA: 0x2122D00
	public static object ToObject(Type enumType, uint value) { }

	[ComVisibleAttribute] // RVA: 0xD97E84 Offset: 0xD97E84 VA: 0xD97E84
	// RVA: 0x2122B40 Offset: 0x2122B40 VA: 0x2122B40
	public static object ToObject(Type enumType, long value) { }

	[ComVisibleAttribute] // RVA: 0xD97E98 Offset: 0xD97E98 VA: 0xD97E98
	[CLSCompliantAttribute] // RVA: 0xD97E98 Offset: 0xD97E98 VA: 0xD97E98
	// RVA: 0x21221C0 Offset: 0x21221C0 VA: 0x21221C0
	public static object ToObject(Type enumType, ulong value) { }

	// RVA: 0x2123240 Offset: 0x2123240 VA: 0x2123240
	private static object ToObject(Type enumType, char value) { }

	// RVA: 0x2123400 Offset: 0x2123400 VA: 0x2123400
	private static object ToObject(Type enumType, bool value) { }

	// RVA: 0x2125158 Offset: 0x2125158 VA: 0x2125158
	protected void .ctor() { }

	// RVA: 0x2125160 Offset: 0x2125160 VA: 0x2125160
	private static void .cctor() { }
}

// Namespace: 
