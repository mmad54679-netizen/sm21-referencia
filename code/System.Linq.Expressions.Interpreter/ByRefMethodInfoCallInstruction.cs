// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 249165-249185

internal class ByRefMethodInfoCallInstruction : MethodInfoCallInstruction // TypeDefIndex: 3315
{
	// Fields
	private readonly ByRefUpdater[] _byrefArgs; // 0x20

	// Properties
	public override int ProducedStack { get; }

	// Methods

	// RVA: 0x1D8A310 Offset: 0x1D8A310 VA: 0x1D8A310
	internal void .ctor(MethodInfo target, int argumentCount, ByRefUpdater[] byrefArgs) { }

	// RVA: 0x1D8A33C Offset: 0x1D8A33C VA: 0x1D8A33C Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x1D8A3F0 Offset: 0x1D8A3F0 VA: 0x1D8A3F0 Slot: 8
	public sealed override int Run(InterpretedFrame frame) { }
}

// Namespace: System.Linq.Expressions.Interpreter
