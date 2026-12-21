// namespace: Unity.IO.Compression
// kind: class
// source: dump.cs lines 421428-421478

internal class HuffmanTree // TypeDefIndex: 7796
{
	// Fields
	internal const int MaxLiteralTreeElements = 288;
	internal const int MaxDistTreeElements = 32;
	internal const int EndOfBlockCode = 256;
	internal const int NumberOfCodeLengthTreeElements = 19;
	private int tableBits; // 0x10
	private short[] table; // 0x18
	private short[] left; // 0x20
	private short[] right; // 0x28
	private byte[] codeLengthArray; // 0x30
	private int tableMask; // 0x38
	private static HuffmanTree staticLiteralLengthTree; // 0x0
	private static HuffmanTree staticDistanceTree; // 0x8

	// Properties
	public static HuffmanTree StaticLiteralLengthTree { get; }
	public static HuffmanTree StaticDistanceTree { get; }

	// Methods

	// RVA: 0x2AF04B4 Offset: 0x2AF04B4 VA: 0x2AF04B4
	private static void .cctor() { }

	// RVA: 0x2AF0748 Offset: 0x2AF0748 VA: 0x2AF0748
	public static HuffmanTree get_StaticLiteralLengthTree() { }

	// RVA: 0x2AF07B0 Offset: 0x2AF07B0 VA: 0x2AF07B0
	public static HuffmanTree get_StaticDistanceTree() { }

	// RVA: 0x2AF0658 Offset: 0x2AF0658 VA: 0x2AF0658
	public void .ctor(byte[] codeLengths) { }

	// RVA: 0x2AF0558 Offset: 0x2AF0558 VA: 0x2AF0558
	private static byte[] GetStaticLiteralTreeLength() { }

	// RVA: 0x2AF06B8 Offset: 0x2AF06B8 VA: 0x2AF06B8
	private static byte[] GetStaticDistanceTreeLength() { }

	// RVA: 0x2AF0A58 Offset: 0x2AF0A58 VA: 0x2AF0A58
	private uint[] CalculateHuffmanCode() { }

	// RVA: 0x2AF0818 Offset: 0x2AF0818 VA: 0x2AF0818
	private void CreateTable() { }

	// RVA: 0x2AF0C74 Offset: 0x2AF0C74 VA: 0x2AF0C74
	public int GetNextSymbol(InputBuffer input) { }
}

// Namespace: Unity.IO.Compression
