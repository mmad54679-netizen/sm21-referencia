// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 255771-255802

internal sealed class TypeAsInstruction : Instruction // TypeDefIndex: 3639
{
	// Fields
	private readonly Type _type; // 0x10

	// Properties
	public override int ConsumedStack { get; }
	public override int ProducedStack { get; }
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x210C84C Offset: 0x210C84C VA: 0x210C84C
	internal void .ctor(Type type) { }

	// RVA: 0x210C878 Offset: 0x210C878 VA: 0x210C878 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x210C880 Offset: 0x210C880 VA: 0x210C880 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x210C888 Offset: 0x210C888 VA: 0x210C888 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x210C8D0 Offset: 0x210C8D0 VA: 0x210C8D0 Slot: 8
	public override int Run(InterpretedFrame frame) { }

	// RVA: 0x210C940 Offset: 0x210C940 VA: 0x210C940 Slot: 3
	public override string ToString() { }
}

// Namespace: System.Linq.Expressions.Interpreter
