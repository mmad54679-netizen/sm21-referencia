// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 311684-311742

internal class DebugActionState // TypeDefIndex: 5078
{
	// Fields
	private DebugActionState.DebugActionKeyType m_Type; // 0x10
	private string[] m_PressedButtons; // 0x18
	private string m_PressedAxis; // 0x20
	private KeyCode[] m_PressedKeys; // 0x28
	private bool[] m_TriggerPressedUp; // 0x30
	private float m_Timer; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xDF52FC Offset: 0xDF52FC VA: 0xDF52FC
	private bool <runningAction>k__BackingField; // 0x3C
	[CompilerGeneratedAttribute] // RVA: 0xDF530C Offset: 0xDF530C VA: 0xDF530C
	private float <actionState>k__BackingField; // 0x40

	// Properties
	internal bool runningAction { get; set; }
	internal float actionState { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDF5BEC Offset: 0xDF5BEC VA: 0xDF5BEC
	// RVA: 0x1BEC504 Offset: 0x1BEC504 VA: 0x1BEC504
	internal bool get_runningAction() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5BFC Offset: 0xDF5BFC VA: 0xDF5BFC
	// RVA: 0x1BEC50C Offset: 0x1BEC50C VA: 0x1BEC50C
	private void set_runningAction(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5C0C Offset: 0xDF5C0C VA: 0xDF5C0C
	// RVA: 0x1BEC518 Offset: 0x1BEC518 VA: 0x1BEC518
	internal float get_actionState() { }

	[CompilerGeneratedAttribute] // RVA: 0xDF5C1C Offset: 0xDF5C1C VA: 0xDF5C1C
	// RVA: 0x1BEC520 Offset: 0x1BEC520 VA: 0x1BEC520
	private void set_actionState(float value) { }

	// RVA: 0x1BEC528 Offset: 0x1BEC528 VA: 0x1BEC528
	private void Trigger(int triggerCount, float state) { }

	// RVA: 0x1BEC5E8 Offset: 0x1BEC5E8 VA: 0x1BEC5E8
	public void TriggerWithButton(string[] buttons, float state) { }

	// RVA: 0x1BEC66C Offset: 0x1BEC66C VA: 0x1BEC66C
	public void TriggerWithAxis(string axis, float state) { }

	// RVA: 0x1BEC684 Offset: 0x1BEC684 VA: 0x1BEC684
	public void TriggerWithKey(KeyCode[] keys, float state) { }

	// RVA: 0x1BEC70C Offset: 0x1BEC70C VA: 0x1BEC70C
	private void Reset() { }

	// RVA: 0x1BEC71C Offset: 0x1BEC71C VA: 0x1BEC71C
	public void Update(DebugActionDesc desc) { }

	// RVA: 0x1BEC904 Offset: 0x1BEC904 VA: 0x1BEC904
	public void .ctor() { }
}

// Namespace: 
