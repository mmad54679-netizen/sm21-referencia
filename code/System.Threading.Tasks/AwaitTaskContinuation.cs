// namespace: System.Threading.Tasks
// kind: class
// source: dump.cs lines 81002-81059

internal class AwaitTaskContinuation : TaskContinuation, IThreadPoolWorkItem // TypeDefIndex: 894
{
	// Fields
	private readonly ExecutionContext m_capturedContext; // 0x10
	protected readonly Action m_action; // 0x18
	private static ContextCallback s_invokeActionCallback; // 0x0

	// Properties
	internal static bool IsValidLocationForInlining { get; }

	// Methods

	// RVA: 0x19ABDC4 Offset: 0x19ABDC4 VA: 0x19ABDC4
	internal void .ctor(Action action, bool flowExecutionContext, ref StackCrawlMark stackMark) { }

	// RVA: 0x19ABE70 Offset: 0x19ABE70 VA: 0x19ABE70
	internal void .ctor(Action action, bool flowExecutionContext) { }

	// RVA: 0x19ABF00 Offset: 0x19ABF00 VA: 0x19ABF00
	protected Task CreateTask(Action<object> action, object state, TaskScheduler scheduler) { }

	// RVA: 0x19AC124 Offset: 0x19AC124 VA: 0x19AC124 Slot: 4
	internal override void Run(Task task, bool canInlineContinuationTask) { }

	// RVA: 0x19AC244 Offset: 0x19AC244 VA: 0x19AC244
	internal static bool get_IsValidLocationForInlining() { }

	// RVA: 0x19AC68C Offset: 0x19AC68C VA: 0x19AC68C
	private void ExecuteWorkItemHelper() { }

	// RVA: 0x19AC7F0 Offset: 0x19AC7F0 VA: 0x19AC7F0 Slot: 5
	private void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

	// RVA: 0x19AC818 Offset: 0x19AC818 VA: 0x19AC818 Slot: 6
	private void System.Threading.IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae) { }

	// RVA: 0x19AC81C Offset: 0x19AC81C VA: 0x19AC81C
	private static void InvokeAction(object state) { }

	// RVA: 0x19AC888 Offset: 0x19AC888 VA: 0x19AC888
	protected static ContextCallback GetInvokeActionCallback() { }

	// RVA: 0x19AC390 Offset: 0x19AC390 VA: 0x19AC390
	protected void RunCallback(ContextCallback callback, object state, ref Task currentTask) { }

	// RVA: 0x19ACA5C Offset: 0x19ACA5C VA: 0x19ACA5C
	internal static void RunOrScheduleAction(Action action, bool allowInlining, ref Task currentTask) { }

	// RVA: 0x19ACBD0 Offset: 0x19ACBD0 VA: 0x19ACBD0
	internal static void UnsafeScheduleAction(Action action, Task task) { }

	// RVA: 0x19AC918 Offset: 0x19AC918 VA: 0x19AC918
	protected static void ThrowAsyncIfNecessary(Exception exc) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xD90B10 Offset: 0xD90B10 VA: 0xD90B10
[Serializable]
