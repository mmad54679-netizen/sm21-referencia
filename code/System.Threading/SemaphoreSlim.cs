// namespace: System.Threading
// kind: class
// source: dump.cs lines 75934-76006

public class SemaphoreSlim : IDisposable // TypeDefIndex: 781
{
	// Fields
	private int m_currentCount; // 0x10
	private readonly int m_maxCount; // 0x14
	private int m_waitCount; // 0x18
	private object m_lockObj; // 0x20
	private ManualResetEvent m_waitHandle; // 0x28
	private SemaphoreSlim.TaskNode m_asyncHead; // 0x30
	private SemaphoreSlim.TaskNode m_asyncTail; // 0x38
	private static readonly Task<bool> s_trueTask; // 0x0
	private const int NO_MAXIMUM = 2147483647;
	private static Action<object> s_cancellationTokenCanceledEventHandler; // 0x8

	// Methods

	// RVA: 0x2142E14 Offset: 0x2142E14 VA: 0x2142E14
	public void .ctor(int initialCount, int maxCount) { }

	// RVA: 0x2142FD0 Offset: 0x2142FD0 VA: 0x2142FD0
	public void Wait() { }

	// RVA: 0x2142FDC Offset: 0x2142FDC VA: 0x2142FDC
	public bool Wait(int millisecondsTimeout, CancellationToken cancellationToken) { }

	// RVA: 0x21437E0 Offset: 0x21437E0 VA: 0x21437E0
	private bool WaitUntilCountOrTimeout(int millisecondsTimeout, uint startTime, CancellationToken cancellationToken) { }

	// RVA: 0x2143874 Offset: 0x2143874 VA: 0x2143874
	public Task WaitAsync() { }

	// RVA: 0x214353C Offset: 0x214353C VA: 0x214353C
	public Task<bool> WaitAsync(int millisecondsTimeout, CancellationToken cancellationToken) { }

	// RVA: 0x2143880 Offset: 0x2143880 VA: 0x2143880
	private SemaphoreSlim.TaskNode CreateAndAddAsyncWaiter() { }

	// RVA: 0x2143AB4 Offset: 0x2143AB4 VA: 0x2143AB4
	private bool RemoveAsyncWaiter(SemaphoreSlim.TaskNode task) { }

	[AsyncStateMachineAttribute] // RVA: 0xD99E70 Offset: 0xD99E70 VA: 0xD99E70
	// RVA: 0x2143910 Offset: 0x2143910 VA: 0x2143910
	private Task<bool> WaitUntilCountOrTimeoutAsync(SemaphoreSlim.TaskNode asyncWaiter, int millisecondsTimeout, CancellationToken cancellationToken) { }

	// RVA: 0x2143B40 Offset: 0x2143B40 VA: 0x2143B40
	public int Release() { }

	// RVA: 0x2143B48 Offset: 0x2143B48 VA: 0x2143B48
	public int Release(int releaseCount) { }

	// RVA: 0x2143DF8 Offset: 0x2143DF8 VA: 0x2143DF8
	private static void QueueWaiterTask(SemaphoreSlim.TaskNode waiterTask) { }

	// RVA: 0x2143E04 Offset: 0x2143E04 VA: 0x2143E04 Slot: 4
	public void Dispose() { }

	// RVA: 0x2143E80 Offset: 0x2143E80 VA: 0x2143E80 Slot: 5
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x2143EDC Offset: 0x2143EDC VA: 0x2143EDC
	private static void CancellationTokenCanceledEventHandler(object obj) { }

	// RVA: 0x2143484 Offset: 0x2143484 VA: 0x2143484
	private void CheckDispose() { }

	// RVA: 0x2142FC8 Offset: 0x2142FC8 VA: 0x2142FC8
	private static string GetResourceString(string str) { }

	// RVA: 0x2143FC4 Offset: 0x2143FC4 VA: 0x2143FC4
	private static void .cctor() { }
}

// Namespace: 
