// namespace: System.Reflection
// kind: class
// source: dump.cs lines 61928-61953

public static class RuntimeReflectionExtensions // TypeDefIndex: 500
{
	// Methods

	// RVA: 0x23E536C Offset: 0x23E536C VA: 0x23E536C
	private static void CheckAndThrow(Type t) { }

	// RVA: 0x23E54A4 Offset: 0x23E54A4 VA: 0x23E54A4
	private static void CheckAndThrow(MethodInfo m) { }

	[ExtensionAttribute] // RVA: 0xD99340 Offset: 0xD99340 VA: 0xD99340
	// RVA: 0x23E55CC Offset: 0x23E55CC VA: 0x23E55CC
	public static IEnumerable<PropertyInfo> GetRuntimeProperties(Type type) { }

	[ExtensionAttribute] // RVA: 0xD99350 Offset: 0xD99350 VA: 0xD99350
	// RVA: 0x23E5608 Offset: 0x23E5608 VA: 0x23E5608
	public static IEnumerable<MethodInfo> GetRuntimeMethods(Type type) { }

	[ExtensionAttribute] // RVA: 0xD99360 Offset: 0xD99360 VA: 0xD99360
	// RVA: 0x23E5644 Offset: 0x23E5644 VA: 0x23E5644
	public static MethodInfo GetRuntimeBaseDefinition(MethodInfo method) { }
}

// Namespace: System.Reflection
[ComVisibleAttribute] // RVA: 0xD8EC10 Offset: 0xD8EC10 VA: 0xD8EC10
[Serializable]
