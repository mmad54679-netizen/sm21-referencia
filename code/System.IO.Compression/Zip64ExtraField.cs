// namespace: System.IO.Compression
// kind: struct
// source: dump.cs lines 307802-307863

internal struct Zip64ExtraField // TypeDefIndex: 4966
{
	// Fields
	private ushort _size; // 0x0
	private Nullable<long> _uncompressedSize; // 0x8
	private Nullable<long> _compressedSize; // 0x18
	private Nullable<long> _localHeaderOffset; // 0x28
	private Nullable<int> _startDiskNumber; // 0x38

	// Properties
	public ushort TotalSize { get; }
	public Nullable<long> UncompressedSize { get; set; }
	public Nullable<long> CompressedSize { get; set; }
	public Nullable<long> LocalHeaderOffset { get; set; }
	public Nullable<int> StartDiskNumber { get; }

	// Methods

	// RVA: 0xF5E0F8 Offset: 0xF5E0F8 VA: 0xF5E0F8
	public ushort get_TotalSize() { }

	// RVA: 0xF5E104 Offset: 0xF5E104 VA: 0xF5E104
	public Nullable<long> get_UncompressedSize() { }

	// RVA: 0xF5E110 Offset: 0xF5E110 VA: 0xF5E110
	public void set_UncompressedSize(Nullable<long> value) { }

	// RVA: 0xF5E120 Offset: 0xF5E120 VA: 0xF5E120
	public Nullable<long> get_CompressedSize() { }

	// RVA: 0xF5E12C Offset: 0xF5E12C VA: 0xF5E12C
	public void set_CompressedSize(Nullable<long> value) { }

	// RVA: 0xF5E13C Offset: 0xF5E13C VA: 0xF5E13C
	public Nullable<long> get_LocalHeaderOffset() { }

	// RVA: 0xF5E148 Offset: 0xF5E148 VA: 0xF5E148
	public void set_LocalHeaderOffset(Nullable<long> value) { }

	// RVA: 0xF5E158 Offset: 0xF5E158 VA: 0xF5E158
	public Nullable<int> get_StartDiskNumber() { }

	// RVA: 0xF5E160 Offset: 0xF5E160 VA: 0xF5E160
	private void UpdateSize() { }

	// RVA: 0x26C6C88 Offset: 0x26C6C88 VA: 0x26C6C88
	public static Zip64ExtraField GetJustZip64Block(Stream extraFieldStream, bool readUncompressedSize, bool readCompressedSize, bool readLocalHeaderOffset, bool readStartDiskNumber) { }

	// RVA: 0x26C6EB0 Offset: 0x26C6EB0 VA: 0x26C6EB0
	private static bool TryGetZip64BlockFromGenericExtraField(ZipGenericExtraField extraField, bool readUncompressedSize, bool readCompressedSize, bool readLocalHeaderOffset, bool readStartDiskNumber, out Zip64ExtraField zip64Block) { }

	// RVA: 0x26C7444 Offset: 0x26C7444 VA: 0x26C7444
	public static Zip64ExtraField GetAndRemoveZip64Block(List<ZipGenericExtraField> extraFields, bool readUncompressedSize, bool readCompressedSize, bool readLocalHeaderOffset, bool readStartDiskNumber) { }

	// RVA: 0x26C76CC Offset: 0x26C76CC VA: 0x26C76CC
	public static void RemoveZip64Blocks(List<ZipGenericExtraField> extraFields) { }

	// RVA: 0xF5E168 Offset: 0xF5E168 VA: 0xF5E168
	public void WriteBlock(Stream stream) { }
}

// Namespace: System.IO.Compression
