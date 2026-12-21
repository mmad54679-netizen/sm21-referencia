// namespace: Unity.IO.Compression
// kind: class
// source: dump.cs lines 421127-421202

internal class FastEncoderWindow // TypeDefIndex: 7787
{
	// Fields
	private byte[] window; // 0x10
	private int bufPos; // 0x18
	private int bufEnd; // 0x1C
	private const int FastEncoderHashShift = 4;
	private const int FastEncoderHashtableSize = 2048;
	private const int FastEncoderHashMask = 2047;
	private const int FastEncoderWindowSize = 8192;
	private const int FastEncoderWindowMask = 8191;
	private const int FastEncoderMatch3DistThreshold = 16384;
	internal const int MaxMatch = 258;
	internal const int MinMatch = 3;
	private const int SearchDepth = 32;
	private const int GoodLength = 4;
	private const int NiceLength = 32;
	private const int LazyMatchThreshold = 6;
	private ushort[] prev; // 0x20
	private ushort[] lookup; // 0x28

	// Properties
	public int BytesAvailable { get; }
	public DeflateInput UnprocessedInput { get; }
	public int FreeWindowSpace { get; }

	// Methods

	// RVA: 0x2AEDDF8 Offset: 0x2AEDDF8 VA: 0x2AEDDF8
	public void .ctor() { }

	// RVA: 0x2AEDE28 Offset: 0x2AEDE28 VA: 0x2AEDE28
	public int get_BytesAvailable() { }

	// RVA: 0x2AEDE34 Offset: 0x2AEDE34 VA: 0x2AEDE34
	public DeflateInput get_UnprocessedInput() { }

	// RVA: 0x2AEDEB8 Offset: 0x2AEDEB8 VA: 0x2AEDEB8
	public void FlushWindow() { }

	// RVA: 0x2AEEB9C Offset: 0x2AEEB9C VA: 0x2AEEB9C
	private void ResetWindow() { }

	// RVA: 0x2AEE1CC Offset: 0x2AEE1CC VA: 0x2AEE1CC
	public int get_FreeWindowSpace() { }

	// RVA: 0x2AEE1DC Offset: 0x2AEE1DC VA: 0x2AEE1DC
	public void CopyBytes(byte[] inputBuffer, int startIndex, int count) { }

	// RVA: 0x2AEEC24 Offset: 0x2AEEC24 VA: 0x2AEEC24
	public void MoveWindows() { }

	// RVA: 0x2AEECEC Offset: 0x2AEECEC VA: 0x2AEECEC
	private uint HashValue(uint hash, byte b) { }

	// RVA: 0x2AEECF8 Offset: 0x2AEECF8 VA: 0x2AEECF8
	private uint InsertString(ref uint hash) { }

	// RVA: 0x2AEED98 Offset: 0x2AEED98 VA: 0x2AEED98
	private void InsertStrings(ref uint hash, int matchLen) { }

	// RVA: 0x2AEE350 Offset: 0x2AEE350 VA: 0x2AEE350
	internal bool GetNextSymbolOrMatch(Match match) { }

	// RVA: 0x2AEEE0C Offset: 0x2AEEE0C VA: 0x2AEEE0C
	private int FindMatch(int search, out int matchPos, int searchDepth, int niceLength) { }

	[ConditionalAttribute] // RVA: 0xE34B30 Offset: 0xE34B30 VA: 0xE34B30
	// RVA: 0x2AEEFA0 Offset: 0x2AEEFA0 VA: 0x2AEEFA0
	private void VerifyHashes() { }

	// RVA: 0x2AEF034 Offset: 0x2AEF034 VA: 0x2AEF034
	private uint RecalculateHash(int position) { }
}

// Namespace: Unity.IO.Compression
