// namespace: System.Threading.Tasks
// kind: class
// source: dump.cs lines 80232-80250

internal sealed class CompletionActionInvoker : IThreadPoolWorkItem // TypeDefIndex: 872
{
	// Fields
	private readonly ITaskCompletionAction m_action; // 0x10
	private readonly Task m_completingTask; // 0x18

	// Methods

	// RVA: 0x19ACD10 Offset: 0x19ACD10 VA: 0x19ACD10
	internal void .ctor(ITaskCompletionAction action, Task completingTask) { }

	// RVA: 0x19ACD48 Offset: 0x19ACD48 VA: 0x19ACD48 Slot: 4
	public void ExecuteWorkItem() { }

	// RVA: 0x19ACE00 Offset: 0x19ACE00 VA: 0x19ACE00 Slot: 5
	public void MarkAborted(ThreadAbortException tae) { }
}

// Namespace: System.Threading.Tasks
