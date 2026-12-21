// namespace: System.IO
// kind: class
// source: dump.cs lines 68076-68171

public class UnmanagedMemoryStream : Stream // TypeDefIndex: 656
{
	// Fields
	private SafeBuffer _buffer; // 0x28
	private byte* _mem; // 0x30
	private long _length; // 0x38
	private long _capacity; // 0x40
	private long _position; // 0x48
	private long _offset; // 0x50
	private FileAccess _access; // 0x58
	internal bool _isOpen; // 0x5C
	private Task<int> _lastReadTask; // 0x60

	// Properties
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }
	public override long Length { get; }
	public override long Position { get; set; }
	[CLSCompliantAttribute] // RVA: 0xD9C498 Offset: 0xD9C498 VA: 0xD9C498
	public byte* PositionPointer { get; }

	// Methods

	// RVA: 0x1F984B0 Offset: 0x1F984B0 VA: 0x1F984B0
	protected void .ctor() { }

	[CLSCompliantAttribute] // RVA: 0xD999EC Offset: 0xD999EC VA: 0xD999EC
	// RVA: 0x1FA1F28 Offset: 0x1FA1F28 VA: 0x1FA1F28
	public void .ctor(byte* pointer, long length) { }

	// RVA: 0x1FA1FBC Offset: 0x1FA1FBC VA: 0x1FA1FBC
	internal void .ctor(byte* pointer, long length, long capacity, FileAccess access, bool skipSecurityCheck) { }

	// RVA: 0x1F98524 Offset: 0x1F98524 VA: 0x1F98524
	internal void Initialize(byte* pointer, long length, long capacity, FileAccess access, bool skipSecurityCheck) { }

	// RVA: 0x1FA2060 Offset: 0x1FA2060 VA: 0x1FA2060 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x1FA207C Offset: 0x1FA207C VA: 0x1FA207C Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x1FA2084 Offset: 0x1FA2084 VA: 0x1FA2084 Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x1F98838 Offset: 0x1F98838 VA: 0x1F98838 Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1FA20A0 Offset: 0x1FA20A0 VA: 0x1FA20A0 Slot: 18
	public override void Flush() { }

	[ComVisibleAttribute] // RVA: 0xD99A00 Offset: 0xD99A00 VA: 0xD99A00
	// RVA: 0x1FA20B8 Offset: 0x1FA20B8 VA: 0x1FA20B8 Slot: 19
	public override Task FlushAsync(CancellationToken cancellationToken) { }

	// RVA: 0x1FA2224 Offset: 0x1FA2224 VA: 0x1FA2224 Slot: 10
	public override long get_Length() { }

	// RVA: 0x1FA2244 Offset: 0x1FA2244 VA: 0x1FA2244 Slot: 11
	public override long get_Position() { }

	// RVA: 0x1FA227C Offset: 0x1FA227C VA: 0x1FA227C Slot: 12
	public override void set_Position(long value) { }

	// RVA: 0x1FA234C Offset: 0x1FA234C VA: 0x1FA234C
	public byte* get_PositionPointer() { }

	// RVA: 0x1FA2480 Offset: 0x1FA2480 VA: 0x1FA2480 Slot: 28
	public override int Read([In] [Out] byte[] buffer, int offset, int count) { }

	[ComVisibleAttribute] // RVA: 0xD99A14 Offset: 0xD99A14 VA: 0xD99A14
	// RVA: 0x1FA277C Offset: 0x1FA277C VA: 0x1FA277C Slot: 22
	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x1FA2AA0 Offset: 0x1FA2AA0 VA: 0x1FA2AA0 Slot: 29
	public override int ReadByte() { }

	// RVA: 0x1FA2BDC Offset: 0x1FA2BDC VA: 0x1FA2BDC Slot: 26
	public override long Seek(long offset, SeekOrigin loc) { }

	// RVA: 0x1FA2D34 Offset: 0x1FA2D34 VA: 0x1FA2D34 Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x1FA2F18 Offset: 0x1FA2F18 VA: 0x1FA2F18 Slot: 30
	public override void Write(byte[] buffer, int offset, int count) { }

	[ComVisibleAttribute] // RVA: 0xD99A28 Offset: 0xD99A28 VA: 0xD99A28
	// RVA: 0x1FA32DC Offset: 0x1FA32DC VA: 0x1FA32DC Slot: 25
	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x1FA35AC Offset: 0x1FA35AC VA: 0x1FA35AC Slot: 31
	public override void WriteByte(byte value) { }
}

// Namespace: System.IO
