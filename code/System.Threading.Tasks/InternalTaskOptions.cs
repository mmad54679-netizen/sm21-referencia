// namespace: System.Threading.Tasks
// kind: enum
// source: dump.cs lines 80273-80290

internal enum InternalTaskOptions // TypeDefIndex: 875
{
	// Fields
	public int value__; // 0x0
	public const InternalTaskOptions None = 0;
	public const InternalTaskOptions InternalOptionsMask = 65280;
	public const InternalTaskOptions ChildReplica = 256;
	public const InternalTaskOptions ContinuationTask = 512;
	public const InternalTaskOptions PromiseTask = 1024;
	public const InternalTaskOptions SelfReplicating = 2048;
	public const InternalTaskOptions LazyCancellation = 4096;
	public const InternalTaskOptions QueuedByRuntime = 8192;
	public const InternalTaskOptions DoNotDispose = 16384;
}

// Namespace: System.Threading.Tasks
[FlagsAttribute] // RVA: 0xD90AD0 Offset: 0xD90AD0 VA: 0xD90AD0
[Serializable]
