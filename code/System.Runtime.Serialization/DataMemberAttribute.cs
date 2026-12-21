// namespace: System.Runtime.Serialization
// kind: class
// source: dump.cs lines 308916-308946

public sealed class DataMemberAttribute : Attribute // TypeDefIndex: 5006
{
	// Fields
	private string name; // 0x10
	private int order; // 0x18
	private bool isRequired; // 0x1C
	private bool emitDefaultValue; // 0x1D

	// Properties
	public string Name { get; }
	public int Order { get; }
	public bool IsRequired { get; }
	public bool EmitDefaultValue { get; }

	// Methods

	// RVA: 0x2BD3218 Offset: 0x2BD3218 VA: 0x2BD3218
	public string get_Name() { }

	// RVA: 0x2BD3220 Offset: 0x2BD3220 VA: 0x2BD3220
	public int get_Order() { }

	// RVA: 0x2BD3228 Offset: 0x2BD3228 VA: 0x2BD3228
	public bool get_IsRequired() { }

	// RVA: 0x2BD3230 Offset: 0x2BD3230 VA: 0x2BD3230
	public bool get_EmitDefaultValue() { }
}

// Namespace: System.Runtime.Serialization
[AttributeUsageAttribute] // RVA: 0xDF3D54 Offset: 0xDF3D54 VA: 0xDF3D54
