// namespace: System.IO.Compression
// kind: class
// source: dump.cs lines 306920-306970

internal sealed class HuffmanTree // TypeDefIndex: 4948
{
	// Fields
	private readonly int _tableBits; // 0x10
	private readonly short[] _table; // 0x18
	private readonly short[] _left; // 0x20
	private readonly short[] _right; // 0x28
	private readonly byte[] _codeLengthArray; // 0x30
	private readonly int _tableMask; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xDF35C4 Offset: 0xDF35C4 VA: 0xDF35C4
	private static readonly HuffmanTree <StaticLiteralLengthTree>k__BackingField; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xDF35D4 Offset: 0xDF35D4 VA: 0xDF35D4
	private static readonly HuffmanTree <StaticDistanceTree>k__BackingField; // 0x8

	// Properties
	public static HuffmanTree StaticLiteralLengthTree { get; }
	public static HuffmanTree StaticDistanceTree { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDF37A4 Offset: 0xDF37A4 VA: 0xDF37A4
	// RVA: 0x26C31F8 Offset: 0x26C31F8 VA: 0x26C31F8
	public static HuffmanTree get_StaticLiteralLengthTree() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF37B4 Offset: 0xDF37B4 VA: 0xDF37B4
	// RVA: 0x26C3260 Offset: 0x26C3260 VA: 0x26C3260
	public static HuffmanTree get_StaticDistanceTree() { }

	// RVA: 0x26C32C8 Offset: 0x26C32C8 VA: 0x26C32C8
	public void .ctor(byte[] codeLengths) { }

	// RVA: 0x26C3580 Offset: 0x26C3580 VA: 0x26C3580
	private static byte[] GetStaticLiteralTreeLength() { }

	// RVA: 0x26C3680 Offset: 0x26C3680 VA: 0x26C3680
	private static byte[] GetStaticDistanceTreeLength() { }

	// RVA: 0x26C3710 Offset: 0x26C3710 VA: 0x26C3710
	private uint[] CalculateHuffmanCode() { }

	// RVA: 0x26C33A4 Offset: 0x26C33A4 VA: 0x26C33A4
	private void CreateTable() { }

	// RVA: 0x26C392C Offset: 0x26C392C VA: 0x26C392C
	public int GetNextSymbol(InputBuffer input) { }

	// RVA: 0x26C3B9C Offset: 0x26C3B9C VA: 0x26C3B9C
	private static void .cctor() { }
}

// Namespace: System.IO.Compression
