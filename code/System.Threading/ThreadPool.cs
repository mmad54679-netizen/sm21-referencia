// namespace: System.Threading
// kind: class
// source: dump.cs lines 77478-77544

public static class ThreadPool // TypeDefIndex: 832
{
	// Methods

	// RVA: 0x19B8978 Offset: 0x19B8978 VA: 0x19B8978
	public static bool SetMaxThreads(int workerThreads, int completionPortThreads) { }

	// RVA: 0x19B8980 Offset: 0x19B8980 VA: 0x19B8980
	public static bool SetMinThreads(int workerThreads, int completionPortThreads) { }

	// RVA: 0x19B8988 Offset: 0x19B8988 VA: 0x19B8988
	private static RegisteredWaitHandle RegisterWaitForSingleObject(WaitHandle waitObject, WaitOrTimerCallback callBack, object state, uint millisecondsTimeOutInterval, bool executeOnlyOnce, ref StackCrawlMark stackMark, bool compressStack) { }

	// RVA: 0x19B8C6C Offset: 0x19B8C6C VA: 0x19B8C6C
	public static RegisteredWaitHandle RegisterWaitForSingleObject(WaitHandle waitObject, WaitOrTimerCallback callBack, object state, TimeSpan timeout, bool executeOnlyOnce) { }

	// RVA: 0x19ABAD4 Offset: 0x19ABAD4 VA: 0x19ABAD4
	public static bool QueueUserWorkItem(WaitCallback callBack, object state) { }

	// RVA: 0x19B8ED0 Offset: 0x19B8ED0 VA: 0x19B8ED0
	public static bool QueueUserWorkItem(WaitCallback callBack) { }

	// RVA: 0x19B8C3C Offset: 0x19B8C3C VA: 0x19B8C3C
	public static bool UnsafeQueueUserWorkItem(WaitCallback callBack, object state) { }

	// RVA: 0x19B8DC0 Offset: 0x19B8DC0 VA: 0x19B8DC0
	private static bool QueueUserWorkItemHelper(WaitCallback callBack, object state, ref StackCrawlMark stackMark, bool compressStack) { }

	// RVA: 0x19AC540 Offset: 0x19AC540 VA: 0x19AC540
	internal static void UnsafeQueueCustomWorkItem(IThreadPoolWorkItem workItem, bool forceGlobal) { }

	// RVA: 0x19B743C Offset: 0x19B743C VA: 0x19B743C
	internal static bool TryPopCustomWorkItem(IThreadPoolWorkItem workItem) { }

	// RVA: 0x19B9154 Offset: 0x19B9154 VA: 0x19B9154
	internal static bool RequestWorkerThread() { }

	// RVA: 0x19B8F04 Offset: 0x19B8F04 VA: 0x19B8F04
	private static void EnsureVMInitialized() { }

	// RVA: 0x19B8984 Offset: 0x19B8984 VA: 0x19B8984
	private static bool SetMinThreadsNative(int workerThreads, int completionPortThreads) { }

	// RVA: 0x19B897C Offset: 0x19B897C VA: 0x19B897C
	private static bool SetMaxThreadsNative(int workerThreads, int completionPortThreads) { }

	// RVA: 0x19B915C Offset: 0x19B915C VA: 0x19B915C
	internal static bool NotifyWorkItemComplete() { }

	// RVA: 0x19B9160 Offset: 0x19B9160 VA: 0x19B9160
	internal static void ReportThreadStatus(bool isWorking) { }

	// RVA: 0x19B7508 Offset: 0x19B7508 VA: 0x19B7508
	internal static void NotifyWorkItemProgress() { }

	// RVA: 0x19B9168 Offset: 0x19B9168 VA: 0x19B9168
	internal static void NotifyWorkItemProgressNative() { }

	// RVA: 0x19B916C Offset: 0x19B916C VA: 0x19B916C
	internal static bool IsThreadPoolHosted() { }

	// RVA: 0x19B9158 Offset: 0x19B9158 VA: 0x19B9158
	private static void InitializeVMTp(ref bool enableWorkerTracking) { }
}

// Namespace: System.Threading
[ComVisibleAttribute] // RVA: 0xD90808 Offset: 0xD90808 VA: 0xD90808
