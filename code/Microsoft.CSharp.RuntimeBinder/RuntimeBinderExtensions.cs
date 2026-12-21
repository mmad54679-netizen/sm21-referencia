// namespace: Microsoft.CSharp.RuntimeBinder
// kind: class
// source: dump.cs lines 367643-367690

internal static class RuntimeBinderExtensions // TypeDefIndex: 6507
{
	// Fields
	private static Func<MemberInfo, MemberInfo, bool> s_MemberEquivalence; // 0x0

	// Methods

	[ExtensionAttribute] // RVA: 0xE11834 Offset: 0xE11834 VA: 0xE11834
	// RVA: 0x1B90EB4 Offset: 0x1B90EB4 VA: 0x1B90EB4
	public static bool IsNullableType(Type type) { }

	[ExtensionAttribute] // RVA: 0xE11844 Offset: 0xE11844 VA: 0xE11844
	// RVA: 0x1B90F84 Offset: 0x1B90F84 VA: 0x1B90F84
	public static bool IsEquivalentTo(MemberInfo mi1, MemberInfo mi2) { }

	[ExtensionAttribute] // RVA: 0xE11854 Offset: 0xE11854 VA: 0xE11854
	// RVA: 0x1B92108 Offset: 0x1B92108 VA: 0x1B92108
	private static bool IsEquivalentTo(ParameterInfo pi1, ParameterInfo pi2, MethodBase method1, MethodBase method2) { }

	[ExtensionAttribute] // RVA: 0xE11864 Offset: 0xE11864 VA: 0xE11864
	// RVA: 0x1B919A4 Offset: 0x1B919A4 VA: 0x1B919A4
	private static bool IsGenericallyEqual(Type t1, Type t2) { }

	[ExtensionAttribute] // RVA: 0xE11874 Offset: 0xE11874 VA: 0xE11874
	// RVA: 0x1B91BA0 Offset: 0x1B91BA0 VA: 0x1B91BA0
	private static bool IsGenericallyEquivalentTo(Type t1, Type t2, MemberInfo member1, MemberInfo member2) { }

	[ExtensionAttribute] // RVA: 0xE11884 Offset: 0xE11884 VA: 0xE11884
	// RVA: 0x1B92210 Offset: 0x1B92210 VA: 0x1B92210
	private static bool IsTypeParameterEquivalentToTypeInst(Type typeParam, Type typeInst, MemberInfo member) { }

	[ExtensionAttribute] // RVA: 0xE11894 Offset: 0xE11894 VA: 0xE11894
	// RVA: 0x1B8C954 Offset: 0x1B8C954 VA: 0x1B8C954
	public static bool HasSameMetadataDefinitionAs(MemberInfo mi1, MemberInfo mi2) { }

	[ExtensionAttribute] // RVA: 0xE118A4 Offset: 0xE118A4 VA: 0xE118A4
	// RVA: 0x1B923B0 Offset: 0x1B923B0 VA: 0x1B923B0
	public static string GetIndexerName(Type type) { }

	// RVA: 0x1B924D0 Offset: 0x1B924D0 VA: 0x1B924D0
	private static string GetTypeIndexerName(Type type) { }

	// RVA: 0x1B925F4 Offset: 0x1B925F4 VA: 0x1B925F4
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE10DDC Offset: 0xE10DDC VA: 0xE10DDC
