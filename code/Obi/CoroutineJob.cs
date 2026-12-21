// namespace: Obi
// kind: class
// source: dump.cs lines 412566-412609

public class CoroutineJob // TypeDefIndex: 7634
{
	// Fields
	private object result; // 0x10
	private bool isDone; // 0x18
	private bool raisedException; // 0x19
	private bool stop; // 0x1A
	private Exception e; // 0x20
	public int asyncThreshold; // 0x28

	// Properties
	public object Result { get; }
	public bool IsDone { get; }
	public bool RaisedException { get; }

	// Methods

	// RVA: 0x1DFB0C4 Offset: 0x1DFB0C4 VA: 0x1DFB0C4
	public object get_Result() { }

	// RVA: 0x1DFB120 Offset: 0x1DFB120 VA: 0x1DFB120
	public bool get_IsDone() { }

	// RVA: 0x1DFB128 Offset: 0x1DFB128 VA: 0x1DFB128
	public bool get_RaisedException() { }

	// RVA: 0x1DFB130 Offset: 0x1DFB130 VA: 0x1DFB130
	private void Init() { }

	// RVA: 0x1DFB140 Offset: 0x1DFB140 VA: 0x1DFB140
	public static object RunSynchronously(IEnumerator coroutine) { }

	[IteratorStateMachineAttribute] // RVA: 0xE28C10 Offset: 0xE28C10 VA: 0xE28C10
	// RVA: 0x1DFB330 Offset: 0x1DFB330 VA: 0x1DFB330
	public IEnumerator Start(IEnumerator coroutine) { }

	// RVA: 0x1DFB3D8 Offset: 0x1DFB3D8 VA: 0x1DFB3D8
	public void Stop() { }

	// RVA: 0x1DFB3E4 Offset: 0x1DFB3E4 VA: 0x1DFB3E4
	public void .ctor() { }
}

// Namespace: 
