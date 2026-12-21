// namespace: System.Threading
// kind: struct
// source: dump.cs lines 76352-76373

internal struct ExecutionContextSwitcher // TypeDefIndex: 797
{
	// Fields
	internal ExecutionContext.Reader outerEC; // 0x0
	internal bool outerECBelongsToScope; // 0x8
	internal object hecsw; // 0x10
	internal Thread thread; // 0x18

	// Methods

	[HandleProcessCorruptedStateExceptionsAttribute] // RVA: 0xD99F6C Offset: 0xD99F6C VA: 0xD99F6C
	[ReliabilityContractAttribute] // RVA: 0xD99F6C Offset: 0xD99F6C VA: 0xD99F6C
	// RVA: 0xF4F5E4 Offset: 0xF4F5E4 VA: 0xF4F5E4
	internal bool UndoNoThrow() { }

	[ReliabilityContractAttribute] // RVA: 0xD99FAC Offset: 0xD99FAC VA: 0xD99FAC
	// RVA: 0xF4F5EC Offset: 0xF4F5EC VA: 0xF4F5EC
	internal void Undo() { }
}

// Namespace: System.Threading
[Serializable]
