// namespace: UnityEngine.Events
// kind: class
// source: dump.cs lines 276289-276343

internal class InvokableCall<T1, T2, T3> : BaseInvokableCall // TypeDefIndex: 4060
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDB3880 Offset: 0xDB3880 VA: 0xDB3880
	[DebuggerBrowsableAttribute] // RVA: 0xDB3880 Offset: 0xDB3880 VA: 0xDB3880
	private UnityAction<T1, T2, T3> Delegate; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object target, MethodInfo theFunction) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x251E06C Offset: 0x251E06C VA: 0x251E06C
	|-InvokableCall<object, int, int>..ctor
	|
	|-RVA: 0x251E4B4 Offset: 0x251E4B4 VA: 0x251E4B4
	|-InvokableCall<object, object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public override void Invoke(object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x251E174 Offset: 0x251E174 VA: 0x251E174
	|-InvokableCall<object, int, int>.Invoke
	|
	|-RVA: 0x251E5BC Offset: 0x251E5BC VA: 0x251E5BC
	|-InvokableCall<object, object, object>.Invoke
	*/

	// RVA: -1 Offset: -1
	public void Invoke(T1 args0, T2 args1, T3 args2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x251E3D0 Offset: 0x251E3D0 VA: 0x251E3D0
	|-InvokableCall<object, int, int>.Invoke
	|
	|-RVA: 0x251E81C Offset: 0x251E81C VA: 0x251E81C
	|-InvokableCall<object, object, object>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public override bool Find(object targetObj, MethodInfo method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x251E458 Offset: 0x251E458 VA: 0x251E458
	|-InvokableCall<object, int, int>.Find
	|
	|-RVA: 0x251E8A4 Offset: 0x251E8A4 VA: 0x251E8A4
	|-InvokableCall<object, object, object>.Find
	*/
}

// Namespace: UnityEngine.Events
