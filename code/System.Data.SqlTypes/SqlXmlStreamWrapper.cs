// namespace: System.Data.SqlTypes
// kind: class
// source: dump.cs lines 330960-331037

internal sealed class SqlXmlStreamWrapper : Stream // TypeDefIndex: 5466
{
	// Fields
	private Stream _stream; // 0x28
	private long _lPosition; // 0x30
	private bool _isClosed; // 0x38

	// Properties
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x178F004 Offset: 0x178F004 VA: 0x178F004
	internal void .ctor(Stream stream) { }

	// RVA: 0x178F8AC Offset: 0x178F8AC VA: 0x178F8AC Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x178F970 Offset: 0x178F970 VA: 0x178F970 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x178F9B8 Offset: 0x178F9B8 VA: 0x178F9B8 Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x178FA00 Offset: 0x178FA00 VA: 0x178FA00 Slot: 10
	public override long get_Length() { }

	// RVA: 0x178FBC4 Offset: 0x178FBC4 VA: 0x178FBC4 Slot: 11
	public override long get_Position() { }

	// RVA: 0x178FC28 Offset: 0x178FC28 VA: 0x178FC28 Slot: 12
	public override void set_Position(long value) { }

	// RVA: 0x178FCF8 Offset: 0x178FCF8 VA: 0x178FCF8 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x178FE74 Offset: 0x178FE74 VA: 0x178FE74 Slot: 28
	public override int Read(byte[] buffer, int offset, int count) { }

	// RVA: 0x17900CC Offset: 0x17900CC VA: 0x17900CC Slot: 30
	public override void Write(byte[] buffer, int offset, int count) { }

	// RVA: 0x1790324 Offset: 0x1790324 VA: 0x1790324 Slot: 29
	public override int ReadByte() { }

	// RVA: 0x1790440 Offset: 0x1790440 VA: 0x1790440 Slot: 31
	public override void WriteByte(byte value) { }

	// RVA: 0x179052C Offset: 0x179052C VA: 0x179052C Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x17905C8 Offset: 0x17905C8 VA: 0x17905C8 Slot: 18
	public override void Flush() { }

	// RVA: 0x17905E4 Offset: 0x17905E4 VA: 0x17905E4 Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: 0x178FB14 Offset: 0x178FB14 VA: 0x178FB14
	private void ThrowIfStreamCannotSeek(string method) { }

	// RVA: 0x179001C Offset: 0x179001C VA: 0x179001C
	private void ThrowIfStreamCannotRead(string method) { }

	// RVA: 0x1790274 Offset: 0x1790274 VA: 0x1790274
	private void ThrowIfStreamCannotWrite(string method) { }

	// RVA: 0x178FA74 Offset: 0x178FA74 VA: 0x178FA74
	private void ThrowIfStreamClosed(string method) { }

	// RVA: 0x178F8F4 Offset: 0x178F8F4 VA: 0x178F8F4
	private bool IsStreamClosed() { }
}

// Namespace: System.Data.Common
