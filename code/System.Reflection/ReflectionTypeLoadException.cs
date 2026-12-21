// namespace: System.Reflection
// kind: class
// source: dump.cs lines 62965-62988

public sealed class ReflectionTypeLoadException : SystemException, ISerializable // TypeDefIndex: 545
{
	// Fields
	private Type[] _classes; // 0x88
	private Exception[] _exceptions; // 0x90

	// Methods

	// RVA: 0x23E3B64 Offset: 0x23E3B64 VA: 0x23E3B64
	private void .ctor() { }

	// RVA: 0x23E3BD8 Offset: 0x23E3BD8 VA: 0x23E3BD8
	public void .ctor(Type[] classes, Exception[] exceptions) { }

	// RVA: 0x23E3C24 Offset: 0x23E3C24 VA: 0x23E3C24
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x23E3D84 Offset: 0x23E3D84 VA: 0x23E3D84 Slot: 11
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }
}

// Namespace: System.Reflection
[ComVisibleAttribute] // RVA: 0xD8F5C4 Offset: 0xD8F5C4 VA: 0xD8F5C4
[Serializable]
