// namespace: System.Threading
// kind: class
// source: dump.cs lines 78001-78046

public sealed class Timer : MarshalByRefObject, IDisposable // TypeDefIndex: 847
{
	// Fields
	private static readonly Timer.Scheduler scheduler; // 0x0
	private TimerCallback callback; // 0x18
	private object state; // 0x20
	private long due_time_ms; // 0x28
	private long period_ms; // 0x30
	private long next_run; // 0x38
	private bool disposed; // 0x40
	private const long MaxValue = 4294967294;

	// Methods

	// RVA: 0x19B3E30 Offset: 0x19B3E30 VA: 0x19B3E30
	public void .ctor(TimerCallback callback, object state, int dueTime, int period) { }

	// RVA: 0x19BAFF8 Offset: 0x19BAFF8 VA: 0x19BAFF8
	public void .ctor(TimerCallback callback, object state, TimeSpan dueTime, TimeSpan period) { }

	// RVA: 0x19BAF44 Offset: 0x19BAF44 VA: 0x19BAF44
	private void Init(TimerCallback callback, object state, long dueTime, long period) { }

	// RVA: 0x19BB2B4 Offset: 0x19BB2B4 VA: 0x19BB2B4
	public bool Change(int dueTime, int period) { }

	// RVA: 0x19BB2D8 Offset: 0x19BB2D8 VA: 0x19BB2D8
	public bool Change(TimeSpan dueTime, TimeSpan period) { }

	// RVA: 0x19B4B74 Offset: 0x19B4B74 VA: 0x19B4B74 Slot: 6
	public void Dispose() { }

	// RVA: 0x19BB090 Offset: 0x19BB090 VA: 0x19BB090
	private bool Change(long dueTime, long period, bool first) { }

	// RVA: 0x19B3E88 Offset: 0x19B3E88 VA: 0x19B3E88
	internal void KeepRootedWhileScheduled() { }

	// RVA: 0x19BB3E8 Offset: 0x19BB3E8 VA: 0x19BB3E8
	private static long GetTimeMonotonic() { }

	// RVA: 0x19BB574 Offset: 0x19BB574 VA: 0x19BB574
	private static void .cctor() { }
}

// Namespace: 
