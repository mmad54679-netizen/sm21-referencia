// namespace: System.IO
// kind: class
// source: dump.cs lines 69100-69133

internal class UnexceptionalStreamReader : StreamReader // TypeDefIndex: 677
{
	// Fields
	private static bool[] newline; // 0x0
	private static char newlineChar; // 0x8

	// Methods

	// RVA: 0x1FA1204 Offset: 0x1FA1204 VA: 0x1FA1204
	private static void .cctor() { }

	// RVA: 0x1FA12A8 Offset: 0x1FA12A8 VA: 0x1FA12A8
	public void .ctor(Stream stream, Encoding encoding) { }

	// RVA: 0x1FA1324 Offset: 0x1FA1324 VA: 0x1FA1324 Slot: 9
	public override int Peek() { }

	// RVA: 0x1FA13E0 Offset: 0x1FA13E0 VA: 0x1FA13E0 Slot: 10
	public override int Read() { }

	// RVA: 0x1FA149C Offset: 0x1FA149C VA: 0x1FA149C Slot: 11
	public override int Read([In] [Out] char[] dest_buffer, int index, int count) { }

	// RVA: 0x1FA1714 Offset: 0x1FA1714 VA: 0x1FA1714
	private bool CheckEOL(char current) { }

	// RVA: 0x1FA1904 Offset: 0x1FA1904 VA: 0x1FA1904 Slot: 13
	public override string ReadLine() { }

	// RVA: 0x1FA19C0 Offset: 0x1FA19C0 VA: 0x1FA19C0 Slot: 12
	public override string ReadToEnd() { }
}

// Namespace: System.IO
