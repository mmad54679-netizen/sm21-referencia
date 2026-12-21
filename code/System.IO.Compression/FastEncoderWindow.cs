// namespace: System.IO.Compression
// kind: class
// source: dump.cs lines 306833-306886

internal sealed class FastEncoderWindow // TypeDefIndex: 4945
{
	// Fields
	private byte[] _window; // 0x10
	private int _bufPos; // 0x18
	private int _bufEnd; // 0x1C
	private ushort[] _prev; // 0x20
	private ushort[] _lookup; // 0x28

	// Properties
	public int BytesAvailable { get; }
	public DeflateInput UnprocessedInput { get; }
	public int FreeWindowSpace { get; }

	// Methods

	// RVA: 0x26C200C Offset: 0x26C200C VA: 0x26C200C
	public int get_BytesAvailable() { }

	// RVA: 0x26C2018 Offset: 0x26C2018 VA: 0x26C2018
	public DeflateInput get_UnprocessedInput() { }

	// RVA: 0x26C209C Offset: 0x26C209C VA: 0x26C209C
	public void FlushWindow() { }

	// RVA: 0x26C2DF4 Offset: 0x26C2DF4 VA: 0x26C2DF4
	private void ResetWindow() { }

	// RVA: 0x26C23B0 Offset: 0x26C23B0 VA: 0x26C23B0
	public int get_FreeWindowSpace() { }

	// RVA: 0x26C23C0 Offset: 0x26C23C0 VA: 0x26C23C0
	public void CopyBytes(byte[] inputBuffer, int startIndex, int count) { }

	// RVA: 0x26C2E7C Offset: 0x26C2E7C VA: 0x26C2E7C
	public void MoveWindows() { }

	// RVA: 0x26C2F44 Offset: 0x26C2F44 VA: 0x26C2F44
	private uint HashValue(uint hash, byte b) { }

	// RVA: 0x26C2F50 Offset: 0x26C2F50 VA: 0x26C2F50
	private uint InsertString(ref uint hash) { }

	// RVA: 0x26C2FF0 Offset: 0x26C2FF0 VA: 0x26C2FF0
	private void InsertStrings(ref uint hash, int matchLen) { }

	// RVA: 0x26C2534 Offset: 0x26C2534 VA: 0x26C2534
	internal bool GetNextSymbolOrMatch(Match match) { }

	// RVA: 0x26C3064 Offset: 0x26C3064 VA: 0x26C3064
	private int FindMatch(int search, out int matchPos, int searchDepth, int niceLength) { }
}

// Namespace: System.IO.Compression
