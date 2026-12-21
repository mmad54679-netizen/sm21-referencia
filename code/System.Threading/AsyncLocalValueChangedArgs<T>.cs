// namespace: System.Threading
// kind: struct
// source: dump.cs lines 76230-76294

public struct AsyncLocalValueChangedArgs<T> // TypeDefIndex: 792
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xD96C64 Offset: 0xD96C64 VA: 0xD96C64
	private T <PreviousValue>k__BackingField; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xD96C74 Offset: 0xD96C74 VA: 0xD96C74
	private T <CurrentValue>k__BackingField; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xD96C84 Offset: 0xD96C84 VA: 0xD96C84
	private bool <ThreadContextChanged>k__BackingField; // 0x0

	// Properties
	private T PreviousValue { set; }
	public T CurrentValue { get; set; }
	private bool ThreadContextChanged { set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xD99F2C Offset: 0xD99F2C VA: 0xD99F2C
	// RVA: -1 Offset: -1
	private void set_PreviousValue(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5B22C Offset: 0xF5B22C VA: 0xF5B22C
	|-AsyncLocalValueChangedArgs<object>.set_PreviousValue
	*/

	[CompilerGeneratedAttribute] // RVA: 0xD99F3C Offset: 0xD99F3C VA: 0xD99F3C
	// RVA: -1 Offset: -1
	public T get_CurrentValue() { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5B234 Offset: 0xF5B234 VA: 0xF5B234
	|-AsyncLocalValueChangedArgs<CultureInfo>.get_CurrentValue
	|-AsyncLocalValueChangedArgs<object>.get_CurrentValue
	*/

	[CompilerGeneratedAttribute] // RVA: 0xD99F4C Offset: 0xD99F4C VA: 0xD99F4C
	// RVA: -1 Offset: -1
	private void set_CurrentValue(T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5B23C Offset: 0xF5B23C VA: 0xF5B23C
	|-AsyncLocalValueChangedArgs<object>.set_CurrentValue
	*/

	[CompilerGeneratedAttribute] // RVA: 0xD99F5C Offset: 0xD99F5C VA: 0xD99F5C
	// RVA: -1 Offset: -1
	private void set_ThreadContextChanged(bool value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5B244 Offset: 0xF5B244 VA: 0xF5B244
	|-AsyncLocalValueChangedArgs<object>.set_ThreadContextChanged
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(T previousValue, T currentValue, bool contextChanged) { }
	/* GenericInstMethod :
	|
	|-RVA: 0xF5B250 Offset: 0xF5B250 VA: 0xF5B250
	|-AsyncLocalValueChangedArgs<object>..ctor
	*/
}

// Namespace: System.Threading
[ComVisibleAttribute] // RVA: 0xD905F8 Offset: 0xD905F8 VA: 0xD905F8
