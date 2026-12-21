// namespace: System.IO.Compression
// kind: class
// source: dump.cs lines 306971-307040

internal sealed class InflaterManaged // TypeDefIndex: 4949
{
	// Fields
	private static readonly byte[] s_extraLengthBits; // 0x0
	private static readonly int[] s_lengthBase; // 0x8
	private static readonly int[] s_distanceBasePosition; // 0x10
	private static readonly byte[] s_codeOrder; // 0x18
	private static readonly byte[] s_staticDistanceTreeTable; // 0x20
	private readonly OutputWindow _output; // 0x10
	private readonly InputBuffer _input; // 0x18
	private HuffmanTree _literalLengthTree; // 0x20
	private HuffmanTree _distanceTree; // 0x28
	private InflaterState _state; // 0x30
	private bool _hasFormatReader; // 0x34
	private int _bfinal; // 0x38
	private BlockType _blockType; // 0x3C
	private readonly byte[] _blockLengthBuffer; // 0x40
	private int _blockLength; // 0x48
	private int _length; // 0x4C
	private int _distanceCode; // 0x50
	private int _extraBits; // 0x54
	private int _loopCounter; // 0x58
	private int _literalLengthCodeCount; // 0x5C
	private int _distanceCodeCount; // 0x60
	private int _codeLengthCodeCount; // 0x64
	private int _codeArraySize; // 0x68
	private int _lengthCode; // 0x6C
	private readonly byte[] _codeList; // 0x70
	private readonly byte[] _codeLengthTreeCodeLength; // 0x78
	private readonly bool _deflate64; // 0x80
	private HuffmanTree _codeLengthTree; // 0x88
	private IFileFormatReader _formatReader; // 0x90

	// Methods

	// RVA: 0x26BFB08 Offset: 0x26BFB08 VA: 0x26BFB08
	internal void .ctor(IFileFormatReader reader, bool deflate64) { }

	// RVA: 0x26C3CA8 Offset: 0x26C3CA8 VA: 0x26C3CA8
	private void Reset() { }

	// RVA: 0x26C0400 Offset: 0x26C0400 VA: 0x26C0400
	public void SetInput(byte[] inputBytes, int offset, int length) { }

	// RVA: 0x26C03EC Offset: 0x26C03EC VA: 0x26C03EC
	public bool Finished() { }

	// RVA: 0x26C021C Offset: 0x26C021C VA: 0x26C021C
	public int Inflate(byte[] bytes, int offset, int length) { }

	// RVA: 0x26C3D9C Offset: 0x26C3D9C VA: 0x26C3D9C
	private bool Decode() { }

	// RVA: 0x26C4E0C Offset: 0x26C4E0C VA: 0x26C4E0C
	private bool DecodeUncompressedBlock(out bool end_of_block) { }

	// RVA: 0x26C49D8 Offset: 0x26C49D8 VA: 0x26C49D8
	private bool DecodeBlock(out bool end_of_block_code_seen) { }

	// RVA: 0x26C42B8 Offset: 0x26C42B8 VA: 0x26C42B8
	private bool DecodeDynamicBlockHeader() { }

	// RVA: 0x26C1454 Offset: 0x26C1454 VA: 0x26C1454
	public void Dispose() { }

	// RVA: 0x26C5314 Offset: 0x26C5314 VA: 0x26C5314
	private static void .cctor() { }
}

// Namespace: System.IO.Compression
