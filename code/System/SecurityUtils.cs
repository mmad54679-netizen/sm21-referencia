// namespace: System
// kind: class
// source: dump.cs lines 210279-210314

internal static class SecurityUtils // TypeDefIndex: 2555
{
	// Methods

	// RVA: 0x1FBECEC Offset: 0x1FBECEC VA: 0x1FBECEC
	private static void DemandReflectionAccess(Type type) { }

	// RVA: 0x1FBECF0 Offset: 0x1FBECF0 VA: 0x1FBECF0
	private static void DemandGrantSet(Assembly assembly) { }

	// RVA: 0x1FBECF4 Offset: 0x1FBECF4 VA: 0x1FBECF4
	private static bool HasReflectionPermission(Type type) { }

	// RVA: 0x1FBED34 Offset: 0x1FBED34 VA: 0x1FBED34
	internal static object SecureCreateInstance(Type type) { }

	// RVA: 0x1FBED40 Offset: 0x1FBED40 VA: 0x1FBED40
	internal static object SecureCreateInstance(Type type, object[] args, bool allowNonPublic) { }

	// RVA: 0x1FBEE64 Offset: 0x1FBEE64 VA: 0x1FBEE64
	internal static object SecureCreateInstance(Type type, object[] args) { }

	// RVA: 0x1FBEE6C Offset: 0x1FBEE6C VA: 0x1FBEE6C
	internal static object SecureConstructorInvoke(Type type, Type[] argTypes, object[] args, bool allowNonPublic) { }

	// RVA: 0x1FBEE78 Offset: 0x1FBEE78 VA: 0x1FBEE78
	internal static object SecureConstructorInvoke(Type type, Type[] argTypes, object[] args, bool allowNonPublic, BindingFlags extraFlags) { }

	// RVA: 0x1FBF018 Offset: 0x1FBF018 VA: 0x1FBF018
	private static bool GenericArgumentsAreVisible(MethodInfo method) { }

	// RVA: 0x1FBF0C4 Offset: 0x1FBF0C4 VA: 0x1FBF0C4
	internal static object MethodInfoInvoke(MethodInfo method, object target, object[] args) { }
}

// Namespace: System
