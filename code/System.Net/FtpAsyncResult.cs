// namespace: System.Net
// kind: class
// source: dump.cs lines 221204-221275

internal class FtpAsyncResult : IAsyncResult // TypeDefIndex: 2903
{
	// Fields
	private FtpWebResponse response; // 0x10
	private ManualResetEvent waitHandle; // 0x18
	private Exception exception; // 0x20
	private AsyncCallback callback; // 0x28
	private Stream stream; // 0x30
	private object state; // 0x38
	private bool completed; // 0x40
	private bool synch; // 0x41
	private object locker; // 0x48

	// Properties
	public object AsyncState { get; }
	public WaitHandle AsyncWaitHandle { get; }
	public bool CompletedSynchronously { get; }
	public bool IsCompleted { get; }
	internal bool GotException { get; }
	internal Exception Exception { get; }
	internal FtpWebResponse Response { get; }
	internal Stream Stream { get; set; }

	// Methods

	// RVA: 0x1A1A9F4 Offset: 0x1A1A9F4 VA: 0x1A1A9F4
	public void .ctor(AsyncCallback callback, object state) { }

	// RVA: 0x1A1AA78 Offset: 0x1A1AA78 VA: 0x1A1AA78 Slot: 6
	public object get_AsyncState() { }

	// RVA: 0x1A1AA80 Offset: 0x1A1AA80 VA: 0x1A1AA80 Slot: 5
	public WaitHandle get_AsyncWaitHandle() { }

	// RVA: 0x1A1AB68 Offset: 0x1A1AB68 VA: 0x1A1AB68 Slot: 7
	public bool get_CompletedSynchronously() { }

	// RVA: 0x1A1AB70 Offset: 0x1A1AB70 VA: 0x1A1AB70 Slot: 4
	public bool get_IsCompleted() { }

	// RVA: 0x1A1AC04 Offset: 0x1A1AC04 VA: 0x1A1AC04
	internal bool get_GotException() { }

	// RVA: 0x1A1AC14 Offset: 0x1A1AC14 VA: 0x1A1AC14
	internal Exception get_Exception() { }

	// RVA: 0x1A1AC1C Offset: 0x1A1AC1C VA: 0x1A1AC1C
	internal FtpWebResponse get_Response() { }

	// RVA: 0x1A1AC24 Offset: 0x1A1AC24 VA: 0x1A1AC24
	internal Stream get_Stream() { }

	// RVA: 0x1A1AC2C Offset: 0x1A1AC2C VA: 0x1A1AC2C
	internal void set_Stream(Stream value) { }

	// RVA: 0x1A1AC34 Offset: 0x1A1AC34 VA: 0x1A1AC34
	internal bool WaitUntilComplete(int timeout, bool exitContext) { }

	// RVA: 0x1A1AC9C Offset: 0x1A1AC9C VA: 0x1A1AC9C
	internal void SetCompleted(bool synch, Exception exc, FtpWebResponse response) { }

	// RVA: 0x1A1AE20 Offset: 0x1A1AE20 VA: 0x1A1AE20
	internal void SetCompleted(bool synch, FtpWebResponse response) { }

	// RVA: 0x1A1AE30 Offset: 0x1A1AE30 VA: 0x1A1AE30
	internal void SetCompleted(bool synch, Exception exc) { }

	// RVA: 0x1A1AD58 Offset: 0x1A1AD58 VA: 0x1A1AD58
	internal void DoCallback() { }
}

// Namespace: System.Net
