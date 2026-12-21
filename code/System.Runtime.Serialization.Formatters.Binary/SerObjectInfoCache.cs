// namespace: System.Runtime.Serialization.Formatters.Binary
// kind: class
// source: dump.cs lines 89698-89717

internal sealed class SerObjectInfoCache // TypeDefIndex: 1151
{
	// Fields
	internal string fullTypeName; // 0x10
	internal string assemblyString; // 0x18
	internal bool hasTypeForwardedFrom; // 0x20
	internal MemberInfo[] memberInfos; // 0x28
	internal string[] memberNames; // 0x30
	internal Type[] memberTypes; // 0x38

	// Methods

	// RVA: 0x1D7C4A8 Offset: 0x1D7C4A8 VA: 0x1D7C4A8
	internal void .ctor(string typeName, string assemblyName, bool hasTypeForwardedFrom) { }

	// RVA: 0x1D7C168 Offset: 0x1D7C168 VA: 0x1D7C168
	internal void .ctor(Type type) { }
}

// Namespace: System.Runtime.Serialization.Formatters.Binary
