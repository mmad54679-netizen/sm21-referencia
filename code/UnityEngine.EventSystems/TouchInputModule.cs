// namespace: UnityEngine.EventSystems
// kind: class
// source: dump.cs lines 305304-305367

public class TouchInputModule : PointerInputModule // TypeDefIndex: 4886
{
	// Fields
	private Vector2 m_LastMousePosition; // 0x58
	private Vector2 m_MousePosition; // 0x60
	private PointerEventData m_InputPointerEvent; // 0x68
	[SerializeField] // RVA: 0xDEBC70 Offset: 0xDEBC70 VA: 0xDEBC70
	[FormerlySerializedAsAttribute] // RVA: 0xDEBC70 Offset: 0xDEBC70 VA: 0xDEBC70
	private bool m_ForceModuleActive; // 0x70

	// Properties
	[ObsoleteAttribute] // RVA: 0xDEDAA8 Offset: 0xDEDAA8 VA: 0xDEDAA8
	public bool allowActivationOnStandalone { get; set; }
	public bool forceModuleActive { get; set; }

	// Methods

	// RVA: 0x1A678AC Offset: 0x1A678AC VA: 0x1A678AC
	protected void .ctor() { }

	// RVA: 0x1A678B0 Offset: 0x1A678B0 VA: 0x1A678B0
	public bool get_allowActivationOnStandalone() { }

	// RVA: 0x1A678B8 Offset: 0x1A678B8 VA: 0x1A678B8
	public void set_allowActivationOnStandalone(bool value) { }

	// RVA: 0x1A678C4 Offset: 0x1A678C4 VA: 0x1A678C4
	public bool get_forceModuleActive() { }

	// RVA: 0x1A678CC Offset: 0x1A678CC VA: 0x1A678CC
	public void set_forceModuleActive(bool value) { }

	// RVA: 0x1A678D8 Offset: 0x1A678D8 VA: 0x1A678D8 Slot: 24
	public override void UpdateModule() { }

	// RVA: 0x1A67A3C Offset: 0x1A67A3C VA: 0x1A67A3C Slot: 25
	public override bool IsModuleSupported() { }

	// RVA: 0x1A67A78 Offset: 0x1A67A78 VA: 0x1A67A78 Slot: 21
	public override bool ShouldActivateModule() { }

	// RVA: 0x1A67BAC Offset: 0x1A67BAC VA: 0x1A67BAC
	private bool UseFakeInput() { }

	// RVA: 0x1A67BE0 Offset: 0x1A67BE0 VA: 0x1A67BE0 Slot: 17
	public override void Process() { }

	// RVA: 0x1A67C18 Offset: 0x1A67C18 VA: 0x1A67C18
	private void FakeTouches() { }

	// RVA: 0x1A67D60 Offset: 0x1A67D60 VA: 0x1A67D60
	private void ProcessTouchEvents() { }

	// RVA: 0x1A67EB4 Offset: 0x1A67EB4 VA: 0x1A67EB4
	protected void ProcessTouchPress(PointerEventData pointerEvent, bool pressed, bool released) { }

	// RVA: 0x1A68598 Offset: 0x1A68598 VA: 0x1A68598 Slot: 22
	public override void DeactivateModule() { }

	// RVA: 0x1A6859C Offset: 0x1A6859C VA: 0x1A6859C Slot: 3
	public override string ToString() { }
}

// Namespace: UnityEngine.EventSystems
