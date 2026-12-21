// namespace: (global)
// kind: class
// source: dump.cs lines 64927-64964

private sealed class MonoProperty.Getter<T, R> : MulticastDelegate // TypeDefIndex: 591
{
	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23D172C Offset: 0x23D172C VA: 0x23D172C
	|-MonoProperty.Getter<object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public virtual R Invoke(T _this) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23D173C Offset: 0x23D173C VA: 0x23D173C
	|-MonoProperty.Getter<object, object>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual IAsyncResult BeginInvoke(T _this, AsyncCallback callback, object object) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23D1AD8 Offset: 0x23D1AD8 VA: 0x23D1AD8
	|-MonoProperty.Getter<object, object>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual R EndInvoke(IAsyncResult result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23D1AFC Offset: 0x23D1AFC VA: 0x23D1AFC
	|-MonoProperty.Getter<object, object>.EndInvoke
	*/
}

// Namespace: 
