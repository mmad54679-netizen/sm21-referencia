// namespace: System.Runtime.Remoting.Messaging
// kind: class
// source: dump.cs lines 93043-93091

public sealed class LogicalCallContext : ISerializable, ICloneable // TypeDefIndex: 1258
{
	// Fields
	private static Type s_callContextType; // 0x0
	private const string s_CorrelationMgrSlotName = "System.Diagnostics.Trace.CorrelationManagerSlot";
	private Hashtable m_Datastore; // 0x10
	private CallContextRemotingData m_RemotingData; // 0x18
	private CallContextSecurityData m_SecurityData; // 0x20
	private object m_HostContext; // 0x28
	private bool m_IsCorrelationMgr; // 0x30
	private Header[] _sendHeaders; // 0x38
	private Header[] _recvHeaders; // 0x40

	// Properties
	public bool HasInfo { get; }
	private bool HasUserData { get; }
	private Hashtable Datastore { get; }

	// Methods

	// RVA: 0x1ED5FC8 Offset: 0x1ED5FC8 VA: 0x1ED5FC8
	internal void .ctor() { }

	// RVA: 0x1ED5FD0 Offset: 0x1ED5FD0 VA: 0x1ED5FD0
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1ED62CC Offset: 0x1ED62CC VA: 0x1ED62CC Slot: 4
	public void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1ED6614 Offset: 0x1ED6614 VA: 0x1ED6614 Slot: 5
	public object Clone() { }

	// RVA: 0x1ED6BF4 Offset: 0x1ED6BF4 VA: 0x1ED6BF4
	internal void Merge(LogicalCallContext lc) { }

	// RVA: 0x1ED6E34 Offset: 0x1ED6E34 VA: 0x1ED6E34
	public bool get_HasInfo() { }

	// RVA: 0x1ED65E4 Offset: 0x1ED65E4 VA: 0x1ED65E4
	private bool get_HasUserData() { }

	// RVA: 0x1ED6260 Offset: 0x1ED6260 VA: 0x1ED6260
	private Hashtable get_Datastore() { }

	// RVA: 0x1ED6EAC Offset: 0x1ED6EAC VA: 0x1ED6EAC
	private static void .cctor() { }
}

// Namespace: 
