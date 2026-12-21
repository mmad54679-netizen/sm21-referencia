// namespace: System.Net
// kind: class
// source: dump.cs lines 222740-222826

internal class SimpleAsyncResult : IAsyncResult // TypeDefIndex: 2929
{
	// Fields
	private ManualResetEvent handle; // 0x10
	private bool synch; // 0x18
	private bool isCompleted; // 0x19
	private readonly SimpleAsyncCallback cb; // 0x20
	private object state; // 0x28
	private bool callbackDone; // 0x30
	private Exception exc; // 0x38
	private object locker; // 0x40
	private Nullable<bool> user_read_synch; // 0x48

	// Properties
	public object AsyncState { get; }
	public WaitHandle AsyncWaitHandle { get; }
	public bool CompletedSynchronously { get; }
	internal bool CompletedSynchronouslyPeek { get; }
	public bool IsCompleted { get; }
	internal bool GotException { get; }
	internal Exception Exception { get; }

	// Methods

	// RVA: 0x1DEA200 Offset: 0x1DEA200 VA: 0x1DEA200
	private void .ctor(SimpleAsyncCallback cb) { }

	// RVA: 0x1DEA27C Offset: 0x1DEA27C VA: 0x1DEA27C
	protected void .ctor(AsyncCallback cb, object state) { }

	// RVA: 0x1DEA35C Offset: 0x1DEA35C VA: 0x1DEA35C
	public static void Run(Func<SimpleAsyncResult, bool> func, SimpleAsyncCallback callback) { }

	// RVA: 0x1DEA4E4 Offset: 0x1DEA4E4 VA: 0x1DEA4E4
	public static void RunWithLock(object locker, Func<SimpleAsyncResult, bool> func, SimpleAsyncCallback callback) { }

	// RVA: 0x1DEA5CC Offset: 0x1DEA5CC VA: 0x1DEA5CC
	protected void Reset_internal() { }

	// RVA: 0x1DDEA90 Offset: 0x1DDEA90 VA: 0x1DDEA90
	internal void SetCompleted(bool synch, Exception e) { }

	// RVA: 0x1DEA494 Offset: 0x1DEA494 VA: 0x1DEA494
	internal void SetCompleted(bool synch) { }

	// RVA: 0x1DEA674 Offset: 0x1DEA674 VA: 0x1DEA674
	private void SetCompleted_internal(bool synch, Exception e) { }

	// RVA: 0x1DEA748 Offset: 0x1DEA748 VA: 0x1DEA748
	protected void SetCompleted_internal(bool synch) { }

	// RVA: 0x1DEA724 Offset: 0x1DEA724 VA: 0x1DEA724
	private void DoCallback_private() { }

	// RVA: 0x1DEA754 Offset: 0x1DEA754 VA: 0x1DEA754
	protected void DoCallback_internal() { }

	// RVA: 0x1DEA778 Offset: 0x1DEA778 VA: 0x1DEA778
	internal void WaitUntilComplete() { }

	// RVA: 0x1DEA944 Offset: 0x1DEA944 VA: 0x1DEA944
	internal bool WaitUntilComplete(int timeout, bool exitContext) { }

	// RVA: 0x1DEA9AC Offset: 0x1DEA9AC VA: 0x1DEA9AC Slot: 6
	public object get_AsyncState() { }

	// RVA: 0x1DEA854 Offset: 0x1DEA854 VA: 0x1DEA854 Slot: 5
	public WaitHandle get_AsyncWaitHandle() { }

	// RVA: 0x1DEA9B4 Offset: 0x1DEA9B4 VA: 0x1DEA9B4 Slot: 7
	public bool get_CompletedSynchronously() { }

	// RVA: 0x1DEAA64 Offset: 0x1DEAA64 VA: 0x1DEAA64
	internal bool get_CompletedSynchronouslyPeek() { }

	// RVA: 0x1DEA7C0 Offset: 0x1DEA7C0 VA: 0x1DEA7C0 Slot: 4
	public bool get_IsCompleted() { }

	// RVA: 0x1DDEA80 Offset: 0x1DDEA80 VA: 0x1DDEA80
	internal bool get_GotException() { }

	// RVA: 0x1DEAA6C Offset: 0x1DEAA6C VA: 0x1DEAA6C
	internal Exception get_Exception() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA3BC8 Offset: 0xDA3BC8 VA: 0xDA3BC8
