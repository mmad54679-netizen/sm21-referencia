// namespace: System.IO.Compression
// kind: class
// source: dump.cs lines 307968-308044

internal sealed class WrappedStream : Stream // TypeDefIndex: 4972
{
	// Fields
	private readonly Stream _baseStream; // 0x28
	private readonly bool _closeBaseStream; // 0x30
	private readonly Action<ZipArchiveEntry> _onClosed; // 0x38
	private readonly ZipArchiveEntry _zipArchiveEntry; // 0x40
	private bool _isDisposed; // 0x48

	// Properties
	public override long Length { get; }
	public override long Position { get; set; }
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }

	// Methods

	// RVA: 0x26C60E0 Offset: 0x26C60E0 VA: 0x26C60E0
	internal void .ctor(Stream baseStream, bool closeBaseStream) { }

	// RVA: 0x26C60F0 Offset: 0x26C60F0 VA: 0x26C60F0
	private void .ctor(Stream baseStream, bool closeBaseStream, ZipArchiveEntry entry, Action<ZipArchiveEntry> onClosed) { }

	// RVA: 0x26C6190 Offset: 0x26C6190 VA: 0x26C6190
	internal void .ctor(Stream baseStream, ZipArchiveEntry entry, Action<ZipArchiveEntry> onClosed) { }

	// RVA: 0x26C61A0 Offset: 0x26C61A0 VA: 0x26C61A0 Slot: 10
	public override long get_Length() { }

	// RVA: 0x26C6288 Offset: 0x26C6288 VA: 0x26C6288 Slot: 11
	public override long get_Position() { }

	// RVA: 0x26C62BC Offset: 0x26C62BC VA: 0x26C62BC Slot: 12
	public override void set_Position(long value) { }

	// RVA: 0x26C6390 Offset: 0x26C6390 VA: 0x26C6390 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x26C63C0 Offset: 0x26C63C0 VA: 0x26C63C0 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x26C63F0 Offset: 0x26C63F0 VA: 0x26C63F0 Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x26C61D4 Offset: 0x26C61D4 VA: 0x26C61D4
	private void ThrowIfDisposed() { }

	// RVA: 0x26C6420 Offset: 0x26C6420 VA: 0x26C6420
	private void ThrowIfCantRead() { }

	// RVA: 0x26C64B0 Offset: 0x26C64B0 VA: 0x26C64B0
	private void ThrowIfCantWrite() { }

	// RVA: 0x26C6300 Offset: 0x26C6300 VA: 0x26C6300
	private void ThrowIfCantSeek() { }

	// RVA: 0x26C6540 Offset: 0x26C6540 VA: 0x26C6540 Slot: 28
	public override int Read(byte[] buffer, int offset, int count) { }

	// RVA: 0x26C65A0 Offset: 0x26C65A0 VA: 0x26C65A0 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x26C65F8 Offset: 0x26C65F8 VA: 0x26C65F8 Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x26C6648 Offset: 0x26C6648 VA: 0x26C6648 Slot: 30
	public override void Write(byte[] buffer, int offset, int count) { }

	// RVA: 0x26C66A8 Offset: 0x26C66A8 VA: 0x26C66A8 Slot: 18
	public override void Flush() { }

	// RVA: 0x26C66E8 Offset: 0x26C66E8 VA: 0x26C66E8 Slot: 17
	protected override void Dispose(bool disposing) { }
}

// Namespace: System.IO.Compression
