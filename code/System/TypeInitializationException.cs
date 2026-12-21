// namespace: System
// kind: class
// source: dump.cs lines 53573-53601

public sealed class TypeInitializationException : SystemException // TypeDefIndex: 324
{
	// Fields
	private string _typeName; // 0x88

	// Properties
	public string TypeName { get; }

	// Methods

	// RVA: 0x284FC48 Offset: 0x284FC48 VA: 0x284FC48
	private void .ctor() { }

	// RVA: 0x284FCBC Offset: 0x284FCBC VA: 0x284FCBC
	public void .ctor(string fullTypeName, Exception innerException) { }

	// RVA: 0x284FDA8 Offset: 0x284FDA8 VA: 0x284FDA8
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x284FE40 Offset: 0x284FE40 VA: 0x284FE40
	public string get_TypeName() { }

	// RVA: 0x284FE9C Offset: 0x284FE9C VA: 0x284FE9C Slot: 11
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8E558 Offset: 0xD8E558 VA: 0xD8E558
[Serializable]
