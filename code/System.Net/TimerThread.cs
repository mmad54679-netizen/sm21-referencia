// namespace: System.Net
// kind: class
// source: dump.cs lines 219704-219730

internal static class TimerThread // TypeDefIndex: 2856
{
	// Fields
	private static LinkedList<WeakReference> s_Queues; // 0x0
	private static LinkedList<WeakReference> s_NewQueues; // 0x8
	private static int s_ThreadState; // 0x10
	private static AutoResetEvent s_ThreadReadyEvent; // 0x18
	private static ManualResetEvent s_ThreadShutdownEvent; // 0x20
	private static WaitHandle[] s_ThreadEvents; // 0x28
	private static Hashtable s_QueuesCache; // 0x30

	// Methods

	// RVA: 0x1A8F23C Offset: 0x1A8F23C VA: 0x1A8F23C
	private static void .cctor() { }

	// RVA: 0x1A8F454 Offset: 0x1A8F454 VA: 0x1A8F454
	internal static TimerThread.Queue CreateQueue(int durationMilliseconds) { }

	// RVA: 0x1A8F700 Offset: 0x1A8F700 VA: 0x1A8F700
	private static void StopTimerThread() { }

	// RVA: 0x1A8F78C Offset: 0x1A8F78C VA: 0x1A8F78C
	private static void OnDomainUnload(object sender, EventArgs e) { }
}

// Namespace: 
