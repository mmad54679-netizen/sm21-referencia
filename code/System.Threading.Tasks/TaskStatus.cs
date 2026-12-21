// namespace: System.Threading.Tasks
// kind: enum
// source: dump.cs lines 79501-79517

public enum TaskStatus // TypeDefIndex: 865
{
	// Fields
	public int value__; // 0x0
	public const TaskStatus Created = 0;
	public const TaskStatus WaitingForActivation = 1;
	public const TaskStatus WaitingToRun = 2;
	public const TaskStatus Running = 3;
	public const TaskStatus WaitingForChildrenToComplete = 4;
	public const TaskStatus RanToCompletion = 5;
	public const TaskStatus Canceled = 6;
	public const TaskStatus Faulted = 7;
}

// Namespace: System.Threading.Tasks
[DebuggerTypeProxyAttribute] // RVA: 0xD90A08 Offset: 0xD90A08 VA: 0xD90A08
[DebuggerDisplayAttribute] // RVA: 0xD90A08 Offset: 0xD90A08 VA: 0xD90A08
