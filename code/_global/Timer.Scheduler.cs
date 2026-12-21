// namespace: (global)
// kind: class
// source: dump.cs lines 78059-78106

private sealed class Timer.Scheduler // TypeDefIndex: 849
{
	// Fields
	private static Timer.Scheduler instance; // 0x0
	private SortedList list; // 0x10
	private ManualResetEvent changed; // 0x18

	// Properties
	public static Timer.Scheduler Instance { get; }

	// Methods

	// RVA: 0x19BB62C Offset: 0x19BB62C VA: 0x19BB62C
	private static void .cctor() { }

	// RVA: 0x19BB7A8 Offset: 0x19BB7A8 VA: 0x19BB7A8
	public static Timer.Scheduler get_Instance() { }

	// RVA: 0x19BB68C Offset: 0x19BB68C VA: 0x19BB68C
	private void .ctor() { }

	// RVA: 0x19BB33C Offset: 0x19BB33C VA: 0x19BB33C
	public void Remove(Timer timer) { }

	// RVA: 0x19BB3EC Offset: 0x19BB3EC VA: 0x19BB3EC
	public void Change(Timer timer, long new_next_run) { }

	// RVA: 0x19BB9A8 Offset: 0x19BB9A8 VA: 0x19BB9A8
	private int FindByDueTime(long nr) { }

	// RVA: 0x19BB878 Offset: 0x19BB878 VA: 0x19BB878
	private void Add(Timer timer) { }

	// RVA: 0x19BB818 Offset: 0x19BB818 VA: 0x19BB818
	private int InternalRemove(Timer timer) { }

	// RVA: 0x19BBB04 Offset: 0x19BBB04 VA: 0x19BBB04
	private static void TimerCB(object o) { }

	// RVA: 0x19BBF0C Offset: 0x19BBF0C VA: 0x19BBF0C
	private void SchedulerThread() { }

	// RVA: 0x19BC46C Offset: 0x19BC46C VA: 0x19BC46C
	private void ShrinkIfNeeded(List<Timer> list, int initial) { }
}

// Namespace: System.Threading
[ComVisibleAttribute] // RVA: 0xD9090C Offset: 0xD9090C VA: 0xD9090C
