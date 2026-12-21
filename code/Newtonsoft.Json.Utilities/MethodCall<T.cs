// namespace: Newtonsoft.Json.Utilities
// kind: class
// source: dump.cs lines 381145-381185

internal sealed class MethodCall<T, TResult> : MulticastDelegate // TypeDefIndex: 6844
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2057790 Offset: 0x2057790 VA: 0x2057790
	|-MethodCall<object, object>..ctor
	*/

	[NullableContextAttribute] // RVA: 0xE1B0A0 Offset: 0xE1B0A0 VA: 0xE1B0A0
	// RVA: -1 Offset: -1 Slot: 12
	public virtual TResult Invoke(T target, object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x20577A0 Offset: 0x20577A0 VA: 0x20577A0
	|-MethodCall<object, object>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(T target, object[] args, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2057B90 Offset: 0x2057B90 VA: 0x2057B90
	|-MethodCall<object, object>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual TResult EndInvoke(IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2057BC0 Offset: 0x2057BC0 VA: 0x2057BC0
	|-MethodCall<object, object>.EndInvoke
	*/
}

// Namespace: Newtonsoft.Json.Utilities
[NullableContextAttribute] // RVA: 0xE13A40 Offset: 0xE13A40 VA: 0xE13A40
[NullableAttribute] // RVA: 0xE13A40 Offset: 0xE13A40 VA: 0xE13A40
