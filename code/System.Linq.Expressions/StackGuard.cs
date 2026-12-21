// namespace: System.Linq.Expressions
// kind: class
// source: dump.cs lines 247593-247626

internal sealed class StackGuard // TypeDefIndex: 3268
{
	// Fields
	private int _executionStackCount; // 0x10

	// Methods

	// RVA: 0x2111040 Offset: 0x2111040 VA: 0x2111040
	public bool TryEnterOnCurrentStack() { }

	// RVA: -1 Offset: -1
	public void RunOnEmptyStack<T1, T2>(Action<T1, T2> action, T1 arg1, T2 arg2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C510EC Offset: 0x1C510EC VA: 0x1C510EC
	|-StackGuard.RunOnEmptyStack<LightCompiler, Expression>
	|-StackGuard.RunOnEmptyStack<object, object>
	*/

	// RVA: -1 Offset: -1
	private R RunOnEmptyStackCore<R>(Func<object, R> action, object state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2536558 Offset: 0x2536558 VA: 0x2536558
	|-StackGuard.RunOnEmptyStackCore<object>
	*/

	// RVA: 0x21110D4 Offset: 0x21110D4 VA: 0x21110D4
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA5DA0 Offset: 0xDA5DA0 VA: 0xDA5DA0
[Serializable]
