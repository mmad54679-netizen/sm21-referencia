// namespace: (global)
// kind: class
// source: dump.cs lines 77390-77419

internal class ThreadPoolWorkQueue.QueueSegment // TypeDefIndex: 828
{
	// Fields
	internal readonly IThreadPoolWorkItem[] nodes; // 0x10
	private int indexes; // 0x18
	public ThreadPoolWorkQueue.QueueSegment Next; // 0x20

	// Methods

	// RVA: 0x19BA8E8 Offset: 0x19BA8E8 VA: 0x19BA8E8
	private void GetIndexes(out int upper, out int lower) { }

	// RVA: 0x19BA928 Offset: 0x19BA928 VA: 0x19BA928
	private bool CompareExchangeIndexes(ref int prevUpper, int newUpper, ref int prevLower, int newLower) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A264 Offset: 0xD9A264 VA: 0xD9A264
	// RVA: 0x19B9284 Offset: 0x19B9284 VA: 0x19B9284
	public void .ctor() { }

	// RVA: 0x19BA28C Offset: 0x19BA28C VA: 0x19BA28C
	public bool IsUsedUp() { }

	// RVA: 0x19B99A0 Offset: 0x19B99A0 VA: 0x19B99A0
	public bool TryEnqueue(IThreadPoolWorkItem node) { }

	// RVA: 0x19BA194 Offset: 0x19BA194 VA: 0x19BA194
	public bool TryDequeue(out IThreadPoolWorkItem node) { }
}

// Namespace: System.Threading
