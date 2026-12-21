// namespace: System.Reflection
// kind: class
// source: dump.cs lines 62543-62574

internal class MemberInfoSerializationHolder : ISerializable, IObjectReference // TypeDefIndex: 533
{
	// Fields
	private string m_memberName; // 0x10
	private RuntimeType m_reflectedType; // 0x18
	private string m_signature; // 0x20
	private string m_signature2; // 0x28
	private MemberTypes m_memberType; // 0x30
	private SerializationInfo m_info; // 0x38

	// Methods

	// RVA: 0x23DC108 Offset: 0x23DC108 VA: 0x23DC108
	public static void GetSerializationInfo(SerializationInfo info, string name, RuntimeType reflectedClass, string signature, MemberTypes type) { }

	// RVA: 0x23DC118 Offset: 0x23DC118 VA: 0x23DC118
	public static void GetSerializationInfo(SerializationInfo info, string name, RuntimeType reflectedClass, string signature, string signature2, MemberTypes type, Type[] genericArguments) { }

	// RVA: 0x23DC3A4 Offset: 0x23DC3A4 VA: 0x23DC3A4
	internal void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x23DC638 Offset: 0x23DC638 VA: 0x23DC638 Slot: 6
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x23DC6B8 Offset: 0x23DC6B8 VA: 0x23DC6B8 Slot: 7
	public virtual object GetRealObject(StreamingContext context) { }
}

// Namespace: System.Reflection
[FlagsAttribute] // RVA: 0xD8F2B4 Offset: 0xD8F2B4 VA: 0xD8F2B4
[ComVisibleAttribute] // RVA: 0xD8F2B4 Offset: 0xD8F2B4 VA: 0xD8F2B4
[Serializable]
