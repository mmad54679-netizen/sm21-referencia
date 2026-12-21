// namespace: System.Threading.Tasks
// kind: class
// source: dump.cs lines 78207-78239

internal static class AsyncCausalityTracer // TypeDefIndex: 856
{
	// Properties
	[FriendAccessAllowedAttribute] // RVA: 0xD9C8EC Offset: 0xD9C8EC VA: 0xD9C8EC
	internal static bool LoggingOn { get; }

	// Methods

	[FriendAccessAllowedAttribute] // RVA: 0xD9A4FC Offset: 0xD9A4FC VA: 0xD9A4FC
	// RVA: 0x19ABDA8 Offset: 0x19ABDA8 VA: 0x19ABDA8
	internal static bool get_LoggingOn() { }

	[FriendAccessAllowedAttribute] // RVA: 0xD9A50C Offset: 0xD9A50C VA: 0xD9A50C
	// RVA: 0x19ABDB0 Offset: 0x19ABDB0 VA: 0x19ABDB0
	internal static void TraceOperationCreation(CausalityTraceLevel traceLevel, int taskId, string operationName, ulong relatedContext) { }

	[FriendAccessAllowedAttribute] // RVA: 0xD9A51C Offset: 0xD9A51C VA: 0xD9A51C
	// RVA: 0x19ABDB4 Offset: 0x19ABDB4 VA: 0x19ABDB4
	internal static void TraceOperationCompletion(CausalityTraceLevel traceLevel, int taskId, AsyncCausalityStatus status) { }

	// RVA: 0x19ABDB8 Offset: 0x19ABDB8 VA: 0x19ABDB8
	internal static void TraceOperationRelation(CausalityTraceLevel traceLevel, int taskId, CausalityRelation relation) { }

	// RVA: 0x19ABDBC Offset: 0x19ABDBC VA: 0x19ABDBC
	internal static void TraceSynchronousWorkStart(CausalityTraceLevel traceLevel, int taskId, CausalitySynchronousWork work) { }

	// RVA: 0x19ABDC0 Offset: 0x19ABDC0 VA: 0x19ABDC0
	internal static void TraceSynchronousWorkCompletion(CausalityTraceLevel traceLevel, CausalitySynchronousWork work) { }
}

// Namespace: System.Threading.Tasks
[DebuggerTypeProxyAttribute] // RVA: 0xD90950 Offset: 0xD90950 VA: 0xD90950
[DebuggerDisplayAttribute] // RVA: 0xD90950 Offset: 0xD90950 VA: 0xD90950
