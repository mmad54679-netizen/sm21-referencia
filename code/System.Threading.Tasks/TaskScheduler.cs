// namespace: System.Threading.Tasks
// kind: class
// source: dump.cs lines 81213-81278

public abstract class TaskScheduler // TypeDefIndex: 899
{
	// Fields
	private static ConditionalWeakTable<TaskScheduler, object> s_activeTaskSchedulers; // 0x0
	private static readonly TaskScheduler s_defaultTaskScheduler; // 0x8
	internal static int s_taskSchedulerIdCounter; // 0x10
	private int m_taskSchedulerId; // 0x10
	private static EventHandler<UnobservedTaskExceptionEventArgs> _unobservedTaskException; // 0x18
	private static readonly object _unobservedTaskExceptionLockObject; // 0x20

	// Properties
	internal virtual bool RequiresAtomicStartTransition { get; }
	public static TaskScheduler Default { get; }
	public static TaskScheduler Current { get; }
	internal static TaskScheduler InternalCurrent { get; }
	public int Id { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	protected internal abstract void QueueTask(Task task);

	// RVA: -1 Offset: -1 Slot: 5
	protected abstract bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued);

	// RVA: 0x19B26BC Offset: 0x19B26BC VA: 0x19B26BC
	internal bool TryRunInline(Task task, bool taskWasPreviouslyQueued) { }

	// RVA: 0x19B63EC Offset: 0x19B63EC VA: 0x19B63EC Slot: 6
	protected internal virtual bool TryDequeue(Task task) { }

	// RVA: 0x19B63F4 Offset: 0x19B63F4 VA: 0x19B63F4 Slot: 7
	internal virtual void NotifyWorkItemProgress() { }

	// RVA: 0x19B63F8 Offset: 0x19B63F8 VA: 0x19B63F8 Slot: 8
	internal virtual bool get_RequiresAtomicStartTransition() { }

	// RVA: 0x19AFD80 Offset: 0x19AFD80 VA: 0x19AFD80
	internal void InternalQueueTask(Task task) { }

	// RVA: 0x19B6400 Offset: 0x19B6400 VA: 0x19B6400
	protected void .ctor() { }

	// RVA: 0x19B6488 Offset: 0x19B6488 VA: 0x19B6488
	private void AddToActiveTaskSchedulers() { }

	// RVA: 0x19B6578 Offset: 0x19B6578 VA: 0x19B6578
	public static TaskScheduler get_Default() { }

	// RVA: 0x19B2E1C Offset: 0x19B2E1C VA: 0x19B2E1C
	public static TaskScheduler get_Current() { }

	// RVA: 0x19AC5CC Offset: 0x19AC5CC VA: 0x19AC5CC
	internal static TaskScheduler get_InternalCurrent() { }

	// RVA: 0x19B65E0 Offset: 0x19B65E0 VA: 0x19B65E0
	public int get_Id() { }

	// RVA: 0x19B54A0 Offset: 0x19B54A0 VA: 0x19B54A0
	internal static void PublishUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs ueea) { }

	// RVA: 0x19B6694 Offset: 0x19B6694 VA: 0x19B6694
	private static void .cctor() { }
}

// Namespace: 
