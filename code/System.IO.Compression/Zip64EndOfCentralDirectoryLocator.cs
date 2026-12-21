// namespace: System.IO.Compression
// kind: struct
// source: dump.cs lines 307864-307880

internal struct Zip64EndOfCentralDirectoryLocator // TypeDefIndex: 4967
{
	// Fields
	public uint NumberOfDiskWithZip64EOCD; // 0x0
	public ulong OffsetOfZip64EOCD; // 0x8
	public uint TotalNumberOfDisks; // 0x10

	// Methods

	// RVA: 0x26C678C Offset: 0x26C678C VA: 0x26C678C
	public static bool TryReadBlock(BinaryReader reader, out Zip64EndOfCentralDirectoryLocator zip64EOCDLocator) { }

	// RVA: 0x26C6830 Offset: 0x26C6830 VA: 0x26C6830
	public static void WriteBlock(Stream stream, long zip64EOCDRecordStart) { }
}

// Namespace: System.IO.Compression
