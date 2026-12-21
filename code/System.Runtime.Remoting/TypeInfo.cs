// namespace: System.Runtime.Remoting
// kind: class
// source: dump.cs lines 91489-91512

internal class TypeInfo : IRemotingTypeInfo // TypeDefIndex: 1194
{
	// Fields
	private string serverType; // 0x10
	private string[] serverHierarchy; // 0x18
	private string[] interfacesImplemented; // 0x20

	// Properties
	public string TypeName { get; }

	// Methods

	// RVA: 0x1EE014C Offset: 0x1EE014C VA: 0x1EE014C
	public void .ctor(Type type) { }

	// RVA: 0x1EEB184 Offset: 0x1EEB184 VA: 0x1EEB184 Slot: 4
	public string get_TypeName() { }

	// RVA: 0x1EEB18C Offset: 0x1EEB18C VA: 0x1EEB18C Slot: 5
	public bool CanCastTo(Type fromType, object o) { }
}

// Namespace: System.Runtime.Remoting
[ComVisibleAttribute] // RVA: 0xD91CE0 Offset: 0xD91CE0 VA: 0xD91CE0
