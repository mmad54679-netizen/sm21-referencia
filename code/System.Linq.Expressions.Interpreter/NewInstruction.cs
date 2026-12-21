// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 254379-254414

internal class NewInstruction : Instruction // TypeDefIndex: 3555
{
	// Fields
	protected readonly ConstructorInfo _constructor; // 0x10
	protected readonly int _argumentCount; // 0x18

	// Properties
	public override int ConsumedStack { get; }
	public override int ProducedStack { get; }
	public override string InstructionName { get; }

	// Methods

	// RVA: 0x2101930 Offset: 0x2101930 VA: 0x2101930
	public void .ctor(ConstructorInfo constructor, int argumentCount) { }

	// RVA: 0x210196C Offset: 0x210196C VA: 0x210196C Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x2101974 Offset: 0x2101974 VA: 0x2101974 Slot: 5
	public override int get_ProducedStack() { }

	// RVA: 0x210197C Offset: 0x210197C VA: 0x210197C Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x21019C4 Offset: 0x21019C4 VA: 0x21019C4 Slot: 8
	public override int Run(InterpretedFrame frame) { }

	// RVA: 0x2101B40 Offset: 0x2101B40 VA: 0x2101B40
	protected object[] GetArgs(InterpretedFrame frame, int first) { }

	// RVA: 0x2101CF4 Offset: 0x2101CF4 VA: 0x2101CF4 Slot: 3
	public override string ToString() { }
}

// Namespace: System.Linq.Expressions.Interpreter
