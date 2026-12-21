// namespace: System.Threading
// kind: class
// source: dump.cs lines 76183-76220

public sealed class AsyncLocal<T> : IAsyncLocal // TypeDefIndex: 790
{
	// Fields
	private readonly Action<AsyncLocalValueChangedArgs<T>> m_valueChangedHandler; // 0x0

	// Properties
	public T Value { set; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Action<AsyncLocalValueChangedArgs<T>> valueChangedHandler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C5954 Offset: 0x24C5954 VA: 0x24C5954
	|-AsyncLocal<CultureInfo>..ctor
	|-AsyncLocal<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public void set_Value(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C5988 Offset: 0x24C5988 VA: 0x24C5988
	|-AsyncLocal<CultureInfo>.set_Value
	|-AsyncLocal<object>.set_Value
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private void System.Threading.IAsyncLocal.OnValueChanged(object previousValueObj, object currentValueObj, bool contextChanged) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x24C5A0C Offset: 0x24C5A0C VA: 0x24C5A0C
	|-AsyncLocal<object>.System.Threading.IAsyncLocal.OnValueChanged
	*/
}

// Namespace: System.Threading
