// namespace: UnityEngine.EventSystems
// kind: class
// source: dump.cs lines 304920-305001

public abstract class BaseInputModule : UIBehaviour // TypeDefIndex: 4879
{
	// Fields
	protected List<RaycastResult> m_RaycastResultCache; // 0x18
	private AxisEventData m_AxisEventData; // 0x20
	private EventSystem m_EventSystem; // 0x28
	private BaseEventData m_BaseEventData; // 0x30
	protected BaseInput m_InputOverride; // 0x38
	private BaseInput m_DefaultInput; // 0x40

	// Properties
	public BaseInput input { get; }
	public BaseInput inputOverride { get; set; }
	protected EventSystem eventSystem { get; }

	// Methods

	// RVA: 0x1A5DB90 Offset: 0x1A5DB90 VA: 0x1A5DB90
	public BaseInput get_input() { }

	// RVA: 0x1A5DDB0 Offset: 0x1A5DDB0 VA: 0x1A5DDB0
	public BaseInput get_inputOverride() { }

	// RVA: 0x1A5DDB8 Offset: 0x1A5DDB8 VA: 0x1A5DDB8
	public void set_inputOverride(BaseInput value) { }

	// RVA: 0x1A5DDC0 Offset: 0x1A5DDC0 VA: 0x1A5DDC0
	protected EventSystem get_eventSystem() { }

	// RVA: 0x1A5DDC8 Offset: 0x1A5DDC8 VA: 0x1A5DDC8 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x1A5DF78 Offset: 0x1A5DF78 VA: 0x1A5DF78 Slot: 7
	protected override void OnDisable() { }

	// RVA: -1 Offset: -1 Slot: 17
	public abstract void Process();

	// RVA: 0x1A5DF94 Offset: 0x1A5DF94 VA: 0x1A5DF94
	protected static RaycastResult FindFirstRaycast(List<RaycastResult> candidates) { }

	// RVA: 0x1A5E0AC Offset: 0x1A5E0AC VA: 0x1A5E0AC
	protected static MoveDirection DetermineMoveDirection(float x, float y) { }

	// RVA: 0x1A5E0B8 Offset: 0x1A5E0B8 VA: 0x1A5E0B8
	protected static MoveDirection DetermineMoveDirection(float x, float y, float deadZone) { }

	// RVA: 0x1A5E1A4 Offset: 0x1A5E1A4 VA: 0x1A5E1A4
	protected static GameObject FindCommonRoot(GameObject g1, GameObject g2) { }

	// RVA: 0x1A5E34C Offset: 0x1A5E34C VA: 0x1A5E34C
	protected void HandlePointerExitAndEnter(PointerEventData currentPointerData, GameObject newEnterTarget) { }

	// RVA: 0x1A5E8F8 Offset: 0x1A5E8F8 VA: 0x1A5E8F8 Slot: 18
	protected virtual AxisEventData GetAxisEventData(float x, float y, float moveDeadZone) { }

	// RVA: 0x1A5E9F0 Offset: 0x1A5E9F0 VA: 0x1A5E9F0 Slot: 19
	protected virtual BaseEventData GetBaseEventData() { }

	// RVA: 0x1A5EA84 Offset: 0x1A5EA84 VA: 0x1A5EA84 Slot: 20
	public virtual bool IsPointerOverGameObject(int pointerId) { }

	// RVA: 0x1A5EA8C Offset: 0x1A5EA8C VA: 0x1A5EA8C Slot: 21
	public virtual bool ShouldActivateModule() { }

	// RVA: 0x1A5EADC Offset: 0x1A5EADC VA: 0x1A5EADC Slot: 22
	public virtual void DeactivateModule() { }

	// RVA: 0x1A5EAE0 Offset: 0x1A5EAE0 VA: 0x1A5EAE0 Slot: 23
	public virtual void ActivateModule() { }

	// RVA: 0x1A5EAE4 Offset: 0x1A5EAE4 VA: 0x1A5EAE4 Slot: 24
	public virtual void UpdateModule() { }

	// RVA: 0x1A5EAE8 Offset: 0x1A5EAE8 VA: 0x1A5EAE8 Slot: 25
	public virtual bool IsModuleSupported() { }

	// RVA: 0x1A5EAF0 Offset: 0x1A5EAF0 VA: 0x1A5EAF0
	protected void .ctor() { }
}

// Namespace: UnityEngine.EventSystems
