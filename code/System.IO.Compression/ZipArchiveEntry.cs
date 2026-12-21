// namespace: System.IO.Compression
// kind: class
// source: dump.cs lines 307476-307636

public class ZipArchiveEntry // TypeDefIndex: 4959
{
	// Fields
	private ZipArchive _archive; // 0x10
	private readonly bool _originallyInArchive; // 0x18
	private readonly int _diskNumberStart; // 0x1C
	private readonly ZipVersionMadeByPlatform _versionMadeByPlatform; // 0x20
	private ZipVersionNeededValues _versionMadeBySpecification; // 0x22
	private ZipVersionNeededValues _versionToExtract; // 0x24
	private ZipArchiveEntry.BitFlagValues _generalPurposeBitFlag; // 0x26
	private ZipArchiveEntry.CompressionMethodValues _storedCompressionMethod; // 0x28
	private DateTimeOffset _lastModified; // 0x30
	private long _compressedSize; // 0x40
	private long _uncompressedSize; // 0x48
	private long _offsetOfLocalHeader; // 0x50
	private Nullable<long> _storedOffsetOfCompressedData; // 0x58
	private uint _crc32; // 0x68
	private byte[][] _compressedBytes; // 0x70
	private MemoryStream _storedUncompressedData; // 0x78
	private bool _currentlyOpenForWrite; // 0x80
	private bool _everOpenedForWrite; // 0x81
	private Stream _outstandingWriteStream; // 0x88
	private uint _externalFileAttr; // 0x90
	private string _storedEntryName; // 0x98
	private byte[] _storedEntryNameBytes; // 0xA0
	private List<ZipGenericExtraField> _cdUnknownExtraFields; // 0xA8
	private List<ZipGenericExtraField> _lhUnknownExtraFields; // 0xB0
	private byte[] _fileComment; // 0xB8
	private Nullable<CompressionLevel> _compressionLevel; // 0xC0
	private static readonly bool s_allowLargeZipArchiveEntriesInUpdateMode; // 0x0
	internal static readonly ZipVersionMadeByPlatform CurrentZipPlatform; // 0x1

	// Properties
	public string FullName { get; set; }
	public DateTimeOffset LastWriteTime { set; }
	internal bool EverOpenedForWrite { get; }
	private long OffsetOfCompressedData { get; }
	private MemoryStream UncompressedData { get; }
	private ZipArchiveEntry.CompressionMethodValues CompressionMethod { get; set; }

	// Methods

	// RVA: 0x26C96BC Offset: 0x26C96BC VA: 0x26C96BC
	internal void .ctor(ZipArchive archive, ZipCentralDirectoryFileHeader cd) { }

	// RVA: 0x26C8B80 Offset: 0x26C8B80 VA: 0x26C8B80
	internal void .ctor(ZipArchive archive, string entryName, CompressionLevel compressionLevel) { }

	// RVA: 0x26C89F8 Offset: 0x26C89F8 VA: 0x26C89F8
	internal void .ctor(ZipArchive archive, string entryName) { }

	// RVA: 0x26CADD8 Offset: 0x26CADD8 VA: 0x26CADD8
	public string get_FullName() { }

	// RVA: 0x26CACA8 Offset: 0x26CACA8 VA: 0x26CACA8
	private void set_FullName(string value) { }

	// RVA: 0x26CAFD4 Offset: 0x26CAFD4 VA: 0x26CAFD4
	public void set_LastWriteTime(DateTimeOffset value) { }

	// RVA: 0x26CA2D4 Offset: 0x26CA2D4 VA: 0x26CA2D4
	public void Delete() { }

	// RVA: 0x26CB1F8 Offset: 0x26CB1F8 VA: 0x26CB1F8
	public Stream Open() { }

	// RVA: 0x26CB658 Offset: 0x26CB658 VA: 0x26CB658 Slot: 3
	public override string ToString() { }

	// RVA: 0x26CB660 Offset: 0x26CB660 VA: 0x26CB660
	internal bool get_EverOpenedForWrite() { }

	// RVA: 0x26CB668 Offset: 0x26CB668 VA: 0x26CB668
	private long get_OffsetOfCompressedData() { }

	// RVA: 0x26CB914 Offset: 0x26CB914 VA: 0x26CB914
	private MemoryStream get_UncompressedData() { }

	// RVA: 0x26CBB44 Offset: 0x26CBB44 VA: 0x26CBB44
	private ZipArchiveEntry.CompressionMethodValues get_CompressionMethod() { }

	// RVA: 0x26CAAAC Offset: 0x26CAAAC VA: 0x26CAAAC
	private void set_CompressionMethod(ZipArchiveEntry.CompressionMethodValues value) { }

	// RVA: 0x26CAC54 Offset: 0x26CAC54 VA: 0x26CAC54
	private string DecodeEntryName(byte[] entryNameBytes) { }

	// RVA: 0x26CADE0 Offset: 0x26CADE0 VA: 0x26CADE0
	private byte[] EncodeEntryName(string entryName, out bool isUTF8) { }

	// RVA: 0x26C8D70 Offset: 0x26C8D70 VA: 0x26C8D70
	internal void WriteAndFinishLocalEntry() { }

	// RVA: 0x26CA3CC Offset: 0x26CA3CC VA: 0x26CA3CC
	internal void WriteCentralDirectoryFileHeader() { }

	// RVA: 0x26CA030 Offset: 0x26CA030 VA: 0x26CA030
	internal bool LoadLocalHeaderExtraFieldAndCompressedBytesIfNeeded() { }

	// RVA: 0x26C9610 Offset: 0x26C9610 VA: 0x26C9610
	internal void ThrowIfNotOpenable(bool needToUncompress, bool needToLoadIntoMemory) { }

	// RVA: 0x26CC648 Offset: 0x26CC648 VA: 0x26CC648
	private CheckSumAndSizeWriteStream GetDataCompressor(Stream backingStream, bool leaveBackingStreamOpen, EventHandler onClose) { }

	// RVA: 0x26CC7E8 Offset: 0x26CC7E8 VA: 0x26CC7E8
	private Stream GetDataDecompressor(Stream compressedStreamToRead) { }

	// RVA: 0x26CB25C Offset: 0x26CB25C VA: 0x26CB25C
	private Stream OpenInReadMode(bool checkOpenable) { }

	// RVA: 0x26CB314 Offset: 0x26CB314 VA: 0x26CB314
	private Stream OpenInWriteMode() { }

	// RVA: 0x26CB4B4 Offset: 0x26CB4B4 VA: 0x26CB4B4
	private Stream OpenInUpdateMode() { }

	// RVA: 0x26CC414 Offset: 0x26CC414 VA: 0x26CC414
	private bool IsOpenable(bool needToUncompress, bool needToLoadIntoMemory, out string message) { }

	// RVA: 0x26CBE68 Offset: 0x26CBE68 VA: 0x26CBE68
	private bool SizesTooLarge() { }

	// RVA: 0x26CC928 Offset: 0x26CC928 VA: 0x26CC928
	private bool WriteLocalFileHeader(bool isEmptyFile) { }

	// RVA: 0x26CBBD0 Offset: 0x26CBBD0 VA: 0x26CBBD0
	private void WriteLocalFileHeaderAndDataIfNeeded() { }

	// RVA: 0x26CCCE0 Offset: 0x26CCCE0 VA: 0x26CCCE0
	private void WriteCrcAndSizesInLocalHeader(bool zip64HeaderUsed) { }

	// RVA: 0x26CD004 Offset: 0x26CD004 VA: 0x26CD004
	private void WriteDataDescriptor() { }

	// RVA: 0x26CB1C4 Offset: 0x26CB1C4 VA: 0x26CB1C4
	private void UnloadStreams() { }

	// RVA: 0x26CBBBC Offset: 0x26CBBBC VA: 0x26CBBBC
	private void CloseStreams() { }

	// RVA: 0x26CAFB0 Offset: 0x26CAFB0 VA: 0x26CAFB0
	private void VersionToExtractAtLeast(ZipVersionNeededValues value) { }

	// RVA: 0x26CB140 Offset: 0x26CB140 VA: 0x26CB140
	private void ThrowIfInvalidArchive() { }

	// RVA: 0x26CD134 Offset: 0x26CD134 VA: 0x26CD134
	private static string GetFileName_Windows(string path) { }

	// RVA: 0x26CD1C8 Offset: 0x26CD1C8 VA: 0x26CD1C8
	private static string GetFileName_Unix(string path) { }

	// RVA: 0x26CAED0 Offset: 0x26CAED0 VA: 0x26CAED0
	internal static string ParseFileName(string path, ZipVersionMadeByPlatform madeByPlatform) { }

	// RVA: 0x26CD234 Offset: 0x26CD234 VA: 0x26CD234
	private static void .cctor() { }
}

// Namespace: 
