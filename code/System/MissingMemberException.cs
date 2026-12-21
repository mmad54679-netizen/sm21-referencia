// namespace: System
// kind: class
// source: dump.cs lines 49968-50001

public class MissingMemberException : MemberAccessException, ISerializable // TypeDefIndex: 271
{
	// Fields
	protected string ClassName; // 0x88
	protected string MemberName; // 0x90
	protected byte[] Signature; // 0x98

	// Properties
	public override string Message { get; }

	// Methods

	// RVA: 0x1FD8BC8 Offset: 0x1FD8BC8 VA: 0x1FD8BC8
	public void .ctor() { }

	// RVA: 0x1FD8760 Offset: 0x1FD8760 VA: 0x1FD8760
	public void .ctor(string message) { }

	// RVA: 0x1FD87E0 Offset: 0x1FD87E0 VA: 0x1FD87E0
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1FD8A40 Offset: 0x1FD8A40 VA: 0x1FD8A40 Slot: 5
	public override string get_Message() { }

	// RVA: 0x1FD8B90 Offset: 0x1FD8B90 VA: 0x1FD8B90
	internal static string FormatSignature(byte[] signature) { }

	// RVA: 0x1FD8C54 Offset: 0x1FD8C54 VA: 0x1FD8C54 Slot: 11
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8DF08 Offset: 0xD8DF08 VA: 0xD8DF08
[Serializable]
