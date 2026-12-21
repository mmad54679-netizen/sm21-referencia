// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 249086-249132

internal abstract class CallInstruction : Instruction // TypeDefIndex: 3313
{
	// Properties
	public abstract int ArgumentCount { get; }
	public override string InstructionName { get; }
	public override int ConsumedStack { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 10
	public abstract int get_ArgumentCount();

	// RVA: 0x1D8AD34 Offset: 0x1D8AD34 VA: 0x1D8AD34 Slot: 9
	public override string get_InstructionName() { }

	// RVA: 0x1D8AD7C Offset: 0x1D8AD7C VA: 0x1D8AD7C
	public static CallInstruction Create(MethodInfo info) { }

	// RVA: 0x1D8ADF0 Offset: 0x1D8ADF0 VA: 0x1D8ADF0
	public static CallInstruction Create(MethodInfo info, ParameterInfo[] parameters) { }

	// RVA: 0x1D8AF60 Offset: 0x1D8AF60 VA: 0x1D8AF60
	private static CallInstruction GetArrayAccessor(MethodInfo info, int argumentCount) { }

	// RVA: 0x1D8B3BC Offset: 0x1D8B3BC VA: 0x1D8B3BC
	public static void ArrayItemSetter1(Array array, int index0, object value) { }

	// RVA: 0x1D8B3E0 Offset: 0x1D8B3E0 VA: 0x1D8B3E0
	public static void ArrayItemSetter2(Array array, int index0, int index1, object value) { }

	// RVA: 0x1D8B408 Offset: 0x1D8B408 VA: 0x1D8B408
	public static void ArrayItemSetter3(Array array, int index0, int index1, int index2, object value) { }

	// RVA: 0x1D8B434 Offset: 0x1D8B434 VA: 0x1D8B434 Slot: 4
	public override int get_ConsumedStack() { }

	// RVA: 0x1D8A8E0 Offset: 0x1D8A8E0 VA: 0x1D8A8E0
	protected static bool TryGetLightLambdaTarget(object instance, out LightLambda lightLambda) { }

	// RVA: 0x1D8A9E4 Offset: 0x1D8A9E4 VA: 0x1D8A9E4
	protected object InterpretLambdaInvoke(LightLambda targetLambda, object[] args) { }

	// RVA: 0x1D8B440 Offset: 0x1D8B440 VA: 0x1D8B440
	protected void .ctor() { }
}

// Namespace: System.Linq.Expressions.Interpreter
