// namespace: System.Runtime.Remoting
// kind: class
// source: dump.cs lines 90527-90557

public class ActivatedClientTypeEntry : TypeEntry // TypeDefIndex: 1168
{
	// Fields
	private string applicationUrl; // 0x20
	private Type obj_type; // 0x28

	// Properties
	public string ApplicationUrl { get; }
	public IContextAttribute[] ContextAttributes { get; }
	public Type ObjectType { get; }

	// Methods

	// RVA: 0x19F63A0 Offset: 0x19F63A0 VA: 0x19F63A0
	public void .ctor(string typeName, string assemblyName, string appUrl) { }

	// RVA: 0x19F64D8 Offset: 0x19F64D8 VA: 0x19F64D8
	public string get_ApplicationUrl() { }

	// RVA: 0x19F64E0 Offset: 0x19F64E0 VA: 0x19F64E0
	public IContextAttribute[] get_ContextAttributes() { }

	// RVA: 0x19F64E8 Offset: 0x19F64E8 VA: 0x19F64E8
	public Type get_ObjectType() { }

	// RVA: 0x19F64F0 Offset: 0x19F64F0 VA: 0x19F64F0 Slot: 3
	public override string ToString() { }
}

// Namespace: System.Runtime.Remoting
[ComVisibleAttribute] // RVA: 0xD91C04 Offset: 0xD91C04 VA: 0xD91C04
