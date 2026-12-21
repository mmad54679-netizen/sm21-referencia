// namespace: System.IO.Compression
// kind: class
// source: dump.cs lines 306805-306832

internal static class FastEncoderStatics // TypeDefIndex: 4944
{
	// Fields
	internal static readonly byte[] FastEncoderTreeStructureData; // 0x0
	internal static readonly byte[] BFinalFastEncoderTreeStructureData; // 0x8
	internal static readonly uint[] FastEncoderLiteralCodeInfo; // 0x10
	internal static readonly uint[] FastEncoderDistanceCodeInfo; // 0x18
	internal static readonly uint[] BitMask; // 0x20
	internal static readonly byte[] ExtraLengthBits; // 0x28
	internal static readonly byte[] ExtraDistanceBits; // 0x30
	private static readonly byte[] s_distLookup; // 0x38

	// Methods

	// RVA: 0x26C2A64 Offset: 0x26C2A64 VA: 0x26C2A64
	private static byte[] CreateDistanceLookup() { }

	// RVA: 0x26C29C0 Offset: 0x26C29C0 VA: 0x26C29C0
	internal static int GetSlot(int pos) { }

	// RVA: 0x26C2C10 Offset: 0x26C2C10 VA: 0x26C2C10
	public static uint BitReverse(uint code, int length) { }

	// RVA: 0x26C2C38 Offset: 0x26C2C38 VA: 0x26C2C38
	private static void .cctor() { }
}

// Namespace: System.IO.Compression
