// namespace: (global)
// kind: class
// source: dump.cs lines 58307-58332

private class TypeIdentifiers.Display : TypeNames.ATypeName, TypeIdentifier, TypeName, IEquatable<TypeName> // TypeDefIndex: 410
{
	// Fields
	private string displayName; // 0x10
	private string internal_name; // 0x18

	// Properties
	public override string DisplayName { get; }
	public string InternalName { get; }

	// Methods

	// RVA: 0x284FAD0 Offset: 0x284FAD0 VA: 0x284FAD0
	internal void .ctor(string displayName) { }

	// RVA: 0x284FB04 Offset: 0x284FB04 VA: 0x284FB04 Slot: 6
	public override string get_DisplayName() { }

	// RVA: 0x284FB0C Offset: 0x284FB0C VA: 0x284FB0C Slot: 7
	public string get_InternalName() { }

	// RVA: 0x284FB3C Offset: 0x284FB3C VA: 0x284FB3C
	private string GetInternalName() { }
}

// Namespace: System
