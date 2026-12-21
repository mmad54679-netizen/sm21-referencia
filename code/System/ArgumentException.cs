// namespace: System
// kind: class
// source: dump.cs lines 43767-43804

public class ArgumentException : SystemException, ISerializable // TypeDefIndex: 166
{
	// Fields
	private string m_paramName; // 0x88

	// Properties
	public override string Message { get; }

	// Methods

	// RVA: 0x1FF17E4 Offset: 0x1FF17E4 VA: 0x1FF17E4
	public void .ctor() { }

	// RVA: 0x1FEB87C Offset: 0x1FEB87C VA: 0x1FEB87C
	public void .ctor(string message) { }

	// RVA: 0x1FF1858 Offset: 0x1FF1858 VA: 0x1FF1858
	public void .ctor(string message, Exception innerException) { }

	// RVA: 0x1FF188C Offset: 0x1FF188C VA: 0x1FF188C
	public void .ctor(string message, string paramName, Exception innerException) { }

	// RVA: 0x1FEEA64 Offset: 0x1FEEA64 VA: 0x1FEEA64
	public void .ctor(string message, string paramName) { }

	// RVA: 0x1FF18CC Offset: 0x1FF18CC VA: 0x1FF18CC
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1FF1964 Offset: 0x1FF1964 VA: 0x1FF1964 Slot: 5
	public override string get_Message() { }

	// RVA: 0x1FF1A78 Offset: 0x1FF1A78 VA: 0x1FF1A78 Slot: 11
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8D7F0 Offset: 0xD8D7F0 VA: 0xD8D7F0
[Serializable]
