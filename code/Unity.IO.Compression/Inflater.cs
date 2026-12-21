// namespace: Unity.IO.Compression
// kind: class
// source: dump.cs lines 421497-421574

internal class Inflater // TypeDefIndex: 7798
{
	// Fields
	private static readonly byte[] extraLengthBits; // 0x0
	private static readonly int[] lengthBase; // 0x8
	private static readonly int[] distanceBasePosition; // 0x10
	private static readonly byte[] codeOrder; // 0x18
	private static readonly byte[] staticDistanceTreeTable; // 0x20
	private OutputWindow output; // 0x10
	private InputBuffer input; // 0x18
	private HuffmanTree literalLengthTree; // 0x20
	private HuffmanTree distanceTree; // 0x28
	private InflaterState state; // 0x30
	private bool hasFormatReader; // 0x34
	private int bfinal; // 0x38
	private BlockType blockType; // 0x3C
	private byte[] blockLengthBuffer; // 0x40
	private int blockLength; // 0x48
	private int length; // 0x4C
	private int distanceCode; // 0x50
	private int extraBits; // 0x54
	private int loopCounter; // 0x58
	private int literalLengthCodeCount; // 0x5C
	private int distanceCodeCount; // 0x60
	private int codeLengthCodeCount; // 0x64
	private int codeArraySize; // 0x68
	private int lengthCode; // 0x6C
	private byte[] codeList; // 0x70
	private byte[] codeLengthTreeCodeLength; // 0x78
	private HuffmanTree codeLengthTree; // 0x80
	private IFileFormatReader formatReader; // 0x88

	// Properties
	public int AvailableOutput { get; }

	// Methods

	// RVA: 0x2AEAE98 Offset: 0x2AEAE98 VA: 0x2AEAE98
	public void .ctor() { }

	// RVA: 0x2AEB0DC Offset: 0x2AEB0DC VA: 0x2AEB0DC
	internal void SetFileFormatReader(IFileFormatReader reader) { }

	// RVA: 0x2AF0F4C Offset: 0x2AF0F4C VA: 0x2AF0F4C
	private void Reset() { }

	// RVA: 0x2AEB8AC Offset: 0x2AEB8AC VA: 0x2AEB8AC
	public void SetInput(byte[] inputBytes, int offset, int length) { }

	// RVA: 0x2AEB898 Offset: 0x2AEB898 VA: 0x2AEB898
	public bool Finished() { }

	// RVA: 0x2AF0F74 Offset: 0x2AF0F74 VA: 0x2AF0F74
	public int get_AvailableOutput() { }

	// RVA: 0x2AF0F90 Offset: 0x2AF0F90 VA: 0x2AF0F90
	public bool NeedsInput() { }

	// RVA: 0x2AEB6C8 Offset: 0x2AEB6C8 VA: 0x2AEB6C8
	public int Inflate(byte[] bytes, int offset, int length) { }

	// RVA: 0x2AF1080 Offset: 0x2AF1080 VA: 0x2AF1080
	private bool Decode() { }

	// RVA: 0x2AF2064 Offset: 0x2AF2064 VA: 0x2AF2064
	private bool DecodeUncompressedBlock(out bool end_of_block) { }

	// RVA: 0x2AF1C4C Offset: 0x2AF1C4C VA: 0x2AF1C4C
	private bool DecodeBlock(out bool end_of_block_code_seen) { }

	// RVA: 0x2AF1554 Offset: 0x2AF1554 VA: 0x2AF1554
	private bool DecodeDynamicBlockHeader() { }

	// RVA: 0x2AF258C Offset: 0x2AF258C VA: 0x2AF258C
	private static void .cctor() { }
}

// Namespace: Unity.IO.Compression
