// namespace: System.IO
// kind: class
// source: dump.cs lines 66285-66327

public class FileLoadException : IOException // TypeDefIndex: 621
{
	// Fields
	private string _fileName; // 0x90
	private string _fusionLog; // 0x98

	// Properties
	public override string Message { get; }
	public string FusionLog { get; }

	// Methods

	// RVA: 0x1E249F4 Offset: 0x1E249F4 VA: 0x1E249F4
	public void .ctor() { }

	// RVA: 0x1E24A68 Offset: 0x1E24A68 VA: 0x1E24A68
	public void .ctor(string message) { }

	// RVA: 0x1E24A9C Offset: 0x1E24A9C VA: 0x1E24A9C Slot: 5
	public override string get_Message() { }

	// RVA: 0x1E24ACC Offset: 0x1E24ACC VA: 0x1E24ACC
	private void SetMessageField() { }

	// RVA: 0x1E24B7C Offset: 0x1E24B7C VA: 0x1E24B7C Slot: 3
	public override string ToString() { }

	// RVA: 0x1E24E3C Offset: 0x1E24E3C VA: 0x1E24E3C
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1E24F64 Offset: 0x1E24F64 VA: 0x1E24F64
	public string get_FusionLog() { }

	// RVA: 0x1E24F6C Offset: 0x1E24F6C VA: 0x1E24F6C Slot: 11
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1E24B00 Offset: 0x1E24B00 VA: 0x1E24B00
	internal static string FormatFileLoadExceptionMessage(string fileName, int hResult) { }
}

// Namespace: System.IO
[ComVisibleAttribute] // RVA: 0xD8FDF8 Offset: 0xD8FDF8 VA: 0xD8FDF8
[Serializable]
