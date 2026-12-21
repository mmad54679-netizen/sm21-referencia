// namespace: System
// kind: class
// source: dump.cs lines 227808-227845

public sealed class Action<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11> : MulticastDelegate // TypeDefIndex: 3064
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25D3CE8 Offset: 0x25D3CE8 VA: 0x25D3CE8
	|-Action<object, object, object, object, object, object, object, object, object, object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25D3CF8 Offset: 0x25D3CF8 VA: 0x25D3CF8
	|-Action<object, object, object, object, object, object, object, object, object, object, object>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25D41B8 Offset: 0x25D41B8 VA: 0x25D41B8
	|-Action<object, object, object, object, object, object, object, object, object, object, object>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x25D4208 Offset: 0x25D4208 VA: 0x25D4208
	|-Action<object, object, object, object, object, object, object, object, object, object, object>.EndInvoke
	*/
}

// Namespace: System
