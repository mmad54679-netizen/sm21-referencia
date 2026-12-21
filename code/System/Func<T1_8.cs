// namespace: System
// kind: class
// source: dump.cs lines 228036-228073

public sealed class Func<T1, T2, T3, T4, T5, T6, T7, T8, T9, TResult> : MulticastDelegate // TypeDefIndex: 3070
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A4EE0 Offset: 0x28A4EE0 VA: 0x28A4EE0
	|-Func<object, object, object, object, object, object, object, object, object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual TResult Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A4EF0 Offset: 0x28A4EF0 VA: 0x28A4EF0
	|-Func<object, object, object, object, object, object, object, object, object, object>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A53BC Offset: 0x28A53BC VA: 0x28A53BC
	|-Func<object, object, object, object, object, object, object, object, object, object>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual TResult EndInvoke(IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28A5400 Offset: 0x28A5400 VA: 0x28A5400
	|-Func<object, object, object, object, object, object, object, object, object, object>.EndInvoke
	*/
}

// Namespace: System
