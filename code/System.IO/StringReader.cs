// namespace: System.IO
// kind: class
// source: dump.cs lines 67649-67685

public class StringReader : TextReader // TypeDefIndex: 646
{
	// Fields
	private string _s; // 0x18
	private int _pos; // 0x20
	private int _length; // 0x24

	// Methods

	// RVA: 0x1F9E928 Offset: 0x1F9E928 VA: 0x1F9E928
	public void .ctor(string s) { }

	// RVA: 0x1F9E9F4 Offset: 0x1F9E9F4 VA: 0x1F9E9F4 Slot: 7
	public override void Close() { }

	// RVA: 0x1F9EA04 Offset: 0x1F9EA04 VA: 0x1F9EA04 Slot: 8
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1F9EA0C Offset: 0x1F9EA0C VA: 0x1F9EA0C Slot: 9
	public override int Peek() { }

	// RVA: 0x1F9EA4C Offset: 0x1F9EA4C VA: 0x1F9EA4C Slot: 10
	public override int Read() { }

	// RVA: 0x1F9EA94 Offset: 0x1F9EA94 VA: 0x1F9EA94 Slot: 11
	public override int Read([In] [Out] char[] buffer, int index, int count) { }

	// RVA: 0x1F9EC74 Offset: 0x1F9EC74 VA: 0x1F9EC74 Slot: 12
	public override string ReadToEnd() { }

	// RVA: 0x1F9ECBC Offset: 0x1F9ECBC VA: 0x1F9ECBC Slot: 13
	public override string ReadLine() { }
}

// Namespace: System.IO
[ComVisibleAttribute] // RVA: 0xD8FEDC Offset: 0xD8FEDC VA: 0xD8FEDC
[Serializable]
