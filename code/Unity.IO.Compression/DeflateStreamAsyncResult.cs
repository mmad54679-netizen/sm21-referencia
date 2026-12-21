// namespace: Unity.IO.Compression
// kind: class
// source: dump.cs lines 420900-420959

internal class DeflateStreamAsyncResult : IAsyncResult // TypeDefIndex: 7782
{
	// Fields
	public byte[] buffer; // 0x10
	public int offset; // 0x18
	public int count; // 0x1C
	public bool isWrite; // 0x20
	private object m_AsyncObject; // 0x28
	private object m_AsyncState; // 0x30
	private AsyncCallback m_AsyncCallback; // 0x38
	private object m_Result; // 0x40
	internal bool m_CompletedSynchronously; // 0x48
	private int m_InvokedCallback; // 0x4C
	private int m_Completed; // 0x50
	private object m_Event; // 0x58

	// Properties
	public object AsyncState { get; }
	public WaitHandle AsyncWaitHandle { get; }
	public bool CompletedSynchronously { get; }
	public bool IsCompleted { get; }
	internal object Result { get; }

	// Methods

	// RVA: 0x2AEBC20 Offset: 0x2AEBC20 VA: 0x2AEBC20
	public void .ctor(object asyncObject, object asyncState, AsyncCallback asyncCallback, byte[] buffer, int offset, int count) { }

	// RVA: 0x2AED6EC Offset: 0x2AED6EC VA: 0x2AED6EC Slot: 6
	public object get_AsyncState() { }

	// RVA: 0x2AED134 Offset: 0x2AED134 VA: 0x2AED134 Slot: 5
	public WaitHandle get_AsyncWaitHandle() { }

	// RVA: 0x2AED6F4 Offset: 0x2AED6F4 VA: 0x2AED6F4 Slot: 7
	public bool get_CompletedSynchronously() { }

	// RVA: 0x2AEBC9C Offset: 0x2AEBC9C VA: 0x2AEBC9C Slot: 4
	public bool get_IsCompleted() { }

	// RVA: 0x2AED6FC Offset: 0x2AED6FC VA: 0x2AED6FC
	internal object get_Result() { }

	// RVA: 0x2AED214 Offset: 0x2AED214 VA: 0x2AED214
	internal void Close() { }

	// RVA: 0x2AEBC8C Offset: 0x2AEBC8C VA: 0x2AEBC8C
	internal void InvokeCallback(bool completedSynchronously, object result) { }

	// RVA: 0x2AEBFEC Offset: 0x2AEBFEC VA: 0x2AEBFEC
	internal void InvokeCallback(object result) { }

	// RVA: 0x2AED704 Offset: 0x2AED704 VA: 0x2AED704
	private void Complete(bool completedSynchronously, object result) { }

	// RVA: 0x2AED714 Offset: 0x2AED714 VA: 0x2AED714
	private void Complete(object result) { }
}

// Namespace: Unity.IO.Compression
