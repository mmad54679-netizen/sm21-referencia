// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 249186-249209

internal abstract class OffsetInstruction : Instruction // TypeDefIndex: 3316
{
	// Fields
	protected int _offset; // 0x10

	// Properties
	public abstract Instruction[] Cache { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 10
	public abstract Instruction[] get_Cache();

	// RVA: 0x2106BBC Offset: 0x2106BBC VA: 0x2106BBC
	public Instruction Fixup(int offset) { }

	// RVA: 0x2106C5C Offset: 0x2106C5C VA: 0x2106C5C Slot: 3
	public override string ToString() { }

	// RVA: 0x2106D28 Offset: 0x2106D28 VA: 0x2106D28
	protected void .ctor() { }
}

// Namespace: System.Linq.Expressions.Interpreter
