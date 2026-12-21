// namespace: (global)
// kind: class
// source: dump.cs lines 327438-327501

internal sealed class Listeners.Action<TElem, T1, T2, T3, T4> : MulticastDelegate // TypeDefIndex: 5416
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2896B60 Offset: 0x2896B60 VA: 0x2896B60
	|-Listeners.Action<DataViewListener, DataViewListener, ListChangedEventArgs, bool, bool>..ctor
	|-Listeners.Action<object, object, object, bool, bool>..ctor
	|
	|-RVA: 0x289661C Offset: 0x289661C VA: 0x289661C
	|-Listeners.Action<DataViewListener, DataViewListener, ListChangedType, DataRow, bool>..ctor
	|-Listeners.Action<object, object, Int32Enum, object, bool>..ctor
	|
	|-RVA: 0x2897074 Offset: 0x2897074 VA: 0x2897074
	|-Listeners.Action<object, object, object, object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289662C Offset: 0x289662C VA: 0x289662C
	|-Listeners.Action<object, object, Int32Enum, object, bool>.Invoke
	|
	|-RVA: 0x2896B70 Offset: 0x2896B70 VA: 0x2896B70
	|-Listeners.Action<object, object, object, bool, bool>.Invoke
	|
	|-RVA: 0x2897084 Offset: 0x2897084 VA: 0x2897084
	|-Listeners.Action<object, object, object, object, object>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2896A90 Offset: 0x2896A90 VA: 0x2896A90
	|-Listeners.Action<object, object, Int32Enum, object, bool>.BeginInvoke
	|
	|-RVA: 0x2896FA8 Offset: 0x2896FA8 VA: 0x2896FA8
	|-Listeners.Action<object, object, object, bool, bool>.BeginInvoke
	|
	|-RVA: 0x28974BC Offset: 0x28974BC VA: 0x28974BC
	|-Listeners.Action<object, object, object, object, object>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2896B54 Offset: 0x2896B54 VA: 0x2896B54
	|-Listeners.Action<object, object, Int32Enum, object, bool>.EndInvoke
	|
	|-RVA: 0x2897068 Offset: 0x2897068 VA: 0x2897068
	|-Listeners.Action<object, object, object, bool, bool>.EndInvoke
	|
	|-RVA: 0x28974F0 Offset: 0x28974F0 VA: 0x28974F0
	|-Listeners.Action<object, object, object, object, object>.EndInvoke
	*/
}

// Namespace: 
