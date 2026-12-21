// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 249133-249164

internal class MethodInfoCallInstruction : CallInstruction // TypeDefIndex: 3314
{
	// Fields
	protected readonly MethodInfo _target; // 0x10
	protected readonly int _argumentCount; // 0x18

	// Properties
	public override int ArgumentCount { get; }
	public override int ProducedStack { get; }

	// Methods

	// RVA: 0x1F73DE4 Offset: 0x1F73DE4 VA: 0x1F73DE4 Slot: 10
	public override int get_ArgumentCount() { }

	// RVA: 0x1F73DEC Offset: 0x1F73DEC VA: 0x1F73DEC
	internal void .ctor(MethodInfo target, int argumentCount) { }

	// RVA: 0x1F73E28 Offset: 0x1F73E28 VA: 0x1F73E28 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x1F73EDC Offset: 0x1F73EDC VA: 0x1F73EDC Slot: 8
	public override int Run(InterpretedFrame frame) { }

	// RVA: 0x1F741E0 Offset: 0x1F741E0 VA: 0x1F741E0
	protected object[] GetArgs(InterpretedFrame frame, int first, int skip) { }

	// RVA: 0x1F7439C Offset: 0x1F7439C VA: 0x1F7439C Slot: 3
	public override string ToString() { }
}

// Namespace: System.Linq.Expressions.Interpreter
