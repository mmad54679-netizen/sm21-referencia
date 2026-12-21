// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 252563-252598

internal sealed class TryCatchFinallyHandler // TypeDefIndex: 3476
{
	// Fields
	internal readonly int TryStartIndex; // 0x10
	internal readonly int TryEndIndex; // 0x14
	internal readonly int FinallyStartIndex; // 0x18
	internal readonly int FinallyEndIndex; // 0x1C
	internal readonly int GotoEndTargetIndex; // 0x20
	private readonly ExceptionHandler[] _handlers; // 0x28

	// Properties
	internal bool IsFinallyBlockExist { get; }
	internal bool IsCatchBlockExist { get; }

	// Methods

	// RVA: 0x210C3A8 Offset: 0x210C3A8 VA: 0x210C3A8
	internal bool get_IsFinallyBlockExist() { }

	// RVA: 0x210C3BC Offset: 0x210C3BC VA: 0x210C3BC
	internal bool get_IsCatchBlockExist() { }

	// RVA: 0x210C3CC Offset: 0x210C3CC VA: 0x210C3CC
	internal void .ctor(int tryStart, int tryEnd, int gotoEndTargetIndex, ExceptionHandler[] handlers) { }

	// RVA: 0x210C424 Offset: 0x210C424 VA: 0x210C424
	internal void .ctor(int tryStart, int tryEnd, int gotoEndLabelIndex, int finallyStart, int finallyEnd, ExceptionHandler[] handlers) { }

	// RVA: 0x210C488 Offset: 0x210C488 VA: 0x210C488
	internal bool HasHandler(InterpretedFrame frame, Exception exception, out ExceptionHandler handler, out object unwrappedException) { }

	// RVA: 0x210C5E4 Offset: 0x210C5E4 VA: 0x210C5E4
	private static bool FilterPasses(InterpretedFrame frame, ref object exception, ExceptionFilter filter) { }
}

// Namespace: System.Linq.Expressions.Interpreter
