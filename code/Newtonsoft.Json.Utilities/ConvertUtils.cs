// namespace: Newtonsoft.Json.Utilities
// kind: class
// source: dump.cs lines 378927-379000

internal static class ConvertUtils // TypeDefIndex: 6791
{
	// Fields
	private static readonly Dictionary<Type, PrimitiveTypeCode> TypeCodeMap; // 0x0
	private static readonly TypeInformation[] PrimitiveTypeCodes; // 0x8
	[NullableAttribute] // RVA: 0xE16098 Offset: 0xE16098 VA: 0xE16098
	private static readonly ThreadSafeStore<StructMultiKey<Type, Type>, Func<object, object>> CastConverters; // 0x10

	// Methods

	// RVA: 0x200B768 Offset: 0x200B768 VA: 0x200B768
	public static PrimitiveTypeCode GetTypeCode(Type t) { }

	// RVA: 0x200B7E0 Offset: 0x200B7E0 VA: 0x200B7E0
	public static PrimitiveTypeCode GetTypeCode(Type t, out bool isEnum) { }

	// RVA: 0x200BB28 Offset: 0x200BB28 VA: 0x200BB28
	public static TypeInformation GetTypeInformation(IConvertible convertable) { }

	// RVA: 0x200BC28 Offset: 0x200BC28 VA: 0x200BC28
	public static bool IsConvertible(Type t) { }

	// RVA: 0x200BCB8 Offset: 0x200BCB8 VA: 0x200BCB8
	public static TimeSpan ParseTimeSpan(string input) { }

	[NullableContextAttribute] // RVA: 0xE1AD10 Offset: 0xE1AD10 VA: 0xE1AD10
	// RVA: 0x200BD54 Offset: 0x200BD54 VA: 0x200BD54
	private static Func<object, object> CreateCastConverter(StructMultiKey<Type, Type> t) { }

	// RVA: 0x200BF64 Offset: 0x200BF64 VA: 0x200BF64
	internal static BigInteger ToBigInteger(object value) { }

	// RVA: 0x200C284 Offset: 0x200C284 VA: 0x200C284
	public static object FromBigInteger(BigInteger i, Type targetType) { }

	// RVA: 0x200C74C Offset: 0x200C74C VA: 0x200C74C
	private static bool TryConvert(object initialValue, CultureInfo culture, Type targetType, out object value) { }

	// RVA: 0x200C864 Offset: 0x200C864 VA: 0x200C864
	private static ConvertUtils.ConvertResult TryConvertInternal(object initialValue, CultureInfo culture, Type targetType, out object value) { }

	// RVA: 0x200D5E8 Offset: 0x200D5E8 VA: 0x200D5E8
	public static object ConvertOrCast(object initialValue, CultureInfo culture, Type targetType) { }

	// RVA: 0x200D3E4 Offset: 0x200D3E4 VA: 0x200D3E4
	private static object EnsureTypeAssignable(object value, Type initialType, Type targetType) { }

	// RVA: 0x200D2D0 Offset: 0x200D2D0 VA: 0x200D2D0
	public static bool VersionTryParse(string input, out Version result) { }

	// RVA: 0x200D230 Offset: 0x200D230 VA: 0x200D230
	public static bool IsInteger(object value) { }

	// RVA: 0x200D784 Offset: 0x200D784 VA: 0x200D784
	public static ParseResult Int32TryParse(char[] chars, int start, int length, out int value) { }

	// RVA: 0x200D90C Offset: 0x200D90C VA: 0x200D90C
	public static ParseResult Int64TryParse(char[] chars, int start, int length, out long value) { }

	// RVA: 0x200DA7C Offset: 0x200DA7C VA: 0x200DA7C
	public static ParseResult DecimalTryParse(char[] chars, int start, int length, out Decimal value) { }

	// RVA: 0x200E388 Offset: 0x200E388 VA: 0x200E388
	public static bool TryConvertGuid(string s, out Guid g) { }

	// RVA: 0x200E40C Offset: 0x200E40C VA: 0x200E40C
	public static bool TryHexTextToInt(char[] text, int start, int end, out int value) { }

	// RVA: 0x200E4CC Offset: 0x200E4CC VA: 0x200E4CC
	private static void .cctor() { }
}

// Namespace: 
[NullableContextAttribute] // RVA: 0xE1338C Offset: 0xE1338C VA: 0xE1338C
