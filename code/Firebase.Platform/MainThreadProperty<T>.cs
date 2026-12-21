// namespace: Firebase.Platform
// kind: class
// source: dump.cs lines 319212-319260

internal class MainThreadProperty<T> // TypeDefIndex: 5285
{
	// Fields
	private Func<T> getPropertyDelegate; // 0x0
	private int lastGetPropertyTickCount; // 0x0
	private T cachedValue; // 0x0

	// Properties
	public T Value { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Func<T> getPropertyDelegate) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2048B54 Offset: 0x2048B54 VA: 0x2048B54
	|-MainThreadProperty<bool>..ctor
	|
	|-RVA: 0x2049070 Offset: 0x2049070 VA: 0x2049070
	|-MainThreadProperty<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public T get_Value() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2048B90 Offset: 0x2048B90 VA: 0x2048B90
	|-MainThreadProperty<bool>.get_Value
	|
	|-RVA: 0x20490AC Offset: 0x20490AC VA: 0x20490AC
	|-MainThreadProperty<object>.get_Value
	*/

	[CompilerGeneratedAttribute] // RVA: 0xDF8108 Offset: 0xDF8108 VA: 0xDF8108
	// RVA: -1 Offset: -1
	private T <get_Value>m__0() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x2048F2C Offset: 0x2048F2C VA: 0x2048F2C
	|-MainThreadProperty<bool>.<get_Value>m__0
	|
	|-RVA: 0x2049438 Offset: 0x2049438 VA: 0x2049438
	|-MainThreadProperty<object>.<get_Value>m__0
	*/
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDF7BD8 Offset: 0xDF7BD8 VA: 0xDF7BD8
