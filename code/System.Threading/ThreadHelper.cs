// namespace: System.Threading
// kind: class
// source: dump.cs lines 76903-76935

internal class ThreadHelper // TypeDefIndex: 816
{
	// Fields
	private Delegate _start; // 0x10
	private object _startArg; // 0x18
	private ExecutionContext _executionContext; // 0x20
	internal static ContextCallback _ccb; // 0x0

	// Methods

	// RVA: 0x19B8390 Offset: 0x19B8390 VA: 0x19B8390
	private static void .cctor() { }

	// RVA: 0x19B7B18 Offset: 0x19B7B18 VA: 0x19B7B18
	internal void .ctor(Delegate start) { }

	// RVA: 0x19B840C Offset: 0x19B840C VA: 0x19B840C
	internal void SetExecutionContextHelper(ExecutionContext ec) { }

	// RVA: 0x19B8414 Offset: 0x19B8414 VA: 0x19B8414
	private static void ThreadStart_Context(object state) { }

	// RVA: 0x19B8704 Offset: 0x19B8704 VA: 0x19B8704
	internal void ThreadStart(object obj) { }

	// RVA: 0x19B87FC Offset: 0x19B87FC VA: 0x19B87FC
	internal void ThreadStart() { }
}

// Namespace: System.Threading
[ComVisibleAttribute] // RVA: 0xD9072C Offset: 0xD9072C VA: 0xD9072C
[ClassInterfaceAttribute] // RVA: 0xD9072C Offset: 0xD9072C VA: 0xD9072C
[ComDefaultInterfaceAttribute] // RVA: 0xD9072C Offset: 0xD9072C VA: 0xD9072C
