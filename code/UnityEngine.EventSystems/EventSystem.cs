// namespace: UnityEngine.EventSystems
// kind: class
// source: dump.cs lines 304282-304408

public class EventSystem : UIBehaviour // TypeDefIndex: 4870
{
	// Fields
	private List<BaseInputModule> m_SystemInputModules; // 0x18
	private BaseInputModule m_CurrentInputModule; // 0x20
	private static List<EventSystem> m_EventSystems; // 0x0
	[SerializeField] // RVA: 0xDEBB0C Offset: 0xDEBB0C VA: 0xDEBB0C
	[FormerlySerializedAsAttribute] // RVA: 0xDEBB0C Offset: 0xDEBB0C VA: 0xDEBB0C
	private GameObject m_FirstSelected; // 0x28
	[SerializeField] // RVA: 0xDEBB58 Offset: 0xDEBB58 VA: 0xDEBB58
	private bool m_sendNavigationEvents; // 0x30
	[SerializeField] // RVA: 0xDEBB68 Offset: 0xDEBB68 VA: 0xDEBB68
	private int m_DragThreshold; // 0x34
	private GameObject m_CurrentSelected; // 0x38
	private bool m_HasFocus; // 0x40
	private bool m_SelectionGuard; // 0x41
	private BaseEventData m_DummyData; // 0x48
	private static readonly Comparison<RaycastResult> s_RaycastComparer; // 0x8

	// Properties
	public static EventSystem current { get; set; }
	public bool sendNavigationEvents { get; set; }
	public int pixelDragThreshold { get; set; }
	public BaseInputModule currentInputModule { get; }
	public GameObject firstSelectedGameObject { get; set; }
	public GameObject currentSelectedGameObject { get; }
	[ObsoleteAttribute] // RVA: 0xDED9A8 Offset: 0xDED9A8 VA: 0xDED9A8
	public GameObject lastSelectedGameObject { get; }
	public bool isFocused { get; }
	public bool alreadySelecting { get; }
	private BaseEventData baseEventDataCache { get; }

	// Methods

	// RVA: 0x1A5F14C Offset: 0x1A5F14C VA: 0x1A5F14C
	public static EventSystem get_current() { }

	// RVA: 0x1A5F20C Offset: 0x1A5F20C VA: 0x1A5F20C
	public static void set_current(EventSystem value) { }

	// RVA: 0x1A5F314 Offset: 0x1A5F314 VA: 0x1A5F314
	public bool get_sendNavigationEvents() { }

	// RVA: 0x1A5F31C Offset: 0x1A5F31C VA: 0x1A5F31C
	public void set_sendNavigationEvents(bool value) { }

	// RVA: 0x1A5F328 Offset: 0x1A5F328 VA: 0x1A5F328
	public int get_pixelDragThreshold() { }

	// RVA: 0x1A5F330 Offset: 0x1A5F330 VA: 0x1A5F330
	public void set_pixelDragThreshold(int value) { }

	// RVA: 0x1A5F338 Offset: 0x1A5F338 VA: 0x1A5F338
	public BaseInputModule get_currentInputModule() { }

	// RVA: 0x1A5F340 Offset: 0x1A5F340 VA: 0x1A5F340
	public GameObject get_firstSelectedGameObject() { }

	// RVA: 0x1A5F348 Offset: 0x1A5F348 VA: 0x1A5F348
	public void set_firstSelectedGameObject(GameObject value) { }

	// RVA: 0x1A5F350 Offset: 0x1A5F350 VA: 0x1A5F350
	public GameObject get_currentSelectedGameObject() { }

	// RVA: 0x1A5F358 Offset: 0x1A5F358 VA: 0x1A5F358
	public GameObject get_lastSelectedGameObject() { }

	// RVA: 0x1A5F360 Offset: 0x1A5F360 VA: 0x1A5F360
	public bool get_isFocused() { }

	// RVA: 0x1A5F368 Offset: 0x1A5F368 VA: 0x1A5F368
	protected void .ctor() { }

	// RVA: 0x1A5DE2C Offset: 0x1A5DE2C VA: 0x1A5DE2C
	public void UpdateModules() { }

	// RVA: 0x1A5F3EC Offset: 0x1A5F3EC VA: 0x1A5F3EC
	public bool get_alreadySelecting() { }

	// RVA: 0x1A5D8F0 Offset: 0x1A5D8F0 VA: 0x1A5D8F0
	public void SetSelectedGameObject(GameObject selected, BaseEventData pointer) { }

	// RVA: 0x1A5F3F4 Offset: 0x1A5F3F4 VA: 0x1A5F3F4
	private BaseEventData get_baseEventDataCache() { }

	// RVA: 0x1A5F464 Offset: 0x1A5F464 VA: 0x1A5F464
	public void SetSelectedGameObject(GameObject selected) { }

	// RVA: 0x1A5F494 Offset: 0x1A5F494 VA: 0x1A5F494
	private static int RaycastComparer(RaycastResult lhs, RaycastResult rhs) { }

	// RVA: 0x1A5F830 Offset: 0x1A5F830 VA: 0x1A5F830
	public void RaycastAll(PointerEventData eventData, List<RaycastResult> raycastResults) { }

	// RVA: 0x1A5F9EC Offset: 0x1A5F9EC VA: 0x1A5F9EC
	public bool IsPointerOverGameObject() { }

	// RVA: 0x1A5F9F4 Offset: 0x1A5F9F4 VA: 0x1A5F9F4
	public bool IsPointerOverGameObject(int pointerId) { }

	// RVA: 0x1A5FAA8 Offset: 0x1A5FAA8 VA: 0x1A5FAA8 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x1A5FB2C Offset: 0x1A5FB2C VA: 0x1A5FB2C Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x1A5FC04 Offset: 0x1A5FC04 VA: 0x1A5FC04
	private void TickModules() { }

	// RVA: 0x1A5FD08 Offset: 0x1A5FD08 VA: 0x1A5FD08 Slot: 17
	protected virtual void OnApplicationFocus(bool hasFocus) { }

	// RVA: 0x1A5FD14 Offset: 0x1A5FD14 VA: 0x1A5FD14 Slot: 18
	protected virtual void Update() { }

	// RVA: 0x1A5FFA8 Offset: 0x1A5FFA8 VA: 0x1A5FFA8
	private void ChangeEventModule(BaseInputModule module) { }

	// RVA: 0x1A600C0 Offset: 0x1A600C0 VA: 0x1A600C0 Slot: 3
	public override string ToString() { }

	// RVA: 0x1A601E4 Offset: 0x1A601E4 VA: 0x1A601E4
	private static void .cctor() { }
}

// Namespace: UnityEngine.EventSystems
[AddComponentMenu] // RVA: 0xDE9B24 Offset: 0xDE9B24 VA: 0xDE9B24
