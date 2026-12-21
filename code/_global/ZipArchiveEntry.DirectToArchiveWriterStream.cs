// namespace: (global)
// kind: class
// source: dump.cs lines 307637-307701

private sealed class ZipArchiveEntry.DirectToArchiveWriterStream : Stream // TypeDefIndex: 4960
{
	// Fields
	private long _position; // 0x28
	private CheckSumAndSizeWriteStream _crcSizeStream; // 0x30
	private bool _everWritten; // 0x38
	private bool _isDisposed; // 0x39
	private ZipArchiveEntry _entry; // 0x40
	private bool _usedZip64inLH; // 0x48
	private bool _canWrite; // 0x49

	// Properties
	public override long Length { get; }
	public override long Position { get; set; }
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }

	// Methods

	// RVA: 0x26CC898 Offset: 0x26CC898 VA: 0x26CC898
	public void .ctor(CheckSumAndSizeWriteStream crcSizeStream, ZipArchiveEntry entry) { }

	// RVA: 0x26CD4DC Offset: 0x26CD4DC VA: 0x26CD4DC Slot: 10
	public override long get_Length() { }

	// RVA: 0x26CD608 Offset: 0x26CD608 VA: 0x26CD608 Slot: 11
	public override long get_Position() { }

	// RVA: 0x26CD62C Offset: 0x26CD62C VA: 0x26CD62C Slot: 12
	public override void set_Position(long value) { }

	// RVA: 0x26CD6A4 Offset: 0x26CD6A4 VA: 0x26CD6A4 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x26CD6AC Offset: 0x26CD6AC VA: 0x26CD6AC Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x26CD6B4 Offset: 0x26CD6B4 VA: 0x26CD6B4 Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x26CD554 Offset: 0x26CD554 VA: 0x26CD554
	private void ThrowIfDisposed() { }

	// RVA: 0x26CD6BC Offset: 0x26CD6BC VA: 0x26CD6BC Slot: 28
	public override int Read(byte[] buffer, int offset, int count) { }

	// RVA: 0x26CD734 Offset: 0x26CD734 VA: 0x26CD734 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x26CD7AC Offset: 0x26CD7AC VA: 0x26CD7AC Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x26CD824 Offset: 0x26CD824 VA: 0x26CD824 Slot: 30
	public override void Write(byte[] buffer, int offset, int count) { }

	// RVA: 0x26CD9C0 Offset: 0x26CD9C0 VA: 0x26CD9C0 Slot: 18
	public override void Flush() { }

	// RVA: 0x26CD9F8 Offset: 0x26CD9F8 VA: 0x26CD9F8 Slot: 17
	protected override void Dispose(bool disposing) { }
}

// Namespace: 
[FlagsAttribute] // RVA: 0xDF3544 Offset: 0xDF3544 VA: 0xDF3544
