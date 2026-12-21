// namespace: System.IO.Compression
// kind: class
// source: dump.cs lines 306741-306804

internal sealed class FastEncoder // TypeDefIndex: 4943
{
	// Fields
	private readonly FastEncoderWindow _inputWindow; // 0x10
	private readonly Match _currentMatch; // 0x18
	private double _lastCompressionRatio; // 0x20

	// Properties
	internal int BytesInHistory { get; }
	internal DeflateInput UnprocessedInput { get; }
	internal double LastCompressionRatio { get; }

	// Methods

	// RVA: 0x26C1ED4 Offset: 0x26C1ED4 VA: 0x26C1ED4
	internal int get_BytesInHistory() { }

	// RVA: 0x26C1F60 Offset: 0x26C1F60 VA: 0x26C1F60
	internal DeflateInput get_UnprocessedInput() { }

	// RVA: 0x26C1F7C Offset: 0x26C1F7C VA: 0x26C1F7C
	internal void FlushInput() { }

	// RVA: 0x26C20A0 Offset: 0x26C20A0 VA: 0x26C20A0
	internal double get_LastCompressionRatio() { }

	// RVA: 0x26C1F94 Offset: 0x26C1F94 VA: 0x26C1F94
	internal void GetBlock(DeflateInput input, OutputBuffer output, int maxBytesToCopy) { }

	// RVA: 0x26C1F14 Offset: 0x26C1F14 VA: 0x26C1F14
	internal void GetCompressedData(DeflateInput input, OutputBuffer output) { }

	// RVA: 0x26C1F0C Offset: 0x26C1F0C VA: 0x26C1F0C
	internal void GetBlockHeader(OutputBuffer output) { }

	// RVA: 0x26C1F78 Offset: 0x26C1F78 VA: 0x26C1F78
	internal void GetBlockFooter(OutputBuffer output) { }

	// RVA: 0x26C213C Offset: 0x26C213C VA: 0x26C213C
	private void GetCompressedOutput(DeflateInput input, OutputBuffer output, int maxBytesToCopy) { }

	// RVA: 0x26C240C Offset: 0x26C240C VA: 0x26C240C
	private void GetCompressedOutput(OutputBuffer output) { }

	// RVA: 0x26C24F0 Offset: 0x26C24F0 VA: 0x26C24F0
	private bool InputAvailable(DeflateInput input) { }

	// RVA: 0x26C24BC Offset: 0x26C24BC VA: 0x26C24BC
	private bool SafeToWriteTo(OutputBuffer output) { }

	// RVA: 0x26C2310 Offset: 0x26C2310 VA: 0x26C2310
	private void WriteEndOfBlock(OutputBuffer output) { }

	// RVA: 0x26C281C Offset: 0x26C281C VA: 0x26C281C
	internal static void WriteMatch(int matchLen, int matchPos, OutputBuffer output) { }

	// RVA: 0x26C2768 Offset: 0x26C2768 VA: 0x26C2768
	internal static void WriteChar(byte b, OutputBuffer output) { }

	// RVA: 0x26C20A8 Offset: 0x26C20A8 VA: 0x26C20A8
	internal static void WriteDeflatePreamble(OutputBuffer output) { }
}

// Namespace: System.IO.Compression
