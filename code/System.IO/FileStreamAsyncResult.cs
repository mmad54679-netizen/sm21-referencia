// namespace: System.IO
// kind: class
// source: dump.cs lines 68694-68734

internal class FileStreamAsyncResult : IAsyncResult // TypeDefIndex: 669
{
	// Fields
	private object state; // 0x10
	private bool completed; // 0x18
	private ManualResetEvent wh; // 0x20
	private AsyncCallback cb; // 0x28
	private bool completedSynch; // 0x30
	public int Count; // 0x34
	public int OriginalCount; // 0x38
	public int BytesRead; // 0x3C
	private AsyncCallback realcb; // 0x40

	// Properties
	public object AsyncState { get; }
	public bool CompletedSynchronously { get; }
	public WaitHandle AsyncWaitHandle { get; }
	public bool IsCompleted { get; }

	// Methods

	// RVA: 0x1F8FF80 Offset: 0x1F8FF80 VA: 0x1F8FF80
	public void .ctor(AsyncCallback cb, object state) { }

	// RVA: 0x1F9003C Offset: 0x1F9003C VA: 0x1F9003C
	private static void CBWrapper(IAsyncResult ares) { }

	// RVA: 0x1F900D8 Offset: 0x1F900D8 VA: 0x1F900D8 Slot: 6
	public object get_AsyncState() { }

	// RVA: 0x1F900E0 Offset: 0x1F900E0 VA: 0x1F900E0 Slot: 7
	public bool get_CompletedSynchronously() { }

	// RVA: 0x1F900E8 Offset: 0x1F900E8 VA: 0x1F900E8 Slot: 5
	public WaitHandle get_AsyncWaitHandle() { }

	// RVA: 0x1F900F0 Offset: 0x1F900F0 VA: 0x1F900F0 Slot: 4
	public bool get_IsCompleted() { }
}

// Namespace: System.IO
