// namespace: System.Runtime.Serialization
// kind: struct
// source: dump.cs lines 88271-88305

public struct StreamingContext // TypeDefIndex: 1103
{
	// Fields
	internal object m_additionalContext; // 0x0
	internal StreamingContextStates m_state; // 0x8

	// Properties
	public object Context { get; }
	public StreamingContextStates State { get; }

	// Methods

	// RVA: 0xF494D8 Offset: 0xF494D8 VA: 0xF494D8
	public void .ctor(StreamingContextStates state) { }

	// RVA: 0xF494E4 Offset: 0xF494E4 VA: 0xF494E4
	public void .ctor(StreamingContextStates state, object additional) { }

	// RVA: 0xF494F0 Offset: 0xF494F0 VA: 0xF494F0
	public object get_Context() { }

	// RVA: 0xF494F8 Offset: 0xF494F8 VA: 0xF494F8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF49500 Offset: 0xF49500 VA: 0xF49500 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF49508 Offset: 0xF49508 VA: 0xF49508
	public StreamingContextStates get_State() { }
}

// Namespace: System.Runtime.Serialization
[FlagsAttribute] // RVA: 0xD91AE4 Offset: 0xD91AE4 VA: 0xD91AE4
[ComVisibleAttribute] // RVA: 0xD91AE4 Offset: 0xD91AE4 VA: 0xD91AE4
[Serializable]
