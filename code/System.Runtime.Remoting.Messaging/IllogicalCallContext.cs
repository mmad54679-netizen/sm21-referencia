// namespace: System.Runtime.Remoting.Messaging
// kind: class
// source: dump.cs lines 93008-93042

internal class IllogicalCallContext // TypeDefIndex: 1257
{
	// Fields
	private Hashtable m_Datastore; // 0x10
	private object m_HostContext; // 0x18

	// Properties
	private Hashtable Datastore { get; }
	internal object HostContext { get; set; }
	internal bool HasUserData { get; }

	// Methods

	// RVA: 0x1ED5CBC Offset: 0x1ED5CBC VA: 0x1ED5CBC
	private Hashtable get_Datastore() { }

	// RVA: 0x1ED5D28 Offset: 0x1ED5D28 VA: 0x1ED5D28
	internal object get_HostContext() { }

	// RVA: 0x1ED5D30 Offset: 0x1ED5D30 VA: 0x1ED5D30
	internal void set_HostContext(object value) { }

	// RVA: 0x1ED5D38 Offset: 0x1ED5D38 VA: 0x1ED5D38
	internal bool get_HasUserData() { }

	// RVA: 0x1ED5D68 Offset: 0x1ED5D68 VA: 0x1ED5D68
	public IllogicalCallContext CreateCopy() { }

	// RVA: 0x1ED5FC0 Offset: 0x1ED5FC0 VA: 0x1ED5FC0
	public void .ctor() { }
}

// Namespace: System.Runtime.Remoting.Messaging
[ComVisibleAttribute] // RVA: 0xD9213C Offset: 0xD9213C VA: 0xD9213C
[Serializable]
