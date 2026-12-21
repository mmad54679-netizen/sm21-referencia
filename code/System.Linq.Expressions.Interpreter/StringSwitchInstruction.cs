// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 249817-249842

internal sealed class StringSwitchInstruction : Instruction // TypeDefIndex: 3335
{
	// Fields
	private readonly Dictionary<string, int> _cases; // 0x10
	private readonly StrongBox<int> _nullCase; // 0x18

	// Properties
	public override string InstructionName { get; }
	public override int ConsumedStack { get; }

	// Methods

	// RVA: 0x2109F8C Offset: 0x2109F8C VA: 0x2109F8C
	internal void .ctor(Dictionary<string, int> cases, StrongBox<int> nullCase) { }

	// RVA: 0x2109FC4 Offset: 0x2109FC4 VA: 0x2109FC4 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x210A00C Offset: 0x210A00C VA: 0x210A00C Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x210A014 Offset: 0x210A014 VA: 0x210A014 Slot: 8
	public override int Run(InterpretedFrame frame) { }
}

// Namespace: System.Linq.Expressions.Interpreter
