// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 249760-249816

internal sealed class IntSwitchInstruction<T> : Instruction // TypeDefIndex: 3334
{
	// Fields
	private readonly Dictionary<T, int> _cases; // 0x0

	// Properties
	public override string InstructionName { get; }
	public override int ConsumedStack { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(Dictionary<T, int> cases) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EC944 Offset: 0x22EC944 VA: 0x22EC944
	|-IntSwitchInstruction<int>..ctor
	|
	|-RVA: 0x22ECA88 Offset: 0x22ECA88 VA: 0x22ECA88
	|-IntSwitchInstruction<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public override string get_InstructionName() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EC978 Offset: 0x22EC978 VA: 0x22EC978
	|-IntSwitchInstruction<int>.get_InstructionName
	|
	|-RVA: 0x22ECABC Offset: 0x22ECABC VA: 0x22ECABC
	|-IntSwitchInstruction<object>.get_InstructionName
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public override int get_ConsumedStack() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EC9C0 Offset: 0x22EC9C0 VA: 0x22EC9C0
	|-IntSwitchInstruction<int>.get_ConsumedStack
	|
	|-RVA: 0x22ECB04 Offset: 0x22ECB04 VA: 0x22ECB04
	|-IntSwitchInstruction<object>.get_ConsumedStack
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public override int Run(InterpretedFrame frame) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x22EC9C8 Offset: 0x22EC9C8 VA: 0x22EC9C8
	|-IntSwitchInstruction<int>.Run
	|
	|-RVA: 0x22ECB0C Offset: 0x22ECB0C VA: 0x22ECB0C
	|-IntSwitchInstruction<object>.Run
	*/
}

// Namespace: System.Linq.Expressions.Interpreter
