// namespace: System.Runtime.Serialization
// kind: class
// source: dump.cs lines 87727-87745

public sealed class SafeSerializationEventArgs : EventArgs // TypeDefIndex: 1086
{
	// Fields
	private StreamingContext m_streamingContext; // 0x10
	private List<object> m_serializedStates; // 0x20

	// Properties
	internal IList<object> SerializedStates { get; }

	// Methods

	// RVA: 0x1EBDAB0 Offset: 0x1EBDAB0 VA: 0x1EBDAB0
	internal void .ctor(StreamingContext streamingContext) { }

	// RVA: 0x1EBDB58 Offset: 0x1EBDB58 VA: 0x1EBDB58
	internal IList<object> get_SerializedStates() { }
}

// Namespace: System.Runtime.Serialization
