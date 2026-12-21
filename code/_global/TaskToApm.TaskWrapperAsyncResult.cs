// namespace: (global)
// kind: class
// source: dump.cs lines 81338-81370

private sealed class TaskToApm.TaskWrapperAsyncResult : IAsyncResult // TypeDefIndex: 904
{
	// Fields
	internal readonly Task Task; // 0x10
	private readonly object m_state; // 0x18
	private readonly bool m_completedSynchronously; // 0x20

	// Properties
	private object System.IAsyncResult.AsyncState { get; }
	private bool System.IAsyncResult.CompletedSynchronously { get; }
	private bool System.IAsyncResult.IsCompleted { get; }
	private WaitHandle System.IAsyncResult.AsyncWaitHandle { get; }

	// Methods

	// RVA: 0x19B6D78 Offset: 0x19B6D78 VA: 0x19B6D78
	internal void .ctor(Task task, object state, bool completedSynchronously) { }

	// RVA: 0x19B6F8C Offset: 0x19B6F8C VA: 0x19B6F8C Slot: 6
	private object System.IAsyncResult.get_AsyncState() { }

	// RVA: 0x19B6F94 Offset: 0x19B6F94 VA: 0x19B6F94 Slot: 7
	private bool System.IAsyncResult.get_CompletedSynchronously() { }

	// RVA: 0x19B6F9C Offset: 0x19B6F9C VA: 0x19B6F9C Slot: 4
	private bool System.IAsyncResult.get_IsCompleted() { }

	// RVA: 0x19B6FB4 Offset: 0x19B6FB4 VA: 0x19B6FB4 Slot: 5
	private WaitHandle System.IAsyncResult.get_AsyncWaitHandle() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xD90BA8 Offset: 0xD90BA8 VA: 0xD90BA8
