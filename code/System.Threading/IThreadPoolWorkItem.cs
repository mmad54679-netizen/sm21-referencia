// namespace: System.Threading
// kind: interface
// source: dump.cs lines 77205-77217

internal interface IThreadPoolWorkItem // TypeDefIndex: 821
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void ExecuteWorkItem();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void MarkAborted(ThreadAbortException tae);
}

// Namespace: System.Threading
[ComVisibleAttribute] // RVA: 0xD907E0 Offset: 0xD907E0 VA: 0xD907E0
