// namespace: System.Threading.Tasks
// kind: class
// source: dump.cs lines 80966-80982

internal sealed class TaskSchedulerAwaitTaskContinuation : AwaitTaskContinuation // TypeDefIndex: 892
{
	// Fields
	private readonly TaskScheduler m_scheduler; // 0x20

	// Methods

	// RVA: 0x19B2108 Offset: 0x19B2108 VA: 0x19B2108
	internal void .ctor(TaskScheduler scheduler, Action action, bool flowExecutionContext, ref StackCrawlMark stackMark) { }

	// RVA: 0x19B6790 Offset: 0x19B6790 VA: 0x19B6790 Slot: 4
	internal sealed override void Run(Task ignored, bool canInlineContinuationTask) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xD90B00 Offset: 0xD90B00 VA: 0xD90B00
[Serializable]
