// namespace: UnityEngine
// kind: class
// source: dump.cs lines 294496-294548

internal class AndroidReflection // TypeDefIndex: 4635
{
	// Fields
	private static readonly GlobalJavaObjectRef s_ReflectionHelperClass; // 0x0
	private static readonly IntPtr s_ReflectionHelperGetConstructorID; // 0x8
	private static readonly IntPtr s_ReflectionHelperGetMethodID; // 0x10
	private static readonly IntPtr s_ReflectionHelperGetFieldID; // 0x18
	private static readonly IntPtr s_ReflectionHelperGetFieldSignature; // 0x20
	private static readonly IntPtr s_ReflectionHelperNewProxyInstance; // 0x28
	private static readonly IntPtr s_ReflectionHelperSetNativeExceptionOnProxy; // 0x30
	private static readonly IntPtr s_FieldGetDeclaringClass; // 0x38

	// Methods

	// RVA: 0x2B20CB4 Offset: 0x2B20CB4 VA: 0x2B20CB4
	public static bool IsPrimitive(Type t) { }

	// RVA: 0x2B20CCC Offset: 0x2B20CCC VA: 0x2B20CCC
	public static bool IsAssignableFrom(Type t, Type from) { }

	// RVA: 0x2B20CEC Offset: 0x2B20CEC VA: 0x2B20CEC
	private static IntPtr GetStaticMethodID(string clazz, string methodName, string signature) { }

	// RVA: 0x2B20D68 Offset: 0x2B20D68 VA: 0x2B20D68
	private static IntPtr GetMethodID(string clazz, string methodName, string signature) { }

	// RVA: 0x2B20DE4 Offset: 0x2B20DE4 VA: 0x2B20DE4
	public static IntPtr GetConstructorMember(IntPtr jclass, string signature) { }

	// RVA: 0x2B20F4C Offset: 0x2B20F4C VA: 0x2B20F4C
	public static IntPtr GetMethodMember(IntPtr jclass, string methodName, string signature, bool isStatic) { }

	// RVA: 0x2B21120 Offset: 0x2B21120 VA: 0x2B21120
	public static IntPtr GetFieldMember(IntPtr jclass, string fieldName, string signature, bool isStatic) { }

	// RVA: 0x2B212F4 Offset: 0x2B212F4 VA: 0x2B212F4
	public static IntPtr GetFieldClass(IntPtr field) { }

	// RVA: 0x2B21368 Offset: 0x2B21368 VA: 0x2B21368
	public static string GetFieldSignature(IntPtr field) { }

	// RVA: 0x2B2141C Offset: 0x2B2141C VA: 0x2B2141C
	public static IntPtr NewProxyInstance(IntPtr delegateHandle, IntPtr interfaze) { }

	// RVA: 0x2B1FE08 Offset: 0x2B1FE08 VA: 0x2B1FE08
	public static void SetNativeExceptionOnProxy(IntPtr proxy, Exception e, bool methodNotFound) { }

	// RVA: 0x2B214F8 Offset: 0x2B214F8 VA: 0x2B214F8
	private static void .cctor() { }
}

// Namespace: UnityEngine
[UsedByNativeCodeAttribute] // RVA: 0xDDB1C4 Offset: 0xDDB1C4 VA: 0xDDB1C4
