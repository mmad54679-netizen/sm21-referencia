// namespace: System
// kind: class
// source: dump.cs lines 36178-36307

public class Lazy<T> // TypeDefIndex: 130
{
	// Fields
	private static readonly Func<T> ALREADY_INVOKED_SENTINEL; // 0x0
	private object m_boxed; // 0x0
	private Func<T> m_valueFactory; // 0x0
	private object m_threadSafeObj; // 0x0

	// Properties
	internal LazyThreadSafetyMode Mode { get; }
	public bool IsValueCreated { get; }
	[DebuggerBrowsableAttribute] // RVA: 0xD9C350 Offset: 0xD9C350 VA: 0xD9C350
	public T Value { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2361894 Offset: 0x2361894 VA: 0x2361894
	|-Lazy<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(Func<T> valueFactory) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23618BC Offset: 0x23618BC VA: 0x23618BC
	|-Lazy<RuntimeBinder>..ctor
	|-Lazy<object>..ctor
	|-Lazy<DebugManager>..ctor
	|-Lazy<VolumeManager>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(LazyThreadSafetyMode mode) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23618E4 Offset: 0x23618E4 VA: 0x23618E4
	|-Lazy<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(Func<T> valueFactory, LazyThreadSafetyMode mode) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x23619A8 Offset: 0x23619A8 VA: 0x23619A8
	|-Lazy<object>..ctor
	*/

	// RVA: -1 Offset: -1
	private static object GetObjectFromMode(LazyThreadSafetyMode mode) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2361AE0 Offset: 0x2361AE0 VA: 0x2361AE0
	|-Lazy<object>.GetObjectFromMode
	*/

	[OnSerializingAttribute] // RVA: 0xD972A0 Offset: 0xD972A0 VA: 0xD972A0
	// RVA: -1 Offset: -1
	private void OnSerializing(StreamingContext context) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2361BE8 Offset: 0x2361BE8 VA: 0x2361BE8
	|-Lazy<object>.OnSerializing
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2361C0C Offset: 0x2361C0C VA: 0x2361C0C
	|-Lazy<object>.ToString
	*/

	// RVA: -1 Offset: -1
	internal LazyThreadSafetyMode get_Mode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2361CC0 Offset: 0x2361CC0 VA: 0x2361CC0
	|-Lazy<object>.get_Mode
	*/

	// RVA: -1 Offset: -1
	public bool get_IsValueCreated() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2361D48 Offset: 0x2361D48 VA: 0x2361D48
	|-Lazy<object>.get_IsValueCreated
	*/

	// RVA: -1 Offset: -1
	public T get_Value() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2361DA0 Offset: 0x2361DA0 VA: 0x2361DA0
	|-Lazy<RuntimeBinder>.get_Value
	|-Lazy<DebugManager>.get_Value
	|-Lazy<VolumeManager>.get_Value
	|-Lazy<object>.get_Value
	*/

	// RVA: -1 Offset: -1
	private T LazyInitValue() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2361EDC Offset: 0x2361EDC VA: 0x2361EDC
	|-Lazy<object>.LazyInitValue
	*/

	// RVA: -1 Offset: -1
	private Lazy.Boxed<T> CreateValue() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2362304 Offset: 0x2362304 VA: 0x2362304
	|-Lazy<object>.CreateValue
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2362898 Offset: 0x2362898 VA: 0x2362898
	|-Lazy<object>..cctor
	*/
}

// Namespace: 
[Serializable]
