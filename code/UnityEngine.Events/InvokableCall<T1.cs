// namespace: UnityEngine.Events
// kind: class
// source: dump.cs lines 276234-276288

internal class InvokableCall<T1, T2> : BaseInvokableCall // TypeDefIndex: 4059
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDB3844 Offset: 0xDB3844 VA: 0xDB3844
	[DebuggerBrowsableAttribute] // RVA: 0xDB3844 Offset: 0xDB3844 VA: 0xDB3844
	private UnityAction<T1, T2> Delegate; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object target, MethodInfo theFunction) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x251D8EC Offset: 0x251D8EC VA: 0x251D8EC
	|-InvokableCall<object, int>..ctor
	|
	|-RVA: 0x251DCAC Offset: 0x251DCAC VA: 0x251DCAC
	|-InvokableCall<object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public override void Invoke(object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x251D9F4 Offset: 0x251D9F4 VA: 0x251D9F4
	|-InvokableCall<object, int>.Invoke
	|
	|-RVA: 0x251DDB4 Offset: 0x251DDB4 VA: 0x251DDB4
	|-InvokableCall<object, object>.Invoke
	*/

	// RVA: -1 Offset: -1
	public void Invoke(T1 args0, T2 args1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x251DBDC Offset: 0x251DBDC VA: 0x251DBDC
	|-InvokableCall<object, int>.Invoke
	|
	|-RVA: 0x251DF9C Offset: 0x251DF9C VA: 0x251DF9C
	|-InvokableCall<object, object>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public override bool Find(object targetObj, MethodInfo method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x251DC50 Offset: 0x251DC50 VA: 0x251DC50
	|-InvokableCall<object, int>.Find
	|
	|-RVA: 0x251E010 Offset: 0x251E010 VA: 0x251E010
	|-InvokableCall<object, object>.Find
	*/
}

// Namespace: UnityEngine.Events
