// namespace: System.IO
// kind: class
// source: dump.cs lines 66764-66896

public class MemoryStream : Stream // TypeDefIndex: 632
{
	// Fields
	private byte[] _buffer; // 0x28
	private int _origin; // 0x30
	private int _position; // 0x34
	private int _length; // 0x38
	private int _capacity; // 0x3C
	private bool _expandable; // 0x40
	private bool _writable; // 0x41
	private bool _exposable; // 0x42
	private bool _isOpen; // 0x43
	private Task<int> _lastReadTask; // 0x48

	// Properties
	public override bool CanRead { get; }
	public override bool CanSeek { get; }
	public override bool CanWrite { get; }
	public virtual int Capacity { get; set; }
	public override long Length { get; }
	public override long Position { get; set; }

	// Methods

	// RVA: 0x1F90770 Offset: 0x1F90770 VA: 0x1F90770
	public void .ctor() { }

	// RVA: 0x1F90778 Offset: 0x1F90778 VA: 0x1F90778
	public void .ctor(int capacity) { }

	// RVA: 0x1F9087C Offset: 0x1F9087C VA: 0x1F9087C
	public void .ctor(byte[] buffer) { }

	// RVA: 0x1F90884 Offset: 0x1F90884 VA: 0x1F90884
	public void .ctor(byte[] buffer, bool writable) { }

	// RVA: 0x1F90980 Offset: 0x1F90980 VA: 0x1F90980
	public void .ctor(byte[] buffer, int index, int count) { }

	// RVA: 0x1F9098C Offset: 0x1F9098C VA: 0x1F9098C
	public void .ctor(byte[] buffer, int index, int count, bool writable, bool publiclyVisible) { }

	// RVA: 0x1F90B8C Offset: 0x1F90B8C VA: 0x1F90B8C Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x1F90B94 Offset: 0x1F90B94 VA: 0x1F90B94 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x1F90B9C Offset: 0x1F90B9C VA: 0x1F90B9C Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x1F90BA4 Offset: 0x1F90BA4 VA: 0x1F90BA4
	private void EnsureWriteable() { }

	// RVA: 0x1F90C48 Offset: 0x1F90C48 VA: 0x1F90C48 Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1F90C60 Offset: 0x1F90C60 VA: 0x1F90C60
	private bool EnsureCapacity(int value) { }

	// RVA: 0x1F90D58 Offset: 0x1F90D58 VA: 0x1F90D58 Slot: 18
	public override void Flush() { }

	[ComVisibleAttribute] // RVA: 0xD99864 Offset: 0xD99864 VA: 0xD99864
	// RVA: 0x1F90D5C Offset: 0x1F90D5C VA: 0x1F90D5C Slot: 19
	public override Task FlushAsync(CancellationToken cancellationToken) { }

	// RVA: 0x1F90EC8 Offset: 0x1F90EC8 VA: 0x1F90EC8 Slot: 32
	public virtual byte[] GetBuffer() { }

	// RVA: 0x1F90F64 Offset: 0x1F90F64 VA: 0x1F90F64
	internal byte[] InternalGetBuffer() { }

	// RVA: 0x1F90F6C Offset: 0x1F90F6C VA: 0x1F90F6C
	internal int InternalGetPosition() { }

	// RVA: 0x1F9100C Offset: 0x1F9100C VA: 0x1F9100C
	internal int InternalReadInt32() { }

	// RVA: 0x1F91138 Offset: 0x1F91138 VA: 0x1F91138
	internal int InternalEmulateRead(int count) { }

	// RVA: 0x1F91170 Offset: 0x1F91170 VA: 0x1F91170 Slot: 33
	public virtual int get_Capacity() { }

	// RVA: 0x1F91194 Offset: 0x1F91194 VA: 0x1F91194 Slot: 34
	public virtual void set_Capacity(int value) { }

	// RVA: 0x1F91370 Offset: 0x1F91370 VA: 0x1F91370 Slot: 10
	public override long get_Length() { }

	// RVA: 0x1F91398 Offset: 0x1F91398 VA: 0x1F91398 Slot: 11
	public override long get_Position() { }

	// RVA: 0x1F913BC Offset: 0x1F913BC VA: 0x1F913BC Slot: 12
	public override void set_Position(long value) { }

	// RVA: 0x1F91498 Offset: 0x1F91498 VA: 0x1F91498 Slot: 28
	public override int Read([In] [Out] byte[] buffer, int offset, int count) { }

	[ComVisibleAttribute] // RVA: 0xD99878 Offset: 0xD99878 VA: 0xD99878
	// RVA: 0x1F916E4 Offset: 0x1F916E4 VA: 0x1F916E4 Slot: 22
	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x1F91A60 Offset: 0x1F91A60 VA: 0x1F91A60 Slot: 29
	public override int ReadByte() { }

	// RVA: 0x1F91AC8 Offset: 0x1F91AC8 VA: 0x1F91AC8 Slot: 15
	public override Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken) { }

	// RVA: 0x1F92188 Offset: 0x1F92188 VA: 0x1F92188 Slot: 26
	public override long Seek(long offset, SeekOrigin loc) { }

	// RVA: 0x1F92324 Offset: 0x1F92324 VA: 0x1F92324 Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x1F92444 Offset: 0x1F92444 VA: 0x1F92444 Slot: 35
	public virtual byte[] ToArray() { }

	// RVA: 0x1F924FC Offset: 0x1F924FC VA: 0x1F924FC Slot: 30
	public override void Write(byte[] buffer, int offset, int count) { }

	[ComVisibleAttribute] // RVA: 0xD9988C Offset: 0xD9988C VA: 0xD9988C
	// RVA: 0x1F92804 Offset: 0x1F92804 VA: 0x1F92804 Slot: 25
	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x1F92B24 Offset: 0x1F92B24 VA: 0x1F92B24 Slot: 31
	public override void WriteByte(byte value) { }
}

// Namespace: System.IO
[ComVisibleAttribute] // RVA: 0xD8FE48 Offset: 0xD8FE48 VA: 0xD8FE48
[Serializable]
