// namespace: System.Net
// kind: class
// source: dump.cs lines 219606-219679

internal class LazyAsyncResult : IAsyncResult // TypeDefIndex: 2853
{
	// Fields
	[ThreadStaticAttribute] // RVA: 0xDA4344 Offset: 0xDA4344 VA: 0xDA4344
	private static LazyAsyncResult.ThreadContext t_ThreadContext; // 0x80000000
	private object m_AsyncObject; // 0x10
	private object m_AsyncState; // 0x18
	private AsyncCallback m_AsyncCallback; // 0x20
	private object m_Result; // 0x28
	private int m_IntCompleted; // 0x30
	private bool m_UserEvent; // 0x34
	private object m_Event; // 0x38

	// Properties
	private static LazyAsyncResult.ThreadContext CurrentThreadContext { get; }
	internal object AsyncObject { get; }
	public object AsyncState { get; }
	public WaitHandle AsyncWaitHandle { get; }
	public bool CompletedSynchronously { get; }
	public bool IsCompleted { get; }
	internal bool InternalPeekCompleted { get; }

	// Methods

	// RVA: 0x1DE1F24 Offset: 0x1DE1F24 VA: 0x1DE1F24
	private static LazyAsyncResult.ThreadContext get_CurrentThreadContext() { }

	// RVA: 0x1DE1FAC Offset: 0x1DE1FAC VA: 0x1DE1FAC
	internal void .ctor(object myObject, object myState, AsyncCallback myCallBack) { }

	// RVA: 0x1DE204C Offset: 0x1DE204C VA: 0x1DE204C
	internal object get_AsyncObject() { }

	// RVA: 0x1DE2054 Offset: 0x1DE2054 VA: 0x1DE2054 Slot: 6
	public object get_AsyncState() { }

	// RVA: 0x1DE205C Offset: 0x1DE205C VA: 0x1DE205C Slot: 5
	public WaitHandle get_AsyncWaitHandle() { }

	// RVA: 0x1DE2110 Offset: 0x1DE2110 VA: 0x1DE2110
	private bool LazilyCreateEvent(out ManualResetEvent waitHandle) { }

	// RVA: 0x1DE22D8 Offset: 0x1DE22D8 VA: 0x1DE22D8 Slot: 7
	public bool get_CompletedSynchronously() { }

	// RVA: 0x1DE230C Offset: 0x1DE230C VA: 0x1DE230C Slot: 4
	public bool get_IsCompleted() { }

	// RVA: 0x1DE22C8 Offset: 0x1DE22C8 VA: 0x1DE22C8
	internal bool get_InternalPeekCompleted() { }

	// RVA: 0x1DE2340 Offset: 0x1DE2340 VA: 0x1DE2340
	protected void ProtectedInvokeCallback(object result, IntPtr userToken) { }

	// RVA: 0x1DE2520 Offset: 0x1DE2520 VA: 0x1DE2520
	internal void InvokeCallback(object result) { }

	// RVA: 0x1DE2578 Offset: 0x1DE2578 VA: 0x1DE2578 Slot: 8
	protected virtual void Complete(IntPtr userToken) { }

	// RVA: 0x1DE26A8 Offset: 0x1DE26A8 VA: 0x1DE26A8
	private void WorkerThreadComplete(object state) { }

	// RVA: 0x1DE271C Offset: 0x1DE271C VA: 0x1DE271C Slot: 9
	protected virtual void Cleanup() { }

	// RVA: 0x1DE2720 Offset: 0x1DE2720 VA: 0x1DE2720
	internal object InternalWaitForCompletion() { }

	// RVA: 0x1DE2728 Offset: 0x1DE2728 VA: 0x1DE2728
	private object WaitForCompletion(bool snap) { }
}

// Namespace: 
