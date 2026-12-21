// namespace: UnityEngine.EventSystems
// kind: class
// source: dump.cs lines 305137-305292

public class StandaloneInputModule : PointerInputModule // TypeDefIndex: 4884
{
	// Fields
	private float m_PrevActionTime; // 0x58
	private Vector2 m_LastMoveVector; // 0x5C
	private int m_ConsecutiveMoveCount; // 0x64
	private Vector2 m_LastMousePosition; // 0x68
	private Vector2 m_MousePosition; // 0x70
	private GameObject m_CurrentFocusedGameObject; // 0x78
	private PointerEventData m_InputPointerEvent; // 0x80
	[SerializeField] // RVA: 0xDEBBC4 Offset: 0xDEBBC4 VA: 0xDEBBC4
	private string m_HorizontalAxis; // 0x88
	[SerializeField] // RVA: 0xDEBBD4 Offset: 0xDEBBD4 VA: 0xDEBBD4
	private string m_VerticalAxis; // 0x90
	[SerializeField] // RVA: 0xDEBBE4 Offset: 0xDEBBE4 VA: 0xDEBBE4
	private string m_SubmitButton; // 0x98
	[SerializeField] // RVA: 0xDEBBF4 Offset: 0xDEBBF4 VA: 0xDEBBF4
	private string m_CancelButton; // 0xA0
	[SerializeField] // RVA: 0xDEBC04 Offset: 0xDEBC04 VA: 0xDEBC04
	private float m_InputActionsPerSecond; // 0xA8
	[SerializeField] // RVA: 0xDEBC14 Offset: 0xDEBC14 VA: 0xDEBC14
	private float m_RepeatDelay; // 0xAC
	[SerializeField] // RVA: 0xDEBC24 Offset: 0xDEBC24 VA: 0xDEBC24
	[FormerlySerializedAsAttribute] // RVA: 0xDEBC24 Offset: 0xDEBC24 VA: 0xDEBC24
	private bool m_ForceModuleActive; // 0xB0

	// Properties
	[ObsoleteAttribute] // RVA: 0xDEDA34 Offset: 0xDEDA34 VA: 0xDEDA34
	public StandaloneInputModule.InputMode inputMode { get; }
	[ObsoleteAttribute] // RVA: 0xDEDA70 Offset: 0xDEDA70 VA: 0xDEDA70
	public bool allowActivationOnMobileDevice { get; set; }
	public bool forceModuleActive { get; set; }
	public float inputActionsPerSecond { get; set; }
	public float repeatDelay { get; set; }
	public string horizontalAxis { get; set; }
	public string verticalAxis { get; set; }
	public string submitButton { get; set; }
	public string cancelButton { get; set; }

	// Methods

	// RVA: 0x1A658A8 Offset: 0x1A658A8 VA: 0x1A658A8
	protected void .ctor() { }

	// RVA: 0x1A65938 Offset: 0x1A65938 VA: 0x1A65938
	public StandaloneInputModule.InputMode get_inputMode() { }

	// RVA: 0x1A65940 Offset: 0x1A65940 VA: 0x1A65940
	public bool get_allowActivationOnMobileDevice() { }

	// RVA: 0x1A65948 Offset: 0x1A65948 VA: 0x1A65948
	public void set_allowActivationOnMobileDevice(bool value) { }

	// RVA: 0x1A65954 Offset: 0x1A65954 VA: 0x1A65954
	public bool get_forceModuleActive() { }

	// RVA: 0x1A6595C Offset: 0x1A6595C VA: 0x1A6595C
	public void set_forceModuleActive(bool value) { }

	// RVA: 0x1A65968 Offset: 0x1A65968 VA: 0x1A65968
	public float get_inputActionsPerSecond() { }

	// RVA: 0x1A65970 Offset: 0x1A65970 VA: 0x1A65970
	public void set_inputActionsPerSecond(float value) { }

	// RVA: 0x1A65978 Offset: 0x1A65978 VA: 0x1A65978
	public float get_repeatDelay() { }

	// RVA: 0x1A65980 Offset: 0x1A65980 VA: 0x1A65980
	public void set_repeatDelay(float value) { }

	// RVA: 0x1A65988 Offset: 0x1A65988 VA: 0x1A65988
	public string get_horizontalAxis() { }

	// RVA: 0x1A65990 Offset: 0x1A65990 VA: 0x1A65990
	public void set_horizontalAxis(string value) { }

	// RVA: 0x1A65998 Offset: 0x1A65998 VA: 0x1A65998
	public string get_verticalAxis() { }

	// RVA: 0x1A659A0 Offset: 0x1A659A0 VA: 0x1A659A0
	public void set_verticalAxis(string value) { }

	// RVA: 0x1A659A8 Offset: 0x1A659A8 VA: 0x1A659A8
	public string get_submitButton() { }

	// RVA: 0x1A659B0 Offset: 0x1A659B0 VA: 0x1A659B0
	public void set_submitButton(string value) { }

	// RVA: 0x1A659B8 Offset: 0x1A659B8 VA: 0x1A659B8
	public string get_cancelButton() { }

	// RVA: 0x1A659C0 Offset: 0x1A659C0 VA: 0x1A659C0
	public void set_cancelButton(string value) { }

	// RVA: 0x1A659C8 Offset: 0x1A659C8 VA: 0x1A659C8
	private bool ShouldIgnoreEventsOnNoFocus() { }

	// RVA: 0x1A659EC Offset: 0x1A659EC VA: 0x1A659EC Slot: 24
	public override void UpdateModule() { }

	// RVA: 0x1A65AE0 Offset: 0x1A65AE0 VA: 0x1A65AE0
	private void ReleaseMouse(PointerEventData pointerEvent, GameObject currentOverGo) { }

	// RVA: 0x1A65E7C Offset: 0x1A65E7C VA: 0x1A65E7C Slot: 25
	public override bool IsModuleSupported() { }

	// RVA: 0x1A65EE8 Offset: 0x1A65EE8 VA: 0x1A65EE8 Slot: 21
	public override bool ShouldActivateModule() { }

	// RVA: 0x1A66118 Offset: 0x1A66118 VA: 0x1A66118 Slot: 23
	public override void ActivateModule() { }

	// RVA: 0x1A66248 Offset: 0x1A66248 VA: 0x1A66248 Slot: 22
	public override void DeactivateModule() { }

	// RVA: 0x1A6624C Offset: 0x1A6624C VA: 0x1A6624C Slot: 17
	public override void Process() { }

	// RVA: 0x1A66460 Offset: 0x1A66460 VA: 0x1A66460
	private bool ProcessTouchEvents() { }

	// RVA: 0x1A66AA0 Offset: 0x1A66AA0 VA: 0x1A66AA0
	protected void ProcessTouchPress(PointerEventData pointerEvent, bool pressed, bool released) { }

	// RVA: 0x1A6686C Offset: 0x1A6686C VA: 0x1A6686C
	protected bool SendSubmitEventToSelectedObject() { }

	// RVA: 0x1A67178 Offset: 0x1A67178 VA: 0x1A67178
	private Vector2 GetRawMoveVector() { }

	// RVA: 0x1A665D8 Offset: 0x1A665D8 VA: 0x1A665D8
	protected bool SendMoveEventToSelectedObject() { }

	// RVA: 0x1A665D0 Offset: 0x1A665D0 VA: 0x1A665D0
	protected void ProcessMouseEvent() { }

	[ObsoleteAttribute] // RVA: 0xDED5D4 Offset: 0xDED5D4 VA: 0xDED5D4
	// RVA: 0x1A67524 Offset: 0x1A67524 VA: 0x1A67524 Slot: 30
	protected virtual bool ForceAutoSelect() { }

	// RVA: 0x1A672B4 Offset: 0x1A672B4 VA: 0x1A672B4
	protected void ProcessMouseEvent(int id) { }

	// RVA: 0x1A6630C Offset: 0x1A6630C VA: 0x1A6630C
	protected bool SendUpdateEventToSelectedObject() { }

	// RVA: 0x1A6752C Offset: 0x1A6752C VA: 0x1A6752C
	protected void ProcessMousePress(PointerInputModule.MouseButtonEventData data) { }

	// RVA: 0x1A678A4 Offset: 0x1A678A4 VA: 0x1A678A4
	protected GameObject GetCurrentFocusedGameObject() { }
}

// Namespace: 
[ObsoleteAttribute] // RVA: 0xDE9E58 Offset: 0xDE9E58 VA: 0xDE9E58
