// namespace: System.Runtime.Serialization
// kind: class
// source: dump.cs lines 88246-88270

public sealed class SerializationObjectManager // TypeDefIndex: 1102
{
	// Fields
	private Hashtable m_objectSeenTable; // 0x10
	private SerializationEventHandler m_onSerializedHandler; // 0x18
	private StreamingContext m_context; // 0x20

	// Methods

	// RVA: 0x1EC1624 Offset: 0x1EC1624 VA: 0x1EC1624
	public void .ctor(StreamingContext context) { }

	// RVA: 0x1EC16C4 Offset: 0x1EC16C4 VA: 0x1EC16C4
	public void RegisterObject(object obj) { }

	// RVA: 0x1EC1894 Offset: 0x1EC1894 VA: 0x1EC1894
	public void RaiseOnSerializedEvent() { }

	// RVA: 0x1EC17F0 Offset: 0x1EC17F0 VA: 0x1EC17F0
	private void AddOnSerialized(object obj) { }
}

// Namespace: System.Runtime.Serialization
[ComVisibleAttribute] // RVA: 0xD91AD0 Offset: 0xD91AD0 VA: 0xD91AD0
[Serializable]
