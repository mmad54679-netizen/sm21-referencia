// namespace: CielaSpike
// kind: class
// source: dump.cs lines 571247-571320

public class Task : IEnumerator // TypeDefIndex: 11540
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE489B0 Offset: 0xE489B0 VA: 0xE489B0
	private object <Current>k__BackingField; // 0x10
	private readonly IEnumerator _innerRoutine; // 0x18
	private Task.RunningState _state; // 0x20
	private Task.RunningState _previousState; // 0x24
	private object _pendingCurrent; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE489C0 Offset: 0xE489C0 VA: 0xE489C0
	private Exception <Exception>k__BackingField; // 0x30

	// Properties
	public object Current { get; set; }
	public TaskState State { get; }
	public Exception Exception { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE64BD8 Offset: 0xE64BD8 VA: 0xE64BD8
	// RVA: 0x147A4E4 Offset: 0x147A4E4 VA: 0x147A4E4 Slot: 5
	public object get_Current() { }

	[CompilerGeneratedAttribute] // RVA: 0xE64BE8 Offset: 0xE64BE8 VA: 0xE64BE8
	// RVA: 0x147A4EC Offset: 0x147A4EC VA: 0x147A4EC
	private void set_Current(object value) { }

	// RVA: 0x147A4F4 Offset: 0x147A4F4 VA: 0x147A4F4 Slot: 4
	public bool MoveNext() { }

	// RVA: 0x147A688 Offset: 0x147A688 VA: 0x147A688 Slot: 6
	public void Reset() { }

	// RVA: 0x147A6F4 Offset: 0x147A6F4 VA: 0x147A6F4
	public TaskState get_State() { }

	[CompilerGeneratedAttribute] // RVA: 0xE64BF8 Offset: 0xE64BF8 VA: 0xE64BF8
	// RVA: 0x147A718 Offset: 0x147A718 VA: 0x147A718
	public Exception get_Exception() { }

	[CompilerGeneratedAttribute] // RVA: 0xE64C08 Offset: 0xE64C08 VA: 0xE64C08
	// RVA: 0x147A720 Offset: 0x147A720 VA: 0x147A720
	private void set_Exception(Exception value) { }

	// RVA: 0x147A728 Offset: 0x147A728 VA: 0x147A728
	public void .ctor(IEnumerator routine) { }

	// RVA: 0x147A758 Offset: 0x147A758 VA: 0x147A758
	public void Cancel() { }

	[IteratorStateMachineAttribute] // RVA: 0xE64C18 Offset: 0xE64C18 VA: 0xE64C18
	// RVA: 0x147A818 Offset: 0x147A818 VA: 0x147A818
	public IEnumerator Wait() { }

	// RVA: 0x147A784 Offset: 0x147A784 VA: 0x147A784
	private void GotoState(Task.RunningState state) { }

	// RVA: 0x147A8B4 Offset: 0x147A8B4 VA: 0x147A8B4
	private void SetPendingCurrentObject(object current) { }

	// RVA: 0x147A4F8 Offset: 0x147A4F8 VA: 0x147A4F8
	private bool OnMoveNext() { }

	// RVA: 0x147AA7C Offset: 0x147AA7C VA: 0x147AA7C
	private void MoveNextAsync() { }

	// RVA: 0x147AAF0 Offset: 0x147AAF0 VA: 0x147AAF0
	private void BackgroundRunner(object state) { }

	// RVA: 0x147A934 Offset: 0x147A934 VA: 0x147A934
	private void MoveNextUnity() { }
}

// Namespace: 
