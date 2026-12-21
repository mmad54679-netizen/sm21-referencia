// namespace: System
// kind: class
// source: dump.cs lines 211402-211448

internal abstract class IOAsyncResult : IAsyncResult // TypeDefIndex: 2583
{
	// Fields
	private AsyncCallback async_callback; // 0x10
	private object async_state; // 0x18
	private ManualResetEvent wait_handle; // 0x20
	private bool completed_synchronously; // 0x28
	private bool completed; // 0x29

	// Properties
	public AsyncCallback AsyncCallback { get; }
	public object AsyncState { get; }
	public WaitHandle AsyncWaitHandle { get; }
	public bool CompletedSynchronously { get; set; }
	public bool IsCompleted { get; set; }

	// Methods

	// RVA: 0x23A4820 Offset: 0x23A4820 VA: 0x23A4820
	protected void .ctor(AsyncCallback async_callback, object async_state) { }

	// RVA: 0x23A4858 Offset: 0x23A4858 VA: 0x23A4858
	public AsyncCallback get_AsyncCallback() { }

	// RVA: 0x23A4860 Offset: 0x23A4860 VA: 0x23A4860 Slot: 6
	public object get_AsyncState() { }

	// RVA: 0x23A4868 Offset: 0x23A4868 VA: 0x23A4868 Slot: 5
	public WaitHandle get_AsyncWaitHandle() { }

	// RVA: 0x23A4950 Offset: 0x23A4950 VA: 0x23A4950 Slot: 7
	public bool get_CompletedSynchronously() { }

	// RVA: 0x23A4958 Offset: 0x23A4958 VA: 0x23A4958
	protected void set_CompletedSynchronously(bool value) { }

	// RVA: 0x23A4964 Offset: 0x23A4964 VA: 0x23A4964 Slot: 4
	public bool get_IsCompleted() { }

	// RVA: 0x23A496C Offset: 0x23A496C VA: 0x23A496C
	protected void set_IsCompleted(bool value) { }

	// RVA: -1 Offset: -1 Slot: 8
	internal abstract void CompleteDisposed();
}

// Namespace: System
