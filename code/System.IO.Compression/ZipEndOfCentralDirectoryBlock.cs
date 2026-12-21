// namespace: System.IO.Compression
// kind: struct
// source: dump.cs lines 307946-307967

internal struct ZipEndOfCentralDirectoryBlock // TypeDefIndex: 4971
{
	// Fields
	public uint Signature; // 0x0
	public ushort NumberOfThisDisk; // 0x4
	public ushort NumberOfTheDiskWithTheStartOfTheCentralDirectory; // 0x6
	public ushort NumberOfEntriesInTheCentralDirectoryOnThisDisk; // 0x8
	public ushort NumberOfEntriesInTheCentralDirectory; // 0xA
	public uint SizeOfCentralDirectory; // 0xC
	public uint OffsetOfStartOfCentralDirectoryWithRespectToTheStartingDiskNumber; // 0x10
	public byte[] ArchiveComment; // 0x18

	// Methods

	// RVA: 0x26CA904 Offset: 0x26CA904 VA: 0x26CA904
	public static void WriteBlock(Stream stream, long numberOfEntries, long startOfCentralDirectory, long sizeOfCentralDirectory, byte[] archiveComment) { }

	// RVA: 0x26C9F08 Offset: 0x26C9F08 VA: 0x26C9F08
	public static bool TryReadBlock(BinaryReader reader, out ZipEndOfCentralDirectoryBlock eocdBlock) { }
}

// Namespace: System.IO.Compression
