// namespace: (global)
// kind: class
// source: dump.cs lines 67498-67539

private class StreamReader.NullStreamReader : StreamReader // TypeDefIndex: 644
{
	// Properties
	public override Stream BaseStream { get; }
	public override Encoding CurrentEncoding { get; }

	// Methods

	// RVA: 0x1F9D474 Offset: 0x1F9D474 VA: 0x1F9D474
	internal void .ctor() { }

	// RVA: 0x1F9D514 Offset: 0x1F9D514 VA: 0x1F9D514 Slot: 15
	public override Stream get_BaseStream() { }

	// RVA: 0x1F9D57C Offset: 0x1F9D57C VA: 0x1F9D57C Slot: 14
	public override Encoding get_CurrentEncoding() { }

	// RVA: 0x1F9D584 Offset: 0x1F9D584 VA: 0x1F9D584 Slot: 8
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1F9D588 Offset: 0x1F9D588 VA: 0x1F9D588 Slot: 9
	public override int Peek() { }

	// RVA: 0x1F9D590 Offset: 0x1F9D590 VA: 0x1F9D590 Slot: 10
	public override int Read() { }

	// RVA: 0x1F9D598 Offset: 0x1F9D598 VA: 0x1F9D598 Slot: 11
	public override int Read(char[] buffer, int index, int count) { }

	// RVA: 0x1F9D5A0 Offset: 0x1F9D5A0 VA: 0x1F9D5A0 Slot: 13
	public override string ReadLine() { }

	// RVA: 0x1F9D5A8 Offset: 0x1F9D5A8 VA: 0x1F9D5A8 Slot: 12
	public override string ReadToEnd() { }

	// RVA: 0x1F9D5F8 Offset: 0x1F9D5F8 VA: 0x1F9D5F8 Slot: 16
	internal override int ReadBuffer() { }
}

// Namespace: System.IO
[ComVisibleAttribute] // RVA: 0xD8FEB4 Offset: 0xD8FEB4 VA: 0xD8FEB4
[Serializable]
