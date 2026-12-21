// namespace: System.Runtime.Remoting
// kind: class
// source: dump.cs lines 91556-91587

public class WellKnownServiceTypeEntry : TypeEntry // TypeDefIndex: 1197
{
	// Fields
	private Type obj_type; // 0x20
	private string obj_uri; // 0x28
	private WellKnownObjectMode obj_mode; // 0x30

	// Properties
	public WellKnownObjectMode Mode { get; }
	public Type ObjectType { get; }
	public string ObjectUri { get; }

	// Methods

	// RVA: 0x1EEB564 Offset: 0x1EEB564 VA: 0x1EEB564
	public void .ctor(string typeName, string assemblyName, string objectUri, WellKnownObjectMode mode) { }

	// RVA: 0x1EEB69C Offset: 0x1EEB69C VA: 0x1EEB69C
	public WellKnownObjectMode get_Mode() { }

	// RVA: 0x1EEB6A4 Offset: 0x1EEB6A4 VA: 0x1EEB6A4
	public Type get_ObjectType() { }

	// RVA: 0x1EEB6AC Offset: 0x1EEB6AC VA: 0x1EEB6AC
	public string get_ObjectUri() { }

	// RVA: 0x1EEB6B4 Offset: 0x1EEB6B4 VA: 0x1EEB6B4 Slot: 3
	public override string ToString() { }
}

// Namespace: System.Runtime.Remoting.Services
[ComVisibleAttribute] // RVA: 0xD91D1C Offset: 0xD91D1C VA: 0xD91D1C
