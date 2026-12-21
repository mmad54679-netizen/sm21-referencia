// namespace: System.Reflection
// kind: class
// source: dump.cs lines 62923-62947

public sealed class Pointer : ISerializable // TypeDefIndex: 543
{
	// Fields
	private void* _ptr; // 0x10
	private RuntimeType _ptrType; // 0x18

	// Methods

	// RVA: 0x23E3420 Offset: 0x23E3420 VA: 0x23E3420
	private void .ctor() { }

	// RVA: 0x23E3428 Offset: 0x23E3428 VA: 0x23E3428
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x23E357C Offset: 0x23E357C VA: 0x23E357C
	public static object Box(void* ptr, Type type) { }

	// RVA: 0x23E3738 Offset: 0x23E3738 VA: 0x23E3738 Slot: 4
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }
}

// Namespace: System.Reflection
[ComVisibleAttribute] // RVA: 0xD8F574 Offset: 0xD8F574 VA: 0xD8F574
[FlagsAttribute] // RVA: 0xD8F574 Offset: 0xD8F574 VA: 0xD8F574
[Serializable]
