// namespace: System.Runtime.Serialization
// kind: class
// source: dump.cs lines 87756-87800

internal sealed class SafeSerializationManager : IObjectReference, ISerializable // TypeDefIndex: 1088
{
	// Fields
	private IList<object> m_serializedStates; // 0x10
	private SerializationInfo m_savedSerializationInfo; // 0x18
	private object m_realObject; // 0x20
	private RuntimeType m_realType; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xD96FC8 Offset: 0xD96FC8 VA: 0xD96FC8
	private EventHandler<SafeSerializationEventArgs> SerializeObjectState; // 0x30
	private const string RealTypeSerializationName = "CLR_SafeSerializationManager_RealType";

	// Properties
	internal bool IsActive { get; }

	// Methods

	// RVA: 0x1EBDB60 Offset: 0x1EBDB60 VA: 0x1EBDB60
	internal void .ctor() { }

	// RVA: 0x1EBDB68 Offset: 0x1EBDB68 VA: 0x1EBDB68
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1EBE034 Offset: 0x1EBE034 VA: 0x1EBE034
	internal bool get_IsActive() { }

	// RVA: 0x1EBE044 Offset: 0x1EBE044 VA: 0x1EBE044
	internal void CompleteSerialization(object serializedObject, SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1EBE3CC Offset: 0x1EBE3CC VA: 0x1EBE3CC
	internal void CompleteDeserialization(object deserializedObject) { }

	// RVA: 0x1EBE6E8 Offset: 0x1EBE6E8 VA: 0x1EBE6E8 Slot: 5
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1EBE790 Offset: 0x1EBE790 VA: 0x1EBE790 Slot: 4
	private object System.Runtime.Serialization.IObjectReference.GetRealObject(StreamingContext context) { }

	[OnDeserializedAttribute] // RVA: 0xD9A9E4 Offset: 0xD9A9E4 VA: 0xD9A9E4
	// RVA: 0x1EBEA2C Offset: 0x1EBEA2C VA: 0x1EBEA2C
	private void OnDeserialized(StreamingContext context) { }
}

// Namespace: System.Runtime.Serialization
[AttributeUsageAttribute] // RVA: 0xD91900 Offset: 0xD91900 VA: 0xD91900
[ComVisibleAttribute] // RVA: 0xD91900 Offset: 0xD91900 VA: 0xD91900
