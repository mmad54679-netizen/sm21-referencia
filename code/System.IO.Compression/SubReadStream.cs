// namespace: System.IO.Compression
// kind: class
// source: dump.cs lines 308045-308110

internal sealed class SubReadStream : Stream // TypeDefIndex: 4973
{
	// Fields
	private readonly long _startInSuperStream; // 0x28
	private long _positionInSuperStream; // 0x30
	private readonly long _endInSuperStream; // 0x38
	private readonly Stream _superStream; // 0x40
	private bool _canRead; // 0x48
	private bool _isDisposed; // 0x49

	// Properties
	public override long Length { get; }
	public override long Position { get; set; }
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }

	// Methods

	// RVA: 0x26C5B14 Offset: 0x26C5B14 VA: 0x26C5B14
	public void .ctor(Stream superStream, long startPosition, long maxLength) { }

	// RVA: 0x26C5BB0 Offset: 0x26C5BB0 VA: 0x26C5BB0 Slot: 10
	public override long get_Length() { }

	// RVA: 0x26C5C90 Offset: 0x26C5C90 VA: 0x26C5C90 Slot: 11
	public override long get_Position() { }

	// RVA: 0x26C5CB8 Offset: 0x26C5CB8 VA: 0x26C5CB8 Slot: 12
	public override void set_Position(long value) { }

	// RVA: 0x26C5D30 Offset: 0x26C5D30 VA: 0x26C5D30 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x26C5D7C Offset: 0x26C5D7C VA: 0x26C5D7C Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x26C5D84 Offset: 0x26C5D84 VA: 0x26C5D84 Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x26C5BDC Offset: 0x26C5BDC VA: 0x26C5BDC
	private void ThrowIfDisposed() { }

	// RVA: 0x26C5D8C Offset: 0x26C5D8C VA: 0x26C5D8C
	private void ThrowIfCantRead() { }

	// RVA: 0x26C5E1C Offset: 0x26C5E1C VA: 0x26C5E1C Slot: 28
	public override int Read(byte[] buffer, int offset, int count) { }

	// RVA: 0x26C5EE0 Offset: 0x26C5EE0 VA: 0x26C5EE0 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x26C5F58 Offset: 0x26C5F58 VA: 0x26C5F58 Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x26C5FD0 Offset: 0x26C5FD0 VA: 0x26C5FD0 Slot: 30
	public override void Write(byte[] buffer, int offset, int count) { }

	// RVA: 0x26C6048 Offset: 0x26C6048 VA: 0x26C6048 Slot: 18
	public override void Flush() { }

	// RVA: 0x26C60C0 Offset: 0x26C60C0 VA: 0x26C60C0 Slot: 17
	protected override void Dispose(bool disposing) { }
}

// Namespace: System.IO.Compression
