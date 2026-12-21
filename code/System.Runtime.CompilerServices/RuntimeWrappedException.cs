// namespace: System.Runtime.CompilerServices
// kind: class
// source: dump.cs lines 95718-95746

public sealed class RuntimeWrappedException : Exception // TypeDefIndex: 1330
{
	// Fields
	private object m_wrappedException; // 0x88

	// Properties
	public object WrappedException { get; }

	// Methods

	// RVA: 0x19F3ABC Offset: 0x19F3ABC VA: 0x19F3ABC
	private void .ctor(object thrownObject) { }

	// RVA: 0x19F3B6C Offset: 0x19F3B6C VA: 0x19F3B6C
	public object get_WrappedException() { }

	// RVA: 0x19F3B74 Offset: 0x19F3B74 VA: 0x19F3B74 Slot: 11
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x19F3C80 Offset: 0x19F3C80 VA: 0x19F3C80
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x19F3D74 Offset: 0x19F3D74 VA: 0x19F3D74
	internal void .ctor() { }
}

// Namespace: System.Runtime.CompilerServices
[AttributeUsageAttribute] // RVA: 0xD92598 Offset: 0xD92598 VA: 0xD92598
[Serializable]
