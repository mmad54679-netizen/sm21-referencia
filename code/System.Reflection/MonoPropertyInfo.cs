// namespace: System.Reflection
// kind: struct
// source: dump.cs lines 64717-64740

internal struct MonoPropertyInfo // TypeDefIndex: 586
{
	// Fields
	public Type parent; // 0x0
	public Type declaring_type; // 0x8
	public string name; // 0x10
	public MethodInfo get_method; // 0x18
	public MethodInfo set_method; // 0x20
	public PropertyAttributes attrs; // 0x28

	// Methods

	// RVA: 0x23E15F8 Offset: 0x23E15F8 VA: 0x23E15F8
	internal static void get_property_info(MonoProperty prop, ref MonoPropertyInfo info, PInfo req_info) { }

	// RVA: 0x23E2798 Offset: 0x23E2798 VA: 0x23E2798
	internal static Type[] GetTypeModifiers(MonoProperty prop, bool optional) { }

	// RVA: 0x23E1E58 Offset: 0x23E1E58 VA: 0x23E1E58
	internal static object get_default_value(MonoProperty prop) { }
}

// Namespace: System.Reflection
[FlagsAttribute] // RVA: 0xD8FBDC Offset: 0xD8FBDC VA: 0xD8FBDC
