// namespace: (global)
// kind: struct
// source: dump.cs lines 76527-76570

internal struct ExecutionContext.Reader // TypeDefIndex: 800
{
	// Fields
	private ExecutionContext m_ec; // 0x0

	// Properties
	public bool IsNull { get; }
	public bool IsFlowSuppressed { get; }
	public SynchronizationContext SynchronizationContext { get; }
	public SynchronizationContext SynchronizationContextNoFlow { get; }
	public LogicalCallContext.Reader LogicalCallContext { get; }

	// Methods

	// RVA: 0xF4F4DC Offset: 0xF4F4DC VA: 0xF4F4DC
	public void .ctor(ExecutionContext ec) { }

	// RVA: 0xF4F4E4 Offset: 0xF4F4E4 VA: 0xF4F4E4
	public ExecutionContext DangerousGetRawExecutionContext() { }

	// RVA: 0xF4F4EC Offset: 0xF4F4EC VA: 0xF4F4EC
	public bool get_IsNull() { }

	// RVA: 0xF4F4FC Offset: 0xF4F4FC VA: 0xF4F4FC
	public bool IsDefaultFTContext(bool ignoreSyncCtx) { }

	// RVA: 0xF4F518 Offset: 0xF4F518 VA: 0xF4F518
	public bool get_IsFlowSuppressed() { }

	// RVA: 0xF4F534 Offset: 0xF4F534 VA: 0xF4F534
	public SynchronizationContext get_SynchronizationContext() { }

	// RVA: 0xF4F54C Offset: 0xF4F54C VA: 0xF4F54C
	public SynchronizationContext get_SynchronizationContextNoFlow() { }

	// RVA: 0xF4F564 Offset: 0xF4F564 VA: 0xF4F564
	public LogicalCallContext.Reader get_LogicalCallContext() { }

	// RVA: 0xF4F580 Offset: 0xF4F580 VA: 0xF4F580
	public bool HasSameLocalValues(ExecutionContext other) { }
}

// Namespace: 
[FlagsAttribute] // RVA: 0xD90648 Offset: 0xD90648 VA: 0xD90648
