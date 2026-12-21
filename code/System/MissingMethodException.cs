// namespace: System
// kind: class
// source: dump.cs lines 50002-50033

public class MissingMethodException : MissingMemberException, ISerializable // TypeDefIndex: 272
{
	// Fields
	private string signature; // 0xA0

	// Properties
	public override string Message { get; }

	// Methods

	// RVA: 0x1FD8DC8 Offset: 0x1FD8DC8 VA: 0x1FD8DC8
	public void .ctor() { }

	// RVA: 0x1FD8E38 Offset: 0x1FD8E38 VA: 0x1FD8E38
	public void .ctor(string message) { }

	// RVA: 0x1FD8E68 Offset: 0x1FD8E68 VA: 0x1FD8E68
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1FD8E6C Offset: 0x1FD8E6C VA: 0x1FD8E6C Slot: 5
	public override string get_Message() { }

	// RVA: 0x1FD8F68 Offset: 0x1FD8F68 VA: 0x1FD8F68
	public void .ctor(string className, string methodName) { }

	// RVA: 0x1FD8F9C Offset: 0x1FD8F9C VA: 0x1FD8F9C
	private void .ctor(string className, string methodName, string signature, string message) { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8DF1C Offset: 0xD8DF1C VA: 0xD8DF1C
[Serializable]
