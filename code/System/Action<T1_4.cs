// namespace: System
// kind: class
// source: dump.cs lines 40970-41007

public sealed class Action<T1, T2, T3, T4, T5> : MulticastDelegate // TypeDefIndex: 152
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23F8C50 Offset: 0x23F8C50 VA: 0x23F8C50
	|-Action<object, object, object, object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23F8C60 Offset: 0x23F8C60 VA: 0x23F8C60
	|-Action<object, object, object, object, object>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23F90CC Offset: 0x23F90CC VA: 0x23F90CC
	|-Action<object, object, object, object, object>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23F9100 Offset: 0x23F9100 VA: 0x23F9100
	|-Action<object, object, object, object, object>.EndInvoke
	*/
}

// Namespace: System
