// namespace: System.Threading.Tasks
// kind: class
// source: dump.cs lines 80903-80919

internal class StandardTaskContinuation : TaskContinuation // TypeDefIndex: 889
{
	// Fields
	internal readonly Task m_task; // 0x10
	internal readonly TaskContinuationOptions m_options; // 0x18
	private readonly TaskScheduler m_taskScheduler; // 0x20

	// Methods

	// RVA: 0x19AD16C Offset: 0x19AD16C VA: 0x19AD16C
	internal void .ctor(Task task, TaskContinuationOptions options, TaskScheduler scheduler) { }

	// RVA: 0x19AD410 Offset: 0x19AD410 VA: 0x19AD410 Slot: 4
	internal override void Run(Task completedTask, bool bCanInlineContinuationTask) { }
}

// Namespace: System.Threading.Tasks
