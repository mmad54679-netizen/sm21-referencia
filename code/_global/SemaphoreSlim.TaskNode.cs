// namespace: (global)
// kind: class
// source: dump.cs lines 76007-76026

private sealed class SemaphoreSlim.TaskNode : Task<bool>, IThreadPoolWorkItem // TypeDefIndex: 782
{
	// Fields
	internal SemaphoreSlim.TaskNode Prev; // 0x58
	internal SemaphoreSlim.TaskNode Next; // 0x60

	// Methods

	// RVA: 0x2143A44 Offset: 0x2143A44 VA: 0x2143A44
	internal void .ctor() { }

	// RVA: 0x2144780 Offset: 0x2144780 VA: 0x2144780 Slot: 4
	private void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

	// RVA: 0x21447D4 Offset: 0x21447D4 VA: 0x21447D4 Slot: 5
	private void System.Threading.IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xD90538 Offset: 0xD90538 VA: 0xD90538
