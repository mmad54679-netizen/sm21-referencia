// namespace: (global)
// kind: struct
// source: dump.cs lines 274090-274107

private struct UnitySynchronizationContext.WorkRequest // TypeDefIndex: 4007
{
	// Fields
	private readonly SendOrPostCallback m_DelagateCallback; // 0x0
	private readonly object m_DelagateState; // 0x8
	private readonly ManualResetEvent m_WaitHandle; // 0x10

	// Methods

	// RVA: 0xF60B10 Offset: 0xF60B10 VA: 0xF60B10
	public void .ctor(SendOrPostCallback callback, object state, ManualResetEvent waitHandle) { }

	// RVA: 0xF60B1C Offset: 0xF60B1C VA: 0xF60B1C
	public void Invoke() { }
}

// Namespace: UnityEngine
[RequiredByNativeCodeAttribute] // RVA: 0xDAFB0C Offset: 0xDAFB0C VA: 0xDAFB0C
