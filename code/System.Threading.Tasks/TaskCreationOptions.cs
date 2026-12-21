// namespace: System.Threading.Tasks
// kind: enum
// source: dump.cs lines 80257-80272

public enum TaskCreationOptions // TypeDefIndex: 874
{
	// Fields
	public int value__; // 0x0
	public const TaskCreationOptions None = 0;
	public const TaskCreationOptions PreferFairness = 1;
	public const TaskCreationOptions LongRunning = 2;
	public const TaskCreationOptions AttachedToParent = 4;
	public const TaskCreationOptions DenyChildAttach = 8;
	public const TaskCreationOptions HideScheduler = 16;
	public const TaskCreationOptions RunContinuationsAsynchronously = 64;
}

// Namespace: System.Threading.Tasks
[FlagsAttribute] // RVA: 0xD90AC0 Offset: 0xD90AC0 VA: 0xD90AC0
[Serializable]
