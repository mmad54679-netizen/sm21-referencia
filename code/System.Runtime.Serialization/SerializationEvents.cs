// namespace: System.Runtime.Serialization
// kind: class
// source: dump.cs lines 87875-87913

internal class SerializationEvents // TypeDefIndex: 1095
{
	// Fields
	private List<MethodInfo> m_OnSerializingMethods; // 0x10
	private List<MethodInfo> m_OnSerializedMethods; // 0x18
	private List<MethodInfo> m_OnDeserializingMethods; // 0x20
	private List<MethodInfo> m_OnDeserializedMethods; // 0x28

	// Properties
	internal bool HasOnSerializingEvents { get; }

	// Methods

	// RVA: 0x1EBEBB0 Offset: 0x1EBEBB0 VA: 0x1EBEBB0
	private List<MethodInfo> GetMethodsWithAttribute(Type attribute, Type t) { }

	// RVA: 0x1EBED94 Offset: 0x1EBED94 VA: 0x1EBED94
	internal void .ctor(Type t) { }

	// RVA: 0x1EBEEA0 Offset: 0x1EBEEA0 VA: 0x1EBEEA0
	internal bool get_HasOnSerializingEvents() { }

	// RVA: 0x1EBEEC0 Offset: 0x1EBEEC0 VA: 0x1EBEEC0
	internal void InvokeOnSerializing(object obj, StreamingContext context) { }

	// RVA: 0x1EBD7B0 Offset: 0x1EBD7B0 VA: 0x1EBD7B0
	internal void InvokeOnDeserializing(object obj, StreamingContext context) { }

	// RVA: 0x1EBD4E4 Offset: 0x1EBD4E4 VA: 0x1EBD4E4
	internal void InvokeOnDeserialized(object obj, StreamingContext context) { }

	// RVA: 0x1EBF0F0 Offset: 0x1EBF0F0 VA: 0x1EBF0F0
	internal SerializationEventHandler AddOnSerialized(object obj, SerializationEventHandler handler) { }

	// RVA: 0x1EBD240 Offset: 0x1EBD240 VA: 0x1EBD240
	internal SerializationEventHandler AddOnDeserialized(object obj, SerializationEventHandler handler) { }
}

// Namespace: System.Runtime.Serialization
