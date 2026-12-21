// namespace: System.Reflection
// kind: struct
// source: dump.cs lines 64274-64316

internal struct MonoMethodInfo // TypeDefIndex: 577
{
	// Fields
	private Type parent; // 0x0
	private Type ret; // 0x8
	internal MethodAttributes attrs; // 0x10
	internal MethodImplAttributes iattrs; // 0x14
	private CallingConventions callconv; // 0x18

	// Methods

	// RVA: 0x23E0E08 Offset: 0x23E0E08 VA: 0x23E0E08
	private static void get_method_info(IntPtr handle, out MonoMethodInfo info) { }

	// RVA: 0x23E0E0C Offset: 0x23E0E0C VA: 0x23E0E0C
	private static int get_method_attributes(IntPtr handle) { }

	// RVA: 0x23E08DC Offset: 0x23E08DC VA: 0x23E08DC
	internal static MonoMethodInfo GetMethodInfo(IntPtr handle) { }

	// RVA: 0x23DF0A4 Offset: 0x23DF0A4 VA: 0x23DF0A4
	internal static Type GetDeclaringType(IntPtr handle) { }

	// RVA: 0x23E0178 Offset: 0x23E0178 VA: 0x23E0178
	internal static Type GetReturnType(IntPtr handle) { }

	// RVA: 0x23DEFDC Offset: 0x23DEFDC VA: 0x23DEFDC
	internal static MethodAttributes GetAttributes(IntPtr handle) { }

	// RVA: 0x23DF010 Offset: 0x23DF010 VA: 0x23DF010
	internal static CallingConventions GetCallingConvention(IntPtr handle) { }

	// RVA: 0x23DE7C8 Offset: 0x23DE7C8 VA: 0x23DE7C8
	internal static MethodImplAttributes GetMethodImplementationFlags(IntPtr handle) { }

	// RVA: 0x23E0E10 Offset: 0x23E0E10 VA: 0x23E0E10
	private static ParameterInfo[] get_parameter_info(IntPtr handle, MemberInfo member) { }

	// RVA: 0x23DE800 Offset: 0x23DE800 VA: 0x23DE800
	internal static ParameterInfo[] GetParametersInfo(IntPtr handle, MemberInfo member) { }
}

// Namespace: System.Reflection
