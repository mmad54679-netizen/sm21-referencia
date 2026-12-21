// namespace: System.Threading.Tasks
// kind: class
// source: dump.cs lines 81387-81424

internal sealed class ThreadPoolTaskScheduler : TaskScheduler // TypeDefIndex: 906
{
	// Fields
	private static readonly ParameterizedThreadStart s_longRunningThreadWork; // 0x0

	// Properties
	internal override bool RequiresAtomicStartTransition { get; }

	// Methods

	// RVA: 0x19B6724 Offset: 0x19B6724 VA: 0x19B6724
	internal void .ctor() { }

	// RVA: 0x19B7068 Offset: 0x19B7068 VA: 0x19B7068
	private static void LongRunningThreadWork(object obj) { }

	// RVA: 0x19B70EC Offset: 0x19B70EC VA: 0x19B70EC Slot: 4
	protected internal override void QueueTask(Task task) { }

	// RVA: 0x19B7390 Offset: 0x19B7390 VA: 0x19B7390 Slot: 5
	protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued) { }

	// RVA: 0x19B74FC Offset: 0x19B74FC VA: 0x19B74FC Slot: 6
	protected internal override bool TryDequeue(Task task) { }

	// RVA: 0x19B7504 Offset: 0x19B7504 VA: 0x19B7504 Slot: 7
	internal override void NotifyWorkItemProgress() { }

	// RVA: 0x19B75A0 Offset: 0x19B75A0 VA: 0x19B75A0 Slot: 8
	internal override bool get_RequiresAtomicStartTransition() { }

	// RVA: 0x19B75A8 Offset: 0x19B75A8 VA: 0x19B75A8
	private static void .cctor() { }
}

// Namespace: System.Security
[ComVisibleAttribute] // RVA: 0xD90BB8 Offset: 0xD90BB8 VA: 0xD90BB8
[AttributeUsageAttribute] // RVA: 0xD90BB8 Offset: 0xD90BB8 VA: 0xD90BB8
