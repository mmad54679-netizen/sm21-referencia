// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 255739-255770

internal sealed class TypeIsInstruction : Instruction // TypeDefIndex: 3638
{
	// Fields
	private readonly Type _type; // 0x10

	// Properties
	public override int ConsumedStack { get; }
	public override int ProducedStack { get; }
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x210CAD8 Offset: 0x210CAD8 VA: 0x210CAD8
	internal void .ctor(Type type) { }

	// RVA: 0x210CB04 Offset: 0x210CB04 VA: 0x210CB04 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x210CB0C Offset: 0x210CB0C VA: 0x210CB0C Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x210CB14 Offset: 0x210CB14 VA: 0x210CB14 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x210CB5C Offset: 0x210CB5C VA: 0x210CB5C Slot: 8
	public override int Run(InterpretedFrame frame) { }

	// RVA: 0x210CBC0 Offset: 0x210CBC0 VA: 0x210CBC0 Slot: 3
	public override string ToString() { }
}

// Namespace: System.Linq.Expressions.Interpreter
