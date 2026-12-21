// namespace: UnityEngine.Events
// kind: class
// source: dump.cs lines 277131-277192

public abstract class UnityEvent<T0, T1> : UnityEventBase // TypeDefIndex: 4073
{
	// Fields
	private object[] m_InvokeArray; // 0x0

	// Methods

	[RequiredByNativeCodeAttribute] // RVA: 0xDBA6C8 Offset: 0xDBA6C8 VA: 0xDBA6C8
	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2524AD8 Offset: 0x2524AD8 VA: 0x2524AD8
	|-UnityEvent<ICinemachineCamera, ICinemachineCamera>..ctor
	|-UnityEvent<object, object>..ctor
	|
	|-RVA: 0x25246B4 Offset: 0x25246B4 VA: 0x25246B4
	|-UnityEvent<object, int>..ctor
	|-UnityEvent<string, int>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 6
	protected override MethodInfo FindMethod_Impl(string name, object targetObj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2524AF4 Offset: 0x2524AF4 VA: 0x2524AF4
	|-UnityEvent<ICinemachineCamera, ICinemachineCamera>.FindMethod_Impl
	|-UnityEvent<object, object>.FindMethod_Impl
	|
	|-RVA: 0x25246D0 Offset: 0x25246D0 VA: 0x25246D0
	|-UnityEvent<object, int>.FindMethod_Impl
	|-UnityEvent<string, int>.FindMethod_Impl
	*/

	// RVA: -1 Offset: -1 Slot: 7
	internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2524C38 Offset: 0x2524C38 VA: 0x2524C38
	|-UnityEvent<ICinemachineCamera, ICinemachineCamera>.GetDelegate
	|-UnityEvent<object, object>.GetDelegate
	|
	|-RVA: 0x2524814 Offset: 0x2524814 VA: 0x2524814
	|-UnityEvent<object, int>.GetDelegate
	|-UnityEvent<string, int>.GetDelegate
	*/

	// RVA: -1 Offset: -1
	public void Invoke(T0 arg0, T1 arg1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2524CAC Offset: 0x2524CAC VA: 0x2524CAC
	|-UnityEvent<ICinemachineCamera, ICinemachineCamera>.Invoke
	|-UnityEvent<object, object>.Invoke
	|
	|-RVA: 0x2524888 Offset: 0x2524888 VA: 0x2524888
	|-UnityEvent<object, int>.Invoke
	|-UnityEvent<string, int>.Invoke
	*/
}

// Namespace: UnityEngine.Events
