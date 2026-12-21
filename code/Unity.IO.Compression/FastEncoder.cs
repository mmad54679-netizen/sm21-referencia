// namespace: Unity.IO.Compression
// kind: class
// source: dump.cs lines 421025-421091

internal class FastEncoder // TypeDefIndex: 7785
{
	// Fields
	private FastEncoderWindow inputWindow; // 0x10
	private Match currentMatch; // 0x18
	private double lastCompressionRatio; // 0x20

	// Properties
	internal int BytesInHistory { get; }
	internal DeflateInput UnprocessedInput { get; }
	internal double LastCompressionRatio { get; }

	// Methods

	// RVA: 0x2AED7D0 Offset: 0x2AED7D0 VA: 0x2AED7D0
	public void .ctor() { }

	// RVA: 0x2AED958 Offset: 0x2AED958 VA: 0x2AED958
	internal int get_BytesInHistory() { }

	// RVA: 0x2AEDCBC Offset: 0x2AEDCBC VA: 0x2AEDCBC
	internal DeflateInput get_UnprocessedInput() { }

	// RVA: 0x2AEDCD8 Offset: 0x2AEDCD8 VA: 0x2AEDCD8
	internal void FlushInput() { }

	// RVA: 0x2AEDEBC Offset: 0x2AEDEBC VA: 0x2AEDEBC
	internal double get_LastCompressionRatio() { }

	// RVA: 0x2AEDCF0 Offset: 0x2AEDCF0 VA: 0x2AEDCF0
	internal void GetBlock(DeflateInput input, OutputBuffer output, int maxBytesToCopy) { }

	// RVA: 0x2AEDC70 Offset: 0x2AEDC70 VA: 0x2AEDC70
	internal void GetCompressedData(DeflateInput input, OutputBuffer output) { }

	// RVA: 0x2AEDC68 Offset: 0x2AEDC68 VA: 0x2AEDC68
	internal void GetBlockHeader(OutputBuffer output) { }

	// RVA: 0x2AEDCD4 Offset: 0x2AEDCD4 VA: 0x2AEDCD4
	internal void GetBlockFooter(OutputBuffer output) { }

	// RVA: 0x2AEDF58 Offset: 0x2AEDF58 VA: 0x2AEDF58
	private void GetCompressedOutput(DeflateInput input, OutputBuffer output, int maxBytesToCopy) { }

	// RVA: 0x2AEE228 Offset: 0x2AEE228 VA: 0x2AEE228
	private void GetCompressedOutput(OutputBuffer output) { }

	// RVA: 0x2AEE30C Offset: 0x2AEE30C VA: 0x2AEE30C
	private bool InputAvailable(DeflateInput input) { }

	// RVA: 0x2AEE2D8 Offset: 0x2AEE2D8 VA: 0x2AEE2D8
	private bool SafeToWriteTo(OutputBuffer output) { }

	// RVA: 0x2AEE12C Offset: 0x2AEE12C VA: 0x2AEE12C
	private void WriteEndOfBlock(OutputBuffer output) { }

	// RVA: 0x2AEE638 Offset: 0x2AEE638 VA: 0x2AEE638
	internal static void WriteMatch(int matchLen, int matchPos, OutputBuffer output) { }

	// RVA: 0x2AEE584 Offset: 0x2AEE584 VA: 0x2AEE584
	internal static void WriteChar(byte b, OutputBuffer output) { }

	// RVA: 0x2AEDEC4 Offset: 0x2AEDEC4 VA: 0x2AEDEC4
	internal static void WriteDeflatePreamble(OutputBuffer output) { }
}

// Namespace: Unity.IO.Compression
