// namespace: System.Threading
// kind: enum
// source: dump.cs lines 77166-77178

internal enum StackCrawlMark // TypeDefIndex: 818
{
	// Fields
	public int value__; // 0x0
	public const StackCrawlMark LookForMe = 0;
	public const StackCrawlMark LookForMyCaller = 1;
	public const StackCrawlMark LookForMyCallersCaller = 2;
	public const StackCrawlMark LookForThread = 3;
}

// Namespace: System.Threading
[ComVisibleAttribute] // RVA: 0xD907B8 Offset: 0xD907B8 VA: 0xD907B8
[Serializable]
