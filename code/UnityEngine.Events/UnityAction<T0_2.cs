// namespace: UnityEngine.Events
// kind: class
// source: dump.cs lines 277193-277243

public sealed class UnityAction<T0, T1, T2> : MulticastDelegate // TypeDefIndex: 4074
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2521668 Offset: 0x2521668 VA: 0x2521668
	|-UnityAction<object, int, int>..ctor
	|
	|-RVA: 0x2521B6C Offset: 0x2521B6C VA: 0x2521B6C
	|-UnityAction<object, object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual void Invoke(T0 arg0, T1 arg1, T2 arg2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2521678 Offset: 0x2521678 VA: 0x2521678
	|-UnityAction<object, int, int>.Invoke
	|
	|-RVA: 0x2521B7C Offset: 0x2521B7C VA: 0x2521B7C
	|-UnityAction<object, object, object>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(T0 arg0, T1 arg1, T2 arg2, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2521AAC Offset: 0x2521AAC VA: 0x2521AAC
	|-UnityAction<object, int, int>.BeginInvoke
	|
	|-RVA: 0x2521F8C Offset: 0x2521F8C VA: 0x2521F8C
	|-UnityAction<object, object, object>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2521B60 Offset: 0x2521B60 VA: 0x2521B60
	|-UnityAction<object, int, int>.EndInvoke
	|
	|-RVA: 0x2521FBC Offset: 0x2521FBC VA: 0x2521FBC
	|-UnityAction<object, object, object>.EndInvoke
	*/
}

// Namespace: UnityEngine.Events
[Serializable]
