// namespace: UnityEngine.Events
// kind: class
// source: dump.cs lines 277244-277301

public abstract class UnityEvent<T0, T1, T2> : UnityEventBase // TypeDefIndex: 4075
{
	// Fields
	private object[] m_InvokeArray; // 0x0

	// Methods

	[RequiredByNativeCodeAttribute] // RVA: 0xDBA6D8 Offset: 0xDBA6D8 VA: 0xDBA6D8
	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2524EC4 Offset: 0x2524EC4 VA: 0x2524EC4
	|-UnityEvent<object, int, int>..ctor
	|-UnityEvent<string, int, int>..ctor
	|
	|-RVA: 0x2525390 Offset: 0x2525390 VA: 0x2525390
	|-UnityEvent<object, object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 6
	protected override MethodInfo FindMethod_Impl(string name, object targetObj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2524EE0 Offset: 0x2524EE0 VA: 0x2524EE0
	|-UnityEvent<object, int, int>.FindMethod_Impl
	|-UnityEvent<string, int, int>.FindMethod_Impl
	|
	|-RVA: 0x25253AC Offset: 0x25253AC VA: 0x25253AC
	|-UnityEvent<object, object, object>.FindMethod_Impl
	*/

	// RVA: -1 Offset: -1 Slot: 7
	internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2525064 Offset: 0x2525064 VA: 0x2525064
	|-UnityEvent<object, int, int>.GetDelegate
	|-UnityEvent<string, int, int>.GetDelegate
	|
	|-RVA: 0x2525530 Offset: 0x2525530 VA: 0x2525530
	|-UnityEvent<object, object, object>.GetDelegate
	*/

	// RVA: -1 Offset: -1
	public void Invoke(T0 arg0, T1 arg1, T2 arg2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25250D8 Offset: 0x25250D8 VA: 0x25250D8
	|-UnityEvent<object, int, int>.Invoke
	|-UnityEvent<string, int, int>.Invoke
	|
	|-RVA: 0x25255A4 Offset: 0x25255A4 VA: 0x25255A4
	|-UnityEvent<object, object, object>.Invoke
	*/
}

// Namespace: UnityEngine.Events
