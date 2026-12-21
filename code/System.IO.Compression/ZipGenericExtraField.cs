// namespace: System.IO.Compression
// kind: struct
// source: dump.cs lines 307762-307801

internal struct ZipGenericExtraField // TypeDefIndex: 4965
{
	// Fields
	private ushort _tag; // 0x0
	private ushort _size; // 0x2
	private byte[] _data; // 0x8

	// Properties
	public ushort Tag { get; }
	public ushort Size { get; }
	public byte[] Data { get; }

	// Methods

	// RVA: 0xF5E3B4 Offset: 0xF5E3B4 VA: 0xF5E3B4
	public ushort get_Tag() { }

	// RVA: 0xF5E3BC Offset: 0xF5E3BC VA: 0xF5E3BC
	public ushort get_Size() { }

	// RVA: 0xF5E3C4 Offset: 0xF5E3C4 VA: 0xF5E3C4
	public byte[] get_Data() { }

	// RVA: 0xF5E3CC Offset: 0xF5E3CC VA: 0xF5E3CC
	public void WriteBlock(Stream stream) { }

	// RVA: 0x26C7360 Offset: 0x26C7360 VA: 0x26C7360
	public static bool TryReadBlock(BinaryReader reader, long endExtraField, out ZipGenericExtraField field) { }

	// RVA: 0x26CDAB0 Offset: 0x26CDAB0 VA: 0x26CDAB0
	public static List<ZipGenericExtraField> ParseExtraField(Stream extraFieldData) { }

	// RVA: 0x26CBE94 Offset: 0x26CBE94 VA: 0x26CBE94
	public static int TotalSize(List<ZipGenericExtraField> fields) { }

	// RVA: 0x26CC040 Offset: 0x26CC040 VA: 0x26CC040
	public static void WriteAllBlocks(List<ZipGenericExtraField> fields, Stream stream) { }
}

// Namespace: System.IO.Compression
