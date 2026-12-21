// namespace: System
// kind: class
// source: dump.cs lines 41008-41059

public sealed class Action<T1, T2, T3, T4, T5, T6> : MulticastDelegate // TypeDefIndex: 153
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23F910C Offset: 0x23F910C VA: 0x23F910C
	|-Action<long, long, uint, Stream, ZipArchiveEntry, EventHandler>..ctor
	|-Action<long, long, uint, object, object, object>..ctor
	|
	|-RVA: 0x23F94FC Offset: 0x23F94FC VA: 0x23F94FC
	|-Action<object, object, object, object, object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23F911C Offset: 0x23F911C VA: 0x23F911C
	|-Action<long, long, uint, Stream, ZipArchiveEntry, EventHandler>.Invoke
	|-Action<long, long, uint, object, object, object>.Invoke
	|
	|-RVA: 0x23F950C Offset: 0x23F950C VA: 0x23F950C
	|-Action<object, object, object, object, object, object>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23F940C Offset: 0x23F940C VA: 0x23F940C
	|-Action<long, long, uint, object, object, object>.BeginInvoke
	|
	|-RVA: 0x23F99A8 Offset: 0x23F99A8 VA: 0x23F99A8
	|-Action<object, object, object, object, object, object>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23F94F0 Offset: 0x23F94F0 VA: 0x23F94F0
	|-Action<long, long, uint, object, object, object>.EndInvoke
	|
	|-RVA: 0x23F99E4 Offset: 0x23F99E4 VA: 0x23F99E4
	|-Action<object, object, object, object, object, object>.EndInvoke
	*/
}

// Namespace: System
