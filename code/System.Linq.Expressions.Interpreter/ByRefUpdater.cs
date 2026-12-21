// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 253049-253066

internal abstract class ByRefUpdater // TypeDefIndex: 3485
{
	// Fields
	public readonly int ArgumentIndex; // 0x10

	// Methods

	// RVA: 0x1D88FA4 Offset: 0x1D88FA4 VA: 0x1D88FA4
	public void .ctor(int argumentIndex) { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract void Update(InterpretedFrame frame, object value);

	// RVA: 0x1D8AD30 Offset: 0x1D8AD30 VA: 0x1D8AD30 Slot: 5
	public virtual void UndefineTemps(InstructionList instructions, LocalVariables locals) { }
}

// Namespace: System.Linq.Expressions.Interpreter
