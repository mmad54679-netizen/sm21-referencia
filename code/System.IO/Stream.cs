// namespace: System.IO
// kind: class
// source: dump.cs lines 66933-67098

public abstract class Stream : MarshalByRefObject, IDisposable // TypeDefIndex: 635
{
	// Fields
	public static readonly Stream Null; // 0x0
	private const int _DefaultCopyBufferSize = 81920;
	private Stream.ReadWriteTask _activeReadWriteTask; // 0x18
	private SemaphoreSlim _asyncActiveSemaphore; // 0x20

	// Properties
	public abstract bool CanRead { get; }
	public abstract bool CanSeek { get; }
	public abstract bool CanWrite { get; }
	public abstract long Length { get; }
	public abstract long Position { get; set; }
	[ComVisibleAttribute] // RVA: 0xD9C470 Offset: 0xD9C470 VA: 0xD9C470
	public virtual int ReadTimeout { get; }
	[ComVisibleAttribute] // RVA: 0xD9C484 Offset: 0xD9C484 VA: 0xD9C484
	public virtual int WriteTimeout { get; }

	// Methods

	// RVA: 0x1F98894 Offset: 0x1F98894 VA: 0x1F98894
	internal SemaphoreSlim EnsureAsyncActiveSemaphoreInitialized() { }

	// RVA: -1 Offset: -1 Slot: 7
	public abstract bool get_CanRead();

	// RVA: -1 Offset: -1 Slot: 8
	public abstract bool get_CanSeek();

	// RVA: -1 Offset: -1 Slot: 9
	public abstract bool get_CanWrite();

	// RVA: -1 Offset: -1 Slot: 10
	public abstract long get_Length();

	// RVA: -1 Offset: -1 Slot: 11
	public abstract long get_Position();

	// RVA: -1 Offset: -1 Slot: 12
	public abstract void set_Position(long value);

	// RVA: 0x1F98984 Offset: 0x1F98984 VA: 0x1F98984 Slot: 13
	public virtual int get_ReadTimeout() { }

	// RVA: 0x1F98A04 Offset: 0x1F98A04 VA: 0x1F98A04 Slot: 14
	public virtual int get_WriteTimeout() { }

	[ComVisibleAttribute] // RVA: 0xD998A0 Offset: 0xD998A0 VA: 0xD998A0
	// RVA: 0x1F98A84 Offset: 0x1F98A84 VA: 0x1F98A84
	public Task CopyToAsync(Stream destination) { }

	[ComVisibleAttribute] // RVA: 0xD998B4 Offset: 0xD998B4 VA: 0xD998B4
	// RVA: 0x1F98A90 Offset: 0x1F98A90 VA: 0x1F98A90
	public Task CopyToAsync(Stream destination, int bufferSize) { }

	[ComVisibleAttribute] // RVA: 0xD998C8 Offset: 0xD998C8 VA: 0xD998C8
	// RVA: 0x1F91F30 Offset: 0x1F91F30 VA: 0x1F91F30 Slot: 15
	public virtual Task CopyToAsync(Stream destination, int bufferSize, CancellationToken cancellationToken) { }

	[AsyncStateMachineAttribute] // RVA: 0xD998DC Offset: 0xD998DC VA: 0xD998DC
	// RVA: 0x1F98B24 Offset: 0x1F98B24 VA: 0x1F98B24
	private Task CopyToAsyncInternal(Stream destination, int bufferSize, CancellationToken cancellationToken) { }

	// RVA: 0x1F98C4C Offset: 0x1F98C4C VA: 0x1F98C4C
	public void CopyTo(Stream destination) { }

	// RVA: 0x1F98E40 Offset: 0x1F98E40 VA: 0x1F98E40
	private void InternalCopyTo(Stream destination, int bufferSize) { }

	// RVA: 0x1F98F20 Offset: 0x1F98F20 VA: 0x1F98F20 Slot: 16
	public virtual void Close() { }

	// RVA: 0x1F98FA0 Offset: 0x1F98FA0 VA: 0x1F98FA0 Slot: 6
	public void Dispose() { }

	// RVA: 0x1F90C5C Offset: 0x1F90C5C VA: 0x1F90C5C Slot: 17
	protected virtual void Dispose(bool disposing) { }

	// RVA: -1 Offset: -1 Slot: 18
	public abstract void Flush();

	[ComVisibleAttribute] // RVA: 0xD99940 Offset: 0xD99940 VA: 0xD99940
	// RVA: 0x1F98FB0 Offset: 0x1F98FB0 VA: 0x1F98FB0 Slot: 19
	public virtual Task FlushAsync(CancellationToken cancellationToken) { }

	// RVA: 0x1F99188 Offset: 0x1F99188 VA: 0x1F99188 Slot: 20
	public virtual IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	// RVA: 0x1F99190 Offset: 0x1F99190 VA: 0x1F99190
	internal IAsyncResult BeginReadInternal(byte[] buffer, int offset, int count, AsyncCallback callback, object state, bool serializeAsynchronously) { }

	// RVA: 0x1F99978 Offset: 0x1F99978 VA: 0x1F99978 Slot: 21
	public virtual int EndRead(IAsyncResult asyncResult) { }

	[ComVisibleAttribute] // RVA: 0xD99954 Offset: 0xD99954 VA: 0xD99954
	// RVA: 0x1F99B7C Offset: 0x1F99B7C VA: 0x1F99B7C Slot: 22
	public virtual Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x1F99C3C Offset: 0x1F99C3C VA: 0x1F99C3C
	private Task<int> BeginEndReadAsync(byte[] buffer, int offset, int count) { }

	// RVA: 0x1F99DDC Offset: 0x1F99DDC VA: 0x1F99DDC Slot: 23
	public virtual IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	// RVA: 0x1F99DE4 Offset: 0x1F99DE4 VA: 0x1F99DE4
	internal IAsyncResult BeginWriteInternal(byte[] buffer, int offset, int count, AsyncCallback callback, object state, bool serializeAsynchronously) { }

	// RVA: 0x1F996EC Offset: 0x1F996EC VA: 0x1F996EC
	private void RunReadWriteTaskWhenReady(Task asyncWaiter, Stream.ReadWriteTask readWriteTask) { }

	// RVA: 0x1F998A8 Offset: 0x1F998A8 VA: 0x1F998A8
	private void RunReadWriteTask(Stream.ReadWriteTask readWriteTask) { }

	// RVA: 0x1F9A150 Offset: 0x1F9A150 VA: 0x1F9A150 Slot: 24
	public virtual void EndWrite(IAsyncResult asyncResult) { }

	[ComVisibleAttribute] // RVA: 0xD99968 Offset: 0xD99968 VA: 0xD99968
	// RVA: 0x1F9A340 Offset: 0x1F9A340 VA: 0x1F9A340
	public Task WriteAsync(byte[] buffer, int offset, int count) { }

	[ComVisibleAttribute] // RVA: 0xD9997C Offset: 0xD9997C VA: 0xD9997C
	// RVA: 0x1F9A3E4 Offset: 0x1F9A3E4 VA: 0x1F9A3E4 Slot: 25
	public virtual Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x1F9A49C Offset: 0x1F9A49C VA: 0x1F9A49C
	private Task BeginEndWriteAsync(byte[] buffer, int offset, int count) { }

	// RVA: -1 Offset: -1 Slot: 26
	public abstract long Seek(long offset, SeekOrigin origin);

	// RVA: -1 Offset: -1 Slot: 27
	public abstract void SetLength(long value);

	// RVA: -1 Offset: -1 Slot: 28
	public abstract int Read([In] [Out] byte[] buffer, int offset, int count);

	// RVA: 0x1F9A63C Offset: 0x1F9A63C VA: 0x1F9A63C Slot: 29
	public virtual int ReadByte() { }

	// RVA: -1 Offset: -1 Slot: 30
	public abstract void Write(byte[] buffer, int offset, int count);

	// RVA: 0x1F9A6E0 Offset: 0x1F9A6E0 VA: 0x1F9A6E0 Slot: 31
	public virtual void WriteByte(byte value) { }

	// RVA: 0x1F99410 Offset: 0x1F99410 VA: 0x1F99410
	internal IAsyncResult BlockingBeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	// RVA: 0x1F99B78 Offset: 0x1F99B78 VA: 0x1F99B78
	internal static int BlockingEndRead(IAsyncResult asyncResult) { }

	// RVA: 0x1F99FE4 Offset: 0x1F99FE4 VA: 0x1F99FE4
	internal IAsyncResult BlockingBeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	// RVA: 0x1F9A33C Offset: 0x1F9A33C VA: 0x1F9A33C
	internal static void BlockingEndWrite(IAsyncResult asyncResult) { }

	// RVA: 0x1F90874 Offset: 0x1F90874 VA: 0x1F90874
	protected void .ctor() { }

	// RVA: 0x1F9A964 Offset: 0x1F9A964 VA: 0x1F9A964
	private static void .cctor() { }
}

// Namespace: 
