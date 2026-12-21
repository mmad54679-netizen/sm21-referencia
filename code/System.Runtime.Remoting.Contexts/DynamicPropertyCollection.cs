// namespace: System.Runtime.Remoting.Contexts
// kind: class
// source: dump.cs lines 92149-92178

internal class DynamicPropertyCollection // TypeDefIndex: 1213
{
	// Fields
	private ArrayList _properties; // 0x10

	// Properties
	public bool HasProperties { get; }

	// Methods

	// RVA: 0x1A01C64 Offset: 0x1A01C64 VA: 0x1A01C64
	public bool get_HasProperties() { }

	// RVA: 0x1A01F0C Offset: 0x1A01F0C VA: 0x1A01F0C
	public bool RegisterDynamicProperty(IDynamicProperty prop) { }

	// RVA: 0x1A02224 Offset: 0x1A02224 VA: 0x1A02224
	public bool UnregisterDynamicProperty(string name) { }

	// RVA: 0x1A02564 Offset: 0x1A02564 VA: 0x1A02564
	public void NotifyMessage(bool start, IMessage msg, bool client_site, bool async) { }

	// RVA: 0x1A04228 Offset: 0x1A04228 VA: 0x1A04228
	private int FindProperty(string name) { }

	// RVA: 0x1A023DC Offset: 0x1A023DC VA: 0x1A023DC
	public void .ctor() { }
}

// Namespace: 
