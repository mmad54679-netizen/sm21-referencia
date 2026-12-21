// namespace: System.IO.Compression
// kind: struct
// source: dump.cs lines 307881-307903

internal struct Zip64EndOfCentralDirectoryRecord // TypeDefIndex: 4968
{
	// Fields
	public ulong SizeOfThisRecord; // 0x0
	public ushort VersionMadeBy; // 0x8
	public ushort VersionNeededToExtract; // 0xA
	public uint NumberOfThisDisk; // 0xC
	public uint NumberOfDiskWithStartOfCD; // 0x10
	public ulong NumberOfEntriesOnThisDisk; // 0x18
	public ulong NumberOfEntriesTotal; // 0x20
	public ulong SizeOfCentralDirectory; // 0x28
	public ulong OffsetOfCentralDirectory; // 0x30

	// Methods

	// RVA: 0x26C6904 Offset: 0x26C6904 VA: 0x26C6904
	public static bool TryReadBlock(BinaryReader reader, out Zip64EndOfCentralDirectoryRecord zip64EOCDRecord) { }

	// RVA: 0x26C6A40 Offset: 0x26C6A40 VA: 0x26C6A40
	public static void WriteBlock(Stream stream, long numberOfEntries, long startOfCentralDirectory, long sizeOfCentralDirectory) { }
}

// Namespace: System.IO.Compression
