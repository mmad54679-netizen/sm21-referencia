// namespace: System.IO.Compression
// kind: class
// source: dump.cs lines 308111-308180

internal sealed class CheckSumAndSizeWriteStream : Stream // TypeDefIndex: 4974
{
	// Fields
	private readonly Stream _baseStream; // 0x28
	private readonly Stream _baseBaseStream; // 0x30
	private long _position; // 0x38
	private uint _checksum; // 0x40
	private readonly bool _leaveOpenOnClose; // 0x44
	private bool _canWrite; // 0x45
	private bool _isDisposed; // 0x46
	private bool _everWritten; // 0x47
	private long _initialPosition; // 0x48
	private readonly ZipArchiveEntry _zipArchiveEntry; // 0x50
	private readonly EventHandler _onClose; // 0x58
	private readonly Action<long, long, uint, Stream, ZipArchiveEntry, EventHandler> _saveCrcAndSizes; // 0x60

	// Properties
	public override long Length { get; }
	public override long Position { get; set; }
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }

	// Methods

	// RVA: 0x26BE78C Offset: 0x26BE78C VA: 0x26BE78C
	public void .ctor(Stream baseStream, Stream baseBaseStream, bool leaveOpenOnClose, ZipArchiveEntry entry, EventHandler onClose, Action<long, long, uint, Stream, ZipArchiveEntry, EventHandler> saveCrcAndSizes) { }

	// RVA: 0x26BE84C Offset: 0x26BE84C VA: 0x26BE84C Slot: 10
	public override long get_Length() { }

	// RVA: 0x26BE978 Offset: 0x26BE978 VA: 0x26BE978 Slot: 11
	public override long get_Position() { }

	// RVA: 0x26BE99C Offset: 0x26BE99C VA: 0x26BE99C Slot: 12
	public override void set_Position(long value) { }

	// RVA: 0x26BEA14 Offset: 0x26BEA14 VA: 0x26BEA14 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x26BEA1C Offset: 0x26BEA1C VA: 0x26BEA1C Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x26BEA24 Offset: 0x26BEA24 VA: 0x26BEA24 Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x26BE8C4 Offset: 0x26BE8C4 VA: 0x26BE8C4
	private void ThrowIfDisposed() { }

	// RVA: 0x26BEA2C Offset: 0x26BEA2C VA: 0x26BEA2C Slot: 28
	public override int Read(byte[] buffer, int offset, int count) { }

	// RVA: 0x26BEAA4 Offset: 0x26BEAA4 VA: 0x26BEAA4 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x26BEB1C Offset: 0x26BEB1C VA: 0x26BEB1C Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x26BEB94 Offset: 0x26BEB94 VA: 0x26BEB94 Slot: 30
	public override void Write(byte[] buffer, int offset, int count) { }

	// RVA: 0x26BEDFC Offset: 0x26BEDFC VA: 0x26BEDFC Slot: 18
	public override void Flush() { }

	// RVA: 0x26BEE34 Offset: 0x26BEE34 VA: 0x26BEE34 Slot: 17
	protected override void Dispose(bool disposing) { }
}

// Namespace: System.IO.Compression
[ExtensionAttribute] // RVA: 0xDF3564 Offset: 0xDF3564 VA: 0xDF3564
