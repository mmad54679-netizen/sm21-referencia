// namespace: System.Dynamic.Utils
// kind: class
// source: dump.cs lines 259564-259596

internal static class TypeExtensions // TypeDefIndex: 3733
{
	// Fields
	private static readonly CacheDict<MethodBase, ParameterInfo[]> s_paramInfoCache; // 0x0

	// Methods

	[ExtensionAttribute] // RVA: 0xDAA2D4 Offset: 0xDAA2D4 VA: 0xDAA2D4
	// RVA: 0x22BAB18 Offset: 0x22BAB18 VA: 0x22BAB18
	public static MethodInfo GetAnyStaticMethodValidated(Type type, string name, Type[] types) { }

	[ExtensionAttribute] // RVA: 0xDAA2E4 Offset: 0xDAA2E4 VA: 0xDAA2E4
	// RVA: 0x22BABCC Offset: 0x22BABCC VA: 0x22BABCC
	private static bool MatchesArgumentTypes(MethodInfo mi, Type[] argTypes) { }

	[ExtensionAttribute] // RVA: 0xDAA2F4 Offset: 0xDAA2F4 VA: 0xDAA2F4
	// RVA: 0x22BACEC Offset: 0x22BACEC VA: 0x22BACEC
	public static Type GetReturnType(MethodBase mi) { }

	[ExtensionAttribute] // RVA: 0xDAA304 Offset: 0xDAA304 VA: 0xDAA304
	// RVA: 0x22BAD98 Offset: 0x22BAD98 VA: 0x22BAD98
	public static TypeCode GetTypeCode(Type type) { }

	[ExtensionAttribute] // RVA: 0xDAA314 Offset: 0xDAA314 VA: 0xDAA314
	// RVA: 0x22BA140 Offset: 0x22BA140 VA: 0x22BA140
	internal static ParameterInfo[] GetParametersCached(MethodBase method) { }

	// RVA: 0x22BAEE0 Offset: 0x22BAEE0 VA: 0x22BAEE0
	private static void .cctor() { }
}

// Namespace: System.Dynamic.Utils
[ExtensionAttribute] // RVA: 0xDA650C Offset: 0xDA650C VA: 0xDA650C
