// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 252541-252562

internal sealed class ExceptionHandler // TypeDefIndex: 3475
{
	// Fields
	private readonly Type _exceptionType; // 0x10
	public readonly int LabelIndex; // 0x18
	public readonly int HandlerStartIndex; // 0x1C
	public readonly int HandlerEndIndex; // 0x20
	public readonly ExceptionFilter Filter; // 0x28

	// Methods

	// RVA: 0x1D91AEC Offset: 0x1D91AEC VA: 0x1D91AEC
	internal void .ctor(int labelIndex, int handlerStartIndex, int handlerEndIndex, Type exceptionType, ExceptionFilter filter) { }

	// RVA: 0x1D91B44 Offset: 0x1D91B44 VA: 0x1D91B44
	public bool Matches(Type exceptionType) { }

	// RVA: 0x1D91B68 Offset: 0x1D91B68 VA: 0x1D91B68 Slot: 3
	public override string ToString() { }
}

// Namespace: System.Linq.Expressions.Interpreter
