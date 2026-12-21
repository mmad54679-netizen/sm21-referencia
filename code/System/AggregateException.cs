// namespace: System
// kind: class
// source: dump.cs lines 36096-36152

public class AggregateException : Exception // TypeDefIndex: 127
{
	// Fields
	private ReadOnlyCollection<Exception> m_innerExceptions; // 0x88

	// Properties
	public ReadOnlyCollection<Exception> InnerExceptions { get; }

	// Methods

	// RVA: 0x1FEEC5C Offset: 0x1FEEC5C VA: 0x1FEEC5C
	public void .ctor() { }

	// RVA: 0x1FEED38 Offset: 0x1FEED38 VA: 0x1FEED38
	public void .ctor(IEnumerable<Exception> innerExceptions) { }

	// RVA: 0x1FEEE58 Offset: 0x1FEEE58 VA: 0x1FEEE58
	public void .ctor(Exception[] innerExceptions) { }

	// RVA: 0x1FEEDA4 Offset: 0x1FEEDA4 VA: 0x1FEEDA4
	public void .ctor(string message, IEnumerable<Exception> innerExceptions) { }

	// RVA: 0x1FEEEC4 Offset: 0x1FEEEC4 VA: 0x1FEEEC4
	public void .ctor(string message, Exception[] innerExceptions) { }

	// RVA: 0x1FEEEC8 Offset: 0x1FEEEC8 VA: 0x1FEEEC8
	private void .ctor(string message, IList<Exception> innerExceptions) { }

	// RVA: 0x1FEF270 Offset: 0x1FEF270 VA: 0x1FEF270
	internal void .ctor(IEnumerable<ExceptionDispatchInfo> innerExceptionInfos) { }

	// RVA: 0x1FEF2DC Offset: 0x1FEF2DC VA: 0x1FEF2DC
	internal void .ctor(string message, IEnumerable<ExceptionDispatchInfo> innerExceptionInfos) { }

	// RVA: 0x1FEF390 Offset: 0x1FEF390 VA: 0x1FEF390
	private void .ctor(string message, IList<ExceptionDispatchInfo> innerExceptionInfos) { }

	// RVA: 0x1FEF7BC Offset: 0x1FEF7BC VA: 0x1FEF7BC
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1FEF974 Offset: 0x1FEF974 VA: 0x1FEF974 Slot: 11
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1FEFAD4 Offset: 0x1FEFAD4 VA: 0x1FEFAD4 Slot: 7
	public override Exception GetBaseException() { }

	// RVA: 0x1FEFB90 Offset: 0x1FEFB90 VA: 0x1FEFB90
	public ReadOnlyCollection<Exception> get_InnerExceptions() { }

	// RVA: 0x1FEFB98 Offset: 0x1FEFB98 VA: 0x1FEFB98
	public AggregateException Flatten() { }

	// RVA: 0x1FEFE38 Offset: 0x1FEFE38 VA: 0x1FEFE38 Slot: 3
	public override string ToString() { }
}

// Namespace: System
