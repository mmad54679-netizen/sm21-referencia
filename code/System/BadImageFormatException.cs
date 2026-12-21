// namespace: System
// kind: class
// source: dump.cs lines 44409-44452

public class BadImageFormatException : SystemException // TypeDefIndex: 177
{
	// Fields
	private string _fileName; // 0x88
	private string _fusionLog; // 0x90

	// Properties
	public override string Message { get; }
	public string FusionLog { get; }

	// Methods

	// RVA: 0x1FFACA8 Offset: 0x1FFACA8 VA: 0x1FFACA8
	public void .ctor() { }

	// RVA: 0x1FFAD1C Offset: 0x1FFAD1C VA: 0x1FFAD1C
	public void .ctor(string message) { }

	// RVA: 0x1FFAD50 Offset: 0x1FFAD50 VA: 0x1FFAD50
	public void .ctor(string message, Exception inner) { }

	// RVA: 0x1FFAD84 Offset: 0x1FFAD84 VA: 0x1FFAD84
	public void .ctor(string message, string fileName) { }

	// RVA: 0x1FFADC4 Offset: 0x1FFADC4 VA: 0x1FFADC4 Slot: 5
	public override string get_Message() { }

	// RVA: 0x1FFADE8 Offset: 0x1FFADE8 VA: 0x1FFADE8
	private void SetMessageField() { }

	// RVA: 0x1FFAE70 Offset: 0x1FFAE70 VA: 0x1FFAE70 Slot: 3
	public override string ToString() { }

	// RVA: 0x1FFB130 Offset: 0x1FFB130 VA: 0x1FFB130
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1FFB258 Offset: 0x1FFB258 VA: 0x1FFB258
	public string get_FusionLog() { }

	// RVA: 0x1FFB260 Offset: 0x1FFB260 VA: 0x1FFB260 Slot: 11
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }
}

// Namespace: System
