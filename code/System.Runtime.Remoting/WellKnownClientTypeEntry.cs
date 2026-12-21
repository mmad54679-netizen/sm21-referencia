// namespace: System.Runtime.Remoting
// kind: class
// source: dump.cs lines 91513-91545

public class WellKnownClientTypeEntry : TypeEntry // TypeDefIndex: 1195
{
	// Fields
	private Type obj_type; // 0x20
	private string obj_url; // 0x28
	private string app_url; // 0x30

	// Properties
	public string ApplicationUrl { get; }
	public Type ObjectType { get; }
	public string ObjectUrl { get; }

	// Methods

	// RVA: 0x1EEB3FC Offset: 0x1EEB3FC VA: 0x1EEB3FC
	public void .ctor(string typeName, string assemblyName, string objectUrl) { }

	// RVA: 0x1EEB530 Offset: 0x1EEB530 VA: 0x1EEB530
	public string get_ApplicationUrl() { }

	// RVA: 0x1EEB538 Offset: 0x1EEB538 VA: 0x1EEB538
	public Type get_ObjectType() { }

	// RVA: 0x1EEB540 Offset: 0x1EEB540 VA: 0x1EEB540
	public string get_ObjectUrl() { }

	// RVA: 0x1EEB548 Offset: 0x1EEB548 VA: 0x1EEB548 Slot: 3
	public override string ToString() { }
}

// Namespace: System.Runtime.Remoting
[ComVisibleAttribute] // RVA: 0xD91CF4 Offset: 0xD91CF4 VA: 0xD91CF4
[Serializable]
