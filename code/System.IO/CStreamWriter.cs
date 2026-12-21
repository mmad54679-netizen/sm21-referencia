// namespace: System.IO
// kind: class
// source: dump.cs lines 69185-69217

internal class CStreamWriter : StreamWriter // TypeDefIndex: 680
{
	// Fields
	private TermInfoDriver driver; // 0x68

	// Methods

	// RVA: 0x1E1F634 Offset: 0x1E1F634 VA: 0x1E1F634
	public void .ctor(Stream stream, Encoding encoding, bool leaveOpen) { }

	// RVA: 0x1E1F738 Offset: 0x1E1F738 VA: 0x1E1F738 Slot: 15
	public override void Write(char[] buffer, int index, int count) { }

	// RVA: 0x1E1FA80 Offset: 0x1E1FA80 VA: 0x1E1FA80 Slot: 13
	public override void Write(char val) { }

	// RVA: 0x1E1FCE8 Offset: 0x1E1FCE8 VA: 0x1E1FCE8
	public void InternalWriteString(string val) { }

	// RVA: 0x1E1FC14 Offset: 0x1E1FC14 VA: 0x1E1FC14
	public void InternalWriteChar(char val) { }

	// RVA: 0x1E1FDBC Offset: 0x1E1FDBC VA: 0x1E1FDBC
	public void InternalWriteChars(char[] buffer, int n) { }

	// RVA: 0x1E1FE9C Offset: 0x1E1FE9C VA: 0x1E1FE9C Slot: 14
	public override void Write(char[] val) { }

	// RVA: 0x1E1FEC4 Offset: 0x1E1FEC4 VA: 0x1E1FEC4 Slot: 16
	public override void Write(string val) { }
}

// Namespace: System.Globalization
