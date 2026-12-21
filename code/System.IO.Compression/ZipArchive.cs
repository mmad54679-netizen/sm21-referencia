// namespace: System.IO.Compression
// kind: class
// source: dump.cs lines 307373-307475

public class ZipArchive : IDisposable // TypeDefIndex: 4958
{
	// Fields
	private Stream _archiveStream; // 0x10
	private ZipArchiveEntry _archiveStreamOwner; // 0x18
	private BinaryReader _archiveReader; // 0x20
	private ZipArchiveMode _mode; // 0x28
	private List<ZipArchiveEntry> _entries; // 0x30
	private ReadOnlyCollection<ZipArchiveEntry> _entriesCollection; // 0x38
	private Dictionary<string, ZipArchiveEntry> _entriesDictionary; // 0x40
	private bool _readEntries; // 0x48
	private bool _leaveOpen; // 0x49
	private long _centralDirectoryStart; // 0x50
	private bool _isDisposed; // 0x58
	private uint _numberOfThisDisk; // 0x5C
	private long _expectedNumberOfEntries; // 0x60
	private Stream _backingStream; // 0x68
	private byte[] _archiveComment; // 0x70
	private Encoding _entryNameEncoding; // 0x78

	// Properties
	public ZipArchiveMode Mode { get; }
	internal BinaryReader ArchiveReader { get; }
	internal Stream ArchiveStream { get; }
	internal uint NumberOfThisDisk { get; }
	internal Encoding EntryNameEncoding { get; set; }

	// Methods

	// RVA: 0x26C7A34 Offset: 0x26C7A34 VA: 0x26C7A34
	public void .ctor(Stream stream, ZipArchiveMode mode, bool leaveOpen, Encoding entryNameEncoding) { }

	// RVA: 0x26C8174 Offset: 0x26C8174 VA: 0x26C8174
	public ZipArchiveMode get_Mode() { }

	// RVA: 0x26C817C Offset: 0x26C817C VA: 0x26C817C
	public ZipArchiveEntry CreateEntry(string entryName) { }

	// RVA: 0x26C8320 Offset: 0x26C8320 VA: 0x26C8320
	public ZipArchiveEntry CreateEntry(string entryName, CompressionLevel compressionLevel) { }

	// RVA: 0x26C83A4 Offset: 0x26C83A4 VA: 0x26C83A4 Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x26C88B4 Offset: 0x26C88B4 VA: 0x26C88B4 Slot: 4
	public void Dispose() { }

	// RVA: 0x26C8930 Offset: 0x26C8930 VA: 0x26C8930
	internal BinaryReader get_ArchiveReader() { }

	// RVA: 0x26C8938 Offset: 0x26C8938 VA: 0x26C8938
	internal Stream get_ArchiveStream() { }

	// RVA: 0x26C8940 Offset: 0x26C8940 VA: 0x26C8940
	internal uint get_NumberOfThisDisk() { }

	// RVA: 0x26C8948 Offset: 0x26C8948 VA: 0x26C8948
	internal Encoding get_EntryNameEncoding() { }

	// RVA: 0x26C7AFC Offset: 0x26C7AFC VA: 0x26C7AFC
	private void set_EntryNameEncoding(Encoding value) { }

	// RVA: 0x26C8184 Offset: 0x26C8184 VA: 0x26C8184
	private ZipArchiveEntry DoCreateEntry(string entryName, Nullable<CompressionLevel> compressionLevel) { }

	// RVA: 0x26C8CD0 Offset: 0x26C8CD0 VA: 0x26C8CD0
	internal void AcquireArchiveStream(ZipArchiveEntry entry) { }

	// RVA: 0x26C8C10 Offset: 0x26C8C10 VA: 0x26C8C10
	private void AddEntry(ZipArchiveEntry entry) { }

	// RVA: 0x26C8DBC Offset: 0x26C8DBC VA: 0x26C8DBC
	internal void ReleaseArchiveStream(ZipArchiveEntry entry) { }

	// RVA: 0x26C8DC4 Offset: 0x26C8DC4 VA: 0x26C8DC4
	internal void RemoveEntry(ZipArchiveEntry entry) { }

	// RVA: 0x26C8950 Offset: 0x26C8950 VA: 0x26C8950
	internal void ThrowIfDisposed() { }

	// RVA: 0x26C8834 Offset: 0x26C8834 VA: 0x26C8834
	private void CloseStreams() { }

	// RVA: 0x26C8E4C Offset: 0x26C8E4C VA: 0x26C8E4C
	private void EnsureCentralDirectoryRead() { }

	// RVA: 0x26C7BD8 Offset: 0x26C7BD8 VA: 0x26C7BD8
	private void Init(Stream stream, ZipArchiveMode mode, bool leaveOpen) { }

	// RVA: 0x26C8E80 Offset: 0x26C8E80 VA: 0x26C8E80
	private void ReadCentralDirectory() { }

	// RVA: 0x26C9094 Offset: 0x26C9094 VA: 0x26C9094
	private void ReadEndOfCentralDirectory() { }

	// RVA: 0x26C8424 Offset: 0x26C8424 VA: 0x26C8424
	private void WriteFile() { }

	// RVA: 0x26CA824 Offset: 0x26CA824 VA: 0x26CA824
	private void WriteArchiveEpilogue(long startOfCentralDirectory, long sizeOfCentralDirectory) { }
}

// Namespace: System.IO.Compression
