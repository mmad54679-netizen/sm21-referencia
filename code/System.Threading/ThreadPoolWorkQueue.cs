// namespace: System.Threading
// kind: class
// source: dump.cs lines 77272-77310

internal sealed class ThreadPoolWorkQueue // TypeDefIndex: 825
{
	// Fields
	internal ThreadPoolWorkQueue.QueueSegment queueHead; // 0x10
	internal ThreadPoolWorkQueue.QueueSegment queueTail; // 0x18
	internal static ThreadPoolWorkQueue.SparseArray<ThreadPoolWorkQueue.WorkStealingQueue> allThreadQueues; // 0x0
	private int numOutstandingThreadRequests; // 0x20

	// Methods

	// RVA: 0x19B9210 Offset: 0x19B9210 VA: 0x19B9210
	public void .ctor() { }

	// RVA: 0x19B92E8 Offset: 0x19B92E8 VA: 0x19B92E8
	public ThreadPoolWorkQueueThreadLocals EnsureCurrentThreadHasQueue() { }

	// RVA: 0x19B9468 Offset: 0x19B9468 VA: 0x19B9468
	internal void EnsureThreadRequested() { }

	// RVA: 0x19B9520 Offset: 0x19B9520 VA: 0x19B9520
	internal void MarkThreadRequestSatisfied() { }

	// RVA: 0x19B8FB0 Offset: 0x19B8FB0 VA: 0x19B8FB0
	public void Enqueue(IThreadPoolWorkItem callback, bool forceGlobal) { }

	// RVA: 0x19B90DC Offset: 0x19B90DC VA: 0x19B90DC
	internal bool LocalFindAndPop(IThreadPoolWorkItem callback) { }

	// RVA: 0x19B9D2C Offset: 0x19B9D2C VA: 0x19B9D2C
	public void Dequeue(ThreadPoolWorkQueueThreadLocals tl, out IThreadPoolWorkItem callback, out bool missedSteal) { }

	// RVA: 0x19BA2E4 Offset: 0x19BA2E4 VA: 0x19BA2E4
	internal static bool Dispatch() { }

	// RVA: 0x19BA870 Offset: 0x19BA870 VA: 0x19BA870
	private static void .cctor() { }
}

// Namespace: 
