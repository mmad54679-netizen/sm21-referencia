// namespace: System.Threading
// kind: class
// source: dump.cs lines 77451-77477

internal sealed class QueueUserWorkItemCallback : IThreadPoolWorkItem // TypeDefIndex: 831
{
	// Fields
	private WaitCallback callback; // 0x10
	private ExecutionContext context; // 0x18
	private object state; // 0x20
	internal static ContextCallback ccb; // 0x0

	// Methods

	// RVA: 0x2141FA4 Offset: 0x2141FA4 VA: 0x2141FA4
	private static void .cctor() { }

	// RVA: 0x214201C Offset: 0x214201C VA: 0x214201C
	internal void .ctor(WaitCallback waitCallback, object stateObj, bool compressStack, ref StackCrawlMark stackMark) { }

	// RVA: 0x21420DC Offset: 0x21420DC VA: 0x21420DC Slot: 4
	private void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem() { }

	// RVA: 0x21421B4 Offset: 0x21421B4 VA: 0x21421B4 Slot: 5
	private void System.Threading.IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae) { }

	// RVA: 0x21421B8 Offset: 0x21421B8 VA: 0x21421B8
	private static void WaitCallback_Context(object state) { }
}

// Namespace: System.Threading
