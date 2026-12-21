// namespace: System.IO
// kind: class
// source: dump.cs lines 66328-66368

public class FileNotFoundException : IOException // TypeDefIndex: 622
{
	// Fields
	private string _fileName; // 0x90
	private string _fusionLog; // 0x98

	// Properties
	public override string Message { get; }
	public string FusionLog { get; }

	// Methods

	// RVA: 0x1E25110 Offset: 0x1E25110 VA: 0x1E25110
	public void .ctor() { }

	// RVA: 0x1E25184 Offset: 0x1E25184 VA: 0x1E25184
	public void .ctor(string message) { }

	// RVA: 0x1E2348C Offset: 0x1E2348C VA: 0x1E2348C
	public void .ctor(string message, string fileName) { }

	// RVA: 0x1E251B8 Offset: 0x1E251B8 VA: 0x1E251B8 Slot: 5
	public override string get_Message() { }

	// RVA: 0x1E251DC Offset: 0x1E251DC VA: 0x1E251DC
	private void SetMessageField() { }

	// RVA: 0x1E25260 Offset: 0x1E25260 VA: 0x1E25260 Slot: 3
	public override string ToString() { }

	// RVA: 0x1E25520 Offset: 0x1E25520 VA: 0x1E25520
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1E25648 Offset: 0x1E25648 VA: 0x1E25648
	public string get_FusionLog() { }

	// RVA: 0x1E25650 Offset: 0x1E25650 VA: 0x1E25650 Slot: 11
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }
}

// Namespace: System.IO
