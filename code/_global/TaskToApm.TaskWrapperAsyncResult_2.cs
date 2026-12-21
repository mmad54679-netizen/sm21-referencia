// namespace: (global)
// kind: class
// source: dump.cs lines 308287-308319

private sealed class TaskToApm.TaskWrapperAsyncResult : IAsyncResult // TypeDefIndex: 4980
{
	// Fields
	internal readonly Task Task; // 0x10
	private readonly object _state; // 0x18
	private readonly bool _completedSynchronously; // 0x20

	// Properties
	private object System.IAsyncResult.AsyncState { get; }
	private bool System.IAsyncResult.CompletedSynchronously { get; }
	private bool System.IAsyncResult.IsCompleted { get; }
	private WaitHandle System.IAsyncResult.AsyncWaitHandle { get; }

	// Methods

	// RVA: 0x26CE014 Offset: 0x26CE014 VA: 0x26CE014
	internal void .ctor(Task task, object state, bool completedSynchronously) { }

	// RVA: 0x26CE160 Offset: 0x26CE160 VA: 0x26CE160 Slot: 6
	private object System.IAsyncResult.get_AsyncState() { }

	// RVA: 0x26CE168 Offset: 0x26CE168 VA: 0x26CE168 Slot: 7
	private bool System.IAsyncResult.get_CompletedSynchronously() { }

	// RVA: 0x26CE170 Offset: 0x26CE170 VA: 0x26CE170 Slot: 4
	private bool System.IAsyncResult.get_IsCompleted() { }

	// RVA: 0x26CE18C Offset: 0x26CE18C VA: 0x26CE18C Slot: 5
	private WaitHandle System.IAsyncResult.get_AsyncWaitHandle() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDF3574 Offset: 0xDF3574 VA: 0xDF3574
