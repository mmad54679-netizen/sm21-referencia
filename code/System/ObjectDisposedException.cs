// namespace: System
// kind: class
// source: dump.cs lines 50268-50304

public class ObjectDisposedException : InvalidOperationException // TypeDefIndex: 280
{
	// Fields
	private string objectName; // 0x88

	// Properties
	public override string Message { get; }
	public string ObjectName { get; }

	// Methods

	// RVA: 0x1FE3B8C Offset: 0x1FE3B8C VA: 0x1FE3B8C
	private void .ctor() { }

	// RVA: 0x1FE3C50 Offset: 0x1FE3C50 VA: 0x1FE3C50
	public void .ctor(string objectName) { }

	// RVA: 0x1FE3BEC Offset: 0x1FE3BEC VA: 0x1FE3BEC
	public void .ctor(string objectName, string message) { }

	// RVA: 0x1FE3CBC Offset: 0x1FE3CBC VA: 0x1FE3CBC Slot: 5
	public override string get_Message() { }

	// RVA: 0x1FE3DD0 Offset: 0x1FE3DD0 VA: 0x1FE3DD0
	public string get_ObjectName() { }

	// RVA: 0x1FE3E4C Offset: 0x1FE3E4C VA: 0x1FE3E4C
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1FE3EE4 Offset: 0x1FE3EE4 VA: 0x1FE3EE4 Slot: 11
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }
}

// Namespace: System
[AttributeUsageAttribute] // RVA: 0xD8DFE8 Offset: 0xD8DFE8 VA: 0xD8DFE8
[ComVisibleAttribute] // RVA: 0xD8DFE8 Offset: 0xD8DFE8 VA: 0xD8DFE8
[Serializable]
