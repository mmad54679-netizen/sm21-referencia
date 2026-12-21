// namespace: UnityEngine.Events
// kind: class
// source: dump.cs lines 276379-276439

internal class CachedInvokableCall<T> : InvokableCall<T> // TypeDefIndex: 4062
{
	// Fields
	private readonly T m_Arg1; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Object target, MethodInfo theFunction, T argument) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x251B358 Offset: 0x251B358 VA: 0x251B358
	|-CachedInvokableCall<bool>..ctor
	|
	|-RVA: 0x251B3EC Offset: 0x251B3EC VA: 0x251B3EC
	|-CachedInvokableCall<int>..ctor
	|
	|-RVA: 0x251B47C Offset: 0x251B47C VA: 0x251B47C
	|-CachedInvokableCall<object>..ctor
	|-CachedInvokableCall<string>..ctor
	|
	|-RVA: 0x251B50C Offset: 0x251B50C VA: 0x251B50C
	|-CachedInvokableCall<float>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public override void Invoke(object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x251B39C Offset: 0x251B39C VA: 0x251B39C
	|-CachedInvokableCall<bool>.Invoke
	|
	|-RVA: 0x251B42C Offset: 0x251B42C VA: 0x251B42C
	|-CachedInvokableCall<int>.Invoke
	|
	|-RVA: 0x251B4BC Offset: 0x251B4BC VA: 0x251B4BC
	|-CachedInvokableCall<object>.Invoke
	|
	|-RVA: 0x251B554 Offset: 0x251B554 VA: 0x251B554
	|-CachedInvokableCall<float>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public override void Invoke(T arg0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x251B3C4 Offset: 0x251B3C4 VA: 0x251B3C4
	|-CachedInvokableCall<bool>.Invoke
	|
	|-RVA: 0x251B454 Offset: 0x251B454 VA: 0x251B454
	|-CachedInvokableCall<int>.Invoke
	|
	|-RVA: 0x251B4E4 Offset: 0x251B4E4 VA: 0x251B4E4
	|-CachedInvokableCall<object>.Invoke
	|
	|-RVA: 0x251B57C Offset: 0x251B57C VA: 0x251B57C
	|-CachedInvokableCall<float>.Invoke
	*/
}

// Namespace: UnityEngine.Events
