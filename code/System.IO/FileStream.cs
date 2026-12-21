// namespace: System.IO
// kind: class
// source: dump.cs lines 68483-68657

public class FileStream : Stream // TypeDefIndex: 666
{
	// Fields
	private static byte[] buf_recycle; // 0x0
	private static readonly object buf_recycle_lock; // 0x8
	private byte[] buf; // 0x28
	private string name; // 0x30
	private SafeFileHandle safeHandle; // 0x38
	private bool isExposed; // 0x40
	private long append_startpos; // 0x48
	private FileAccess access; // 0x50
	private bool owner; // 0x54
	private bool async; // 0x55
	private bool canseek; // 0x56
	private bool anonymous; // 0x57
	private bool buf_dirty; // 0x58
	private int buf_size; // 0x5C
	private int buf_length; // 0x60
	private int buf_offset; // 0x64
	private long buf_start; // 0x68

	// Properties
	public override bool CanRead { get; }
	public override bool CanWrite { get; }
	public override bool CanSeek { get; }
	public string Name { get; }
	public override long Length { get; }
	public override long Position { get; set; }
	public virtual SafeFileHandle SafeFileHandle { get; }

	// Methods

	// RVA: 0x1E257F4 Offset: 0x1E257F4 VA: 0x1E257F4
	internal void .ctor(IntPtr handle, FileAccess access, bool ownsHandle, int bufferSize, bool isAsync, bool isConsoleWrapper) { }

	// RVA: 0x1E25C78 Offset: 0x1E25C78 VA: 0x1E25C78
	public void .ctor(string path, FileMode mode, FileAccess access) { }

	// RVA: 0x1E23DB0 Offset: 0x1E23DB0 VA: 0x1E23DB0
	public void .ctor(string path, FileMode mode, FileAccess access, FileShare share) { }

	// RVA: 0x1E23654 Offset: 0x1E23654 VA: 0x1E23654
	public void .ctor(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize) { }

	// RVA: 0x1E263CC Offset: 0x1E263CC VA: 0x1E263CC
	public void .ctor(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, bool useAsync) { }

	// RVA: 0x1E26400 Offset: 0x1E26400 VA: 0x1E26400
	public void .ctor(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, FileOptions options) { }

	// RVA: 0x1E26424 Offset: 0x1E26424 VA: 0x1E26424
	internal void .ctor(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, FileOptions options, string msgPath, bool bFromProxy, bool useLongPath = False, bool checkHost = False) { }

	// RVA: 0x1E25CB0 Offset: 0x1E25CB0 VA: 0x1E25CB0
	internal void .ctor(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, bool isAsync, bool anonymous) { }

	// RVA: 0x1E25CD8 Offset: 0x1E25CD8 VA: 0x1E25CD8
	internal void .ctor(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, bool anonymous, FileOptions options) { }

	// RVA: 0x1E25978 Offset: 0x1E25978 VA: 0x1E25978
	private void Init(SafeFileHandle safeHandle, FileAccess access, bool ownsHandle, int bufferSize, bool isAsync, bool isConsoleWrapper) { }

	// RVA: 0x1E26828 Offset: 0x1E26828 VA: 0x1E26828 Slot: 7
	public override bool get_CanRead() { }

	// RVA: 0x1E2683C Offset: 0x1E2683C VA: 0x1E2683C Slot: 9
	public override bool get_CanWrite() { }

	// RVA: 0x1E26850 Offset: 0x1E26850 VA: 0x1E26850 Slot: 8
	public override bool get_CanSeek() { }

	// RVA: 0x1E26858 Offset: 0x1E26858 VA: 0x1E26858
	public string get_Name() { }

	// RVA: 0x1E26860 Offset: 0x1E26860 VA: 0x1E26860 Slot: 10
	public override long get_Length() { }

	// RVA: 0x1E269EC Offset: 0x1E269EC VA: 0x1E269EC Slot: 11
	public override long get_Position() { }

	// RVA: 0x1E26B74 Offset: 0x1E26B74 VA: 0x1E26B74 Slot: 12
	public override void set_Position(long value) { }

	// RVA: 0x1E26C38 Offset: 0x1E26C38 VA: 0x1E26C38 Slot: 32
	public virtual SafeFileHandle get_SafeFileHandle() { }

	// RVA: 0x1E267F4 Offset: 0x1E267F4 VA: 0x1E267F4
	private void ExposeHandle() { }

	// RVA: 0x1E26E38 Offset: 0x1E26E38 VA: 0x1E26E38 Slot: 29
	public override int ReadByte() { }

	// RVA: 0x1E27120 Offset: 0x1E27120 VA: 0x1E27120 Slot: 31
	public override void WriteByte(byte value) { }

	// RVA: 0x1E2729C Offset: 0x1E2729C VA: 0x1E2729C Slot: 28
	public override int Read([In] [Out] byte[] array, int offset, int count) { }

	// RVA: 0x1E274E0 Offset: 0x1E274E0 VA: 0x1E274E0
	private int ReadInternal(byte[] dest, int offset, int count) { }

	// RVA: 0x1E27650 Offset: 0x1E27650 VA: 0x1E27650 Slot: 20
	public override IAsyncResult BeginRead(byte[] array, int offset, int numBytes, AsyncCallback userCallback, object stateObject) { }

	// RVA: 0x1E278A0 Offset: 0x1E278A0 VA: 0x1E278A0 Slot: 21
	public override int EndRead(IAsyncResult asyncResult) { }

	// RVA: 0x1E279F0 Offset: 0x1E279F0 VA: 0x1E279F0 Slot: 30
	public override void Write(byte[] array, int offset, int count) { }

	// RVA: 0x1E27C10 Offset: 0x1E27C10 VA: 0x1E27C10
	private void WriteInternal(byte[] src, int offset, int count) { }

	// RVA: 0x1E27E6C Offset: 0x1E27E6C VA: 0x1E27E6C Slot: 23
	public override IAsyncResult BeginWrite(byte[] array, int offset, int numBytes, AsyncCallback userCallback, object stateObject) { }

	// RVA: 0x1E280F0 Offset: 0x1E280F0 VA: 0x1E280F0 Slot: 24
	public override void EndWrite(IAsyncResult asyncResult) { }

	// RVA: 0x1E28240 Offset: 0x1E28240 VA: 0x1E28240 Slot: 26
	public override long Seek(long offset, SeekOrigin origin) { }

	// RVA: 0x1E28494 Offset: 0x1E28494 VA: 0x1E28494 Slot: 27
	public override void SetLength(long value) { }

	// RVA: 0x1E286A4 Offset: 0x1E286A4 VA: 0x1E286A4 Slot: 18
	public override void Flush() { }

	// RVA: 0x1E2873C Offset: 0x1E2873C VA: 0x1E2873C Slot: 1
	protected override void Finalize() { }

	// RVA: 0x1E287B4 Offset: 0x1E287B4 VA: 0x1E287B4 Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1E28AD0 Offset: 0x1E28AD0 VA: 0x1E28AD0 Slot: 19
	public override Task FlushAsync(CancellationToken cancellationToken) { }

	// RVA: 0x1E28B7C Offset: 0x1E28B7C VA: 0x1E28B7C Slot: 22
	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x1E28B84 Offset: 0x1E28B84 VA: 0x1E28B84 Slot: 25
	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	// RVA: 0x1E27588 Offset: 0x1E27588 VA: 0x1E27588
	private int ReadSegment(byte[] dest, int dest_offset, int count) { }

	// RVA: 0x1E27DF0 Offset: 0x1E27DF0 VA: 0x1E27DF0
	private int WriteSegment(byte[] src, int src_offset, int count) { }

	// RVA: 0x1E26C80 Offset: 0x1E26C80 VA: 0x1E26C80
	private void FlushBuffer() { }

	// RVA: 0x1E269DC Offset: 0x1E269DC VA: 0x1E269DC
	private void FlushBufferIfDirty() { }

	// RVA: 0x1E270E4 Offset: 0x1E270E4 VA: 0x1E270E4
	private void RefillBuffer() { }

	// RVA: 0x1E26F9C Offset: 0x1E26F9C VA: 0x1E26F9C
	private int ReadData(SafeHandle safeHandle, byte[] buf, int offset, int count) { }

	// RVA: 0x1E265A4 Offset: 0x1E265A4 VA: 0x1E265A4
	private void InitBuffer(int size, bool isZeroSize) { }

	// RVA: 0x1E26500 Offset: 0x1E26500 VA: 0x1E26500
	private string GetSecureFileName(string filename) { }

	// RVA: 0x1E26430 Offset: 0x1E26430 VA: 0x1E26430
	private string GetSecureFileName(string filename, bool full) { }

	// RVA: 0x1E28B8C Offset: 0x1E28B8C VA: 0x1E28B8C
	private static void .cctor() { }
}

// Namespace: 
