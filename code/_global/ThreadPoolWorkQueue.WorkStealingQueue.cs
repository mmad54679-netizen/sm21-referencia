// namespace: (global)
// kind: class
// source: dump.cs lines 77359-77389

internal class ThreadPoolWorkQueue.WorkStealingQueue // TypeDefIndex: 827
{
	// Fields
	internal IThreadPoolWorkItem[] m_array; // 0x10
	private int m_mask; // 0x18
	private int m_headIndex; // 0x1C
	private int m_tailIndex; // 0x20
	private SpinLock m_foreignLock; // 0x24

	// Methods

	// RVA: 0x19B9570 Offset: 0x19B9570 VA: 0x19B9570
	public void LocalPush(IThreadPoolWorkItem obj) { }

	// RVA: 0x19B9A6C Offset: 0x19B9A6C VA: 0x19B9A6C
	public bool LocalFindAndPop(IThreadPoolWorkItem obj) { }

	// RVA: 0x19B9EFC Offset: 0x19B9EFC VA: 0x19B9EFC
	public bool LocalPop(out IThreadPoolWorkItem obj) { }

	// RVA: 0x19BA2DC Offset: 0x19BA2DC VA: 0x19BA2DC
	public bool TrySteal(out IThreadPoolWorkItem obj, ref bool missedSteal) { }

	// RVA: 0x19BA9A0 Offset: 0x19BA9A0 VA: 0x19BA9A0
	private bool TrySteal(out IThreadPoolWorkItem obj, ref bool missedSteal, int millisecondsTimeout) { }

	// RVA: 0x19BAC18 Offset: 0x19BAC18 VA: 0x19BAC18
	public void .ctor() { }
}

// Namespace: 
