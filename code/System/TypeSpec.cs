// namespace: System
// kind: class
// source: dump.cs lines 58388-58449

internal class TypeSpec // TypeDefIndex: 414
{
	// Fields
	private TypeIdentifier name; // 0x10
	private string assembly_name; // 0x18
	private List<TypeIdentifier> nested; // 0x20
	private List<TypeSpec> generic_params; // 0x28
	private List<ModifierSpec> modifier_spec; // 0x30
	private bool is_byref; // 0x38
	private string display_fullname; // 0x40

	// Properties
	internal bool HasModifiers { get; }
	internal string DisplayFullName { get; }

	// Methods

	// RVA: 0x2850E68 Offset: 0x2850E68 VA: 0x2850E68
	internal bool get_HasModifiers() { }

	// RVA: 0x2850E78 Offset: 0x2850E78 VA: 0x2850E78
	private string GetDisplayFullName(TypeSpec.DisplayNameFormat flags) { }

	// RVA: 0x28512D0 Offset: 0x28512D0 VA: 0x28512D0
	private StringBuilder GetModifierString(StringBuilder sb) { }

	// RVA: 0x285129C Offset: 0x285129C VA: 0x285129C
	internal string get_DisplayFullName() { }

	// RVA: 0x285045C Offset: 0x285045C VA: 0x285045C
	internal static TypeSpec Parse(string typeName) { }

	// RVA: 0x284FB44 Offset: 0x284FB44 VA: 0x284FB44
	internal static string UnescapeInternalName(string displayName) { }

	// RVA: 0x2850544 Offset: 0x2850544 VA: 0x2850544
	internal Type Resolve(Func<AssemblyName, Assembly> assemblyResolver, Func<Assembly, string, bool, Type> typeResolver, bool throwOnError, bool ignoreCase) { }

	// RVA: 0x2851F64 Offset: 0x2851F64 VA: 0x2851F64
	private void AddName(string type_name) { }

	// RVA: 0x2852038 Offset: 0x2852038 VA: 0x2852038
	private void AddModifier(ModifierSpec md) { }

	// RVA: 0x28520D0 Offset: 0x28520D0 VA: 0x28520D0
	private static void SkipSpace(string name, ref int pos) { }

	// RVA: 0x2852198 Offset: 0x2852198 VA: 0x2852198
	private static void BoundCheck(int idx, string s) { }

	// RVA: 0x2852034 Offset: 0x2852034 VA: 0x2852034
	private static TypeIdentifier ParsedTypeIdentifier(string displayName) { }

	// RVA: 0x2851464 Offset: 0x2851464 VA: 0x2851464
	private static TypeSpec Parse(string name, ref int p, bool is_recurse, bool allow_aqn) { }

	// RVA: 0x2852240 Offset: 0x2852240 VA: 0x2852240
	public void .ctor() { }
}

// Namespace: 
[FlagsAttribute] // RVA: 0xD8E918 Offset: 0xD8E918 VA: 0xD8E918
