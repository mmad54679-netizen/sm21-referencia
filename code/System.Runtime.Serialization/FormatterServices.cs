// namespace: System.Runtime.Serialization
// kind: class
// source: dump.cs lines 87067-87140

public static class FormatterServices // TypeDefIndex: 1067
{
	// Fields
	internal static ConcurrentDictionary<MemberHolder, MemberInfo[]> m_MemberInfoTable; // 0x0
	private static bool unsafeTypeForwardersIsEnabled; // 0x8
	private static bool unsafeTypeForwardersIsEnabledInitialized; // 0x9
	private static readonly Type[] advancedTypes; // 0x10
	private static Binder s_binder; // 0x18

	// Methods

	// RVA: 0x1EEC338 Offset: 0x1EEC338 VA: 0x1EEC338
	private static void .cctor() { }

	// RVA: 0x1EEC48C Offset: 0x1EEC48C VA: 0x1EEC48C
	private static MemberInfo[] GetSerializableMembers(RuntimeType type) { }

	// RVA: 0x1EEC634 Offset: 0x1EEC634 VA: 0x1EEC634
	private static bool CheckSerializable(RuntimeType type) { }

	// RVA: 0x1EEC654 Offset: 0x1EEC654 VA: 0x1EEC654
	private static MemberInfo[] InternalGetSerializableMembers(RuntimeType type) { }

	// RVA: 0x1EECCD4 Offset: 0x1EECCD4 VA: 0x1EECCD4
	private static bool GetParentTypes(RuntimeType parentType, out RuntimeType[] parentTypes, out int parentTypeCount) { }

	// RVA: 0x1EED010 Offset: 0x1EED010 VA: 0x1EED010
	public static MemberInfo[] GetSerializableMembers(Type type, StreamingContext context) { }

	// RVA: 0x1EED268 Offset: 0x1EED268 VA: 0x1EED268
	public static object GetUninitializedObject(Type type) { }

	// RVA: 0x1EED424 Offset: 0x1EED424 VA: 0x1EED424
	private static object nativeGetUninitializedObject(RuntimeType type) { }

	// RVA: 0x1EED42C Offset: 0x1EED42C VA: 0x1EED42C
	private static bool GetEnableUnsafeTypeForwarders() { }

	// RVA: 0x1EED434 Offset: 0x1EED434 VA: 0x1EED434
	internal static bool UnsafeTypeForwardersIsEnabled() { }

	// RVA: 0x1EED4FC Offset: 0x1EED4FC VA: 0x1EED4FC
	internal static void SerializationSetValue(MemberInfo fi, object target, object value) { }

	// RVA: 0x1EED6D4 Offset: 0x1EED6D4 VA: 0x1EED6D4
	public static object PopulateObjectMembers(object obj, MemberInfo[] members, object[] data) { }

	// RVA: 0x1EED9D0 Offset: 0x1EED9D0 VA: 0x1EED9D0
	public static object[] GetObjectData(object obj, MemberInfo[] members) { }

	// RVA: 0x1EEDD08 Offset: 0x1EEDD08 VA: 0x1EEDD08
	public static Type GetTypeFromAssembly(Assembly assem, string name) { }

	// RVA: 0x1EEDDC8 Offset: 0x1EEDDC8 VA: 0x1EEDDC8
	internal static Assembly LoadAssemblyFromString(string assemblyName) { }

	// RVA: 0x1EEDDD0 Offset: 0x1EEDDD0 VA: 0x1EEDDD0
	internal static Assembly LoadAssemblyFromStringNoThrow(string assemblyName) { }

	// RVA: 0x1EEDEB4 Offset: 0x1EEDEB4 VA: 0x1EEDEB4
	internal static string GetClrAssemblyName(Type type, out bool hasTypeForwardedFrom) { }

	// RVA: 0x1EEE018 Offset: 0x1EEE018 VA: 0x1EEE018
	internal static string GetClrTypeFullName(Type type) { }

	// RVA: 0x1EEE0BC Offset: 0x1EEE0BC VA: 0x1EEE0BC
	private static string GetClrTypeFullNameForArray(Type type) { }

	// RVA: 0x1EEE2B4 Offset: 0x1EEE2B4 VA: 0x1EEE2B4
	private static string GetClrTypeFullNameForNonArrayTypes(Type type) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xD91824 Offset: 0xD91824 VA: 0xD91824
