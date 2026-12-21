// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 253139-253158

internal sealed class IndexMethodByRefUpdater : ByRefUpdater // TypeDefIndex: 3490
{
	// Fields
	private readonly MethodInfo _indexer; // 0x18
	private readonly Nullable<LocalDefinition> _obj; // 0x20
	private readonly LocalDefinition[] _args; // 0x38

	// Methods

	// RVA: 0x1D967A0 Offset: 0x1D967A0 VA: 0x1D967A0
	public void .ctor(Nullable<LocalDefinition> obj, LocalDefinition[] args, MethodInfo indexer, int argumentIndex) { }

	// RVA: 0x1D967FC Offset: 0x1D967FC VA: 0x1D967FC Slot: 4
	public override void Update(InterpretedFrame frame, object value) { }

	// RVA: 0x1D96A40 Offset: 0x1D96A40 VA: 0x1D96A40 Slot: 5
	public override void UndefineTemps(InstructionList instructions, LocalVariables locals) { }
}

// Namespace: System.Linq.Expressions.Interpreter
