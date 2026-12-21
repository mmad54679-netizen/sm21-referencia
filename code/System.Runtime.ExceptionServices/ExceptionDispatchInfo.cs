// namespace: System.Runtime.ExceptionServices
// kind: class
// source: dump.cs lines 94636-94668

public sealed class ExceptionDispatchInfo // TypeDefIndex: 1306
{
	// Fields
	private Exception m_Exception; // 0x10
	private object m_stackTrace; // 0x18

	// Properties
	internal object BinaryStackTraceArray { get; }
	public Exception SourceException { get; }

	// Methods

	// RVA: 0x19F41F0 Offset: 0x19F41F0 VA: 0x19F41F0
	private void .ctor(Exception exception) { }

	// RVA: 0x19F431C Offset: 0x19F431C VA: 0x19F431C
	internal object get_BinaryStackTraceArray() { }

	// RVA: 0x19F2868 Offset: 0x19F2868 VA: 0x19F2868
	public static ExceptionDispatchInfo Capture(Exception source) { }

	// RVA: 0x19F4324 Offset: 0x19F4324 VA: 0x19F4324
	public Exception get_SourceException() { }

	// RVA: 0x19F2ADC Offset: 0x19F2ADC VA: 0x19F2ADC
	public void Throw() { }

	// RVA: 0x19F432C Offset: 0x19F432C VA: 0x19F432C
	public static void Throw(Exception source) { }
}

// Namespace: System.Runtime.ConstrainedExecution
[ComVisibleAttribute] // RVA: 0xD923D8 Offset: 0xD923D8 VA: 0xD923D8
