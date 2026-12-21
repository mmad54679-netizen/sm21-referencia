// namespace: (global)
// kind: class
// source: dump.cs lines 327502-327553

internal sealed class Listeners.Func<TElem, T1, TResult> : MulticastDelegate // TypeDefIndex: 5417
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28974FC Offset: 0x28974FC VA: 0x28974FC
	|-Listeners.Func<DataViewListener, DataViewListener, bool>..ctor
	|-Listeners.Func<object, object, bool>..ctor
	|
	|-RVA: 0x28978FC Offset: 0x28978FC VA: 0x28978FC
	|-Listeners.Func<object, object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual TResult Invoke(T1 arg1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x289750C Offset: 0x289750C VA: 0x289750C
	|-Listeners.Func<object, object, bool>.Invoke
	|
	|-RVA: 0x289790C Offset: 0x289790C VA: 0x289790C
	|-Listeners.Func<object, object, object>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(T1 arg1, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28978AC Offset: 0x28978AC VA: 0x28978AC
	|-Listeners.Func<object, object, bool>.BeginInvoke
	|
	|-RVA: 0x2897CA8 Offset: 0x2897CA8 VA: 0x2897CA8
	|-Listeners.Func<object, object, object>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual TResult EndInvoke(IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x28978D0 Offset: 0x28978D0 VA: 0x28978D0
	|-Listeners.Func<object, object, bool>.EndInvoke
	|
	|-RVA: 0x2897CCC Offset: 0x2897CCC VA: 0x2897CCC
	|-Listeners.Func<object, object, object>.EndInvoke
	*/
}

// Namespace: System.Data
[Serializable]
