// namespace: Newtonsoft.Json.Utilities
// kind: class
// source: dump.cs lines 380303-380342

internal static class EnumUtils // TypeDefIndex: 6820
{
	// Fields
	[NullableAttribute] // RVA: 0xE166C4 Offset: 0xE166C4 VA: 0xE166C4
	private static readonly ThreadSafeStore<StructMultiKey<Type, NamingStrategy>, EnumInfo> ValuesAndNamesPerEnum; // 0x0
	private static CamelCaseNamingStrategy _camelCaseNamingStrategy; // 0x8

	// Methods

	// RVA: 0x2013C48 Offset: 0x2013C48 VA: 0x2013C48
	private static EnumInfo InitializeValuesAndNames(StructMultiKey<Type, NamingStrategy> key) { }

	// RVA: 0x20143B0 Offset: 0x20143B0 VA: 0x20143B0
	public static bool TryToString(Type enumType, object value, NamingStrategy namingStrategy, out string name) { }

	// RVA: 0x2014528 Offset: 0x2014528 VA: 0x2014528
	private static string InternalFlagsFormat(EnumInfo entry, ulong result) { }

	// RVA: 0x20146C4 Offset: 0x20146C4 VA: 0x20146C4
	public static EnumInfo GetEnumValuesAndNames(Type enumType) { }

	// RVA: 0x20140F8 Offset: 0x20140F8 VA: 0x20140F8
	private static ulong ToUInt64(object value) { }

	// RVA: 0x2014778 Offset: 0x2014778 VA: 0x2014778
	public static object ParseEnum(Type enumType, NamingStrategy namingStrategy, string value, bool disallowNumber) { }

	// RVA: 0x201503C Offset: 0x201503C VA: 0x201503C
	private static Nullable<int> MatchName(string value, string[] enumNames, string[] resolvedNames, int valueIndex, int valueSubstringLength, StringComparison comparison) { }

	// RVA: 0x2014F34 Offset: 0x2014F34 VA: 0x2014F34
	private static Nullable<int> FindIndexByName(string[] enumNames, string value, int valueIndex, int valueSubstringLength, StringComparison comparison) { }

	// RVA: 0x2015120 Offset: 0x2015120 VA: 0x2015120
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE137CC Offset: 0xE137CC VA: 0xE137CC
[Serializable]
