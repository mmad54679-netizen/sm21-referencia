// namespace: Unity.IO.Compression
// kind: class
// source: dump.cs lines 421092-421126

internal static class FastEncoderStatics // TypeDefIndex: 7786
{
	// Fields
	internal static readonly byte[] FastEncoderTreeStructureData; // 0x0
	internal static readonly byte[] BFinalFastEncoderTreeStructureData; // 0x8
	internal static readonly uint[] FastEncoderLiteralCodeInfo; // 0x10
	internal static readonly uint[] FastEncoderDistanceCodeInfo; // 0x18
	internal static readonly uint[] BitMask; // 0x20
	internal static readonly byte[] ExtraLengthBits; // 0x28
	internal static readonly byte[] ExtraDistanceBits; // 0x30
	internal const int NumChars = 256;
	internal const int NumLengthBaseCodes = 29;
	internal const int NumDistBaseCodes = 30;
	internal const uint FastEncoderPostTreeBitBuf = 34;
	internal const int FastEncoderPostTreeBitCount = 9;
	internal const uint NoCompressionHeader = 0;
	internal const int NoCompressionHeaderBitCount = 3;
	internal const uint BFinalNoCompressionHeader = 1;
	internal const int BFinalNoCompressionHeaderBitCount = 3;
	internal const int MaxCodeLen = 16;
	private static byte[] distLookup; // 0x38

	// Methods

	// RVA: 0x2AEE880 Offset: 0x2AEE880 VA: 0x2AEE880
	private static void .cctor() { }

	// RVA: 0x2AEE7DC Offset: 0x2AEE7DC VA: 0x2AEE7DC
	internal static int GetSlot(int pos) { }

	// RVA: 0x2AEEB74 Offset: 0x2AEEB74 VA: 0x2AEEB74
	public static uint BitReverse(uint code, int length) { }
}

// Namespace: Unity.IO.Compression
