// namespace: System.Linq.Expressions.Interpreter
// kind: class
// source: dump.cs lines 253186-253236

internal class LightLambda // TypeDefIndex: 3492
{
	// Fields
	private readonly IStrongBox[] _closure; // 0x10
	private readonly Interpreter _interpreter; // 0x18
	private static readonly CacheDict<Type, Func<LightLambda, Delegate>> _runCache; // 0x0
	private readonly LightDelegateCreator _delegateCreator; // 0x20

	// Methods

	// RVA: 0x1F71908 Offset: 0x1F71908 VA: 0x1F71908
	internal void RunVoid0() { }

	// RVA: 0x1F71828 Offset: 0x1F71828 VA: 0x1F71828
	internal void .ctor(LightDelegateCreator delegateCreator, IStrongBox[] closure) { }

	// RVA: 0x1F71A04 Offset: 0x1F71A04 VA: 0x1F71A04
	private static Func<LightLambda, Delegate> GetRunDelegateCtor(Type delegateType) { }

	// RVA: 0x1F71B6C Offset: 0x1F71B6C VA: 0x1F71B6C
	private static Func<LightLambda, Delegate> MakeRunDelegateCtor(Type delegateType) { }

	// RVA: 0x1F7236C Offset: 0x1F7236C VA: 0x1F7236C
	private Delegate CreateCustomDelegate(Type delegateType) { }

	// RVA: 0x1F71874 Offset: 0x1F71874 VA: 0x1F71874
	internal Delegate MakeDelegate(Type delegateType) { }

	// RVA: 0x1F71994 Offset: 0x1F71994 VA: 0x1F71994
	private InterpretedFrame MakeFrame() { }

	// RVA: -1 Offset: -1
	internal void RunVoidRef2<T0, T1>(ref T0 arg0, ref T1 arg1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C50E90 Offset: 0x1C50E90 VA: 0x1C50E90
	|-LightLambda.RunVoidRef2<object, object>
	*/

	// RVA: 0x1F72C14 Offset: 0x1F72C14 VA: 0x1F72C14
	public object Run(object[] arguments) { }

	// RVA: 0x1F72DAC Offset: 0x1F72DAC VA: 0x1F72DAC
	public object RunVoid(object[] arguments) { }

	// RVA: 0x1F72F44 Offset: 0x1F72F44 VA: 0x1F72F44
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA609C Offset: 0xDA609C VA: 0xDA609C
