// namespace: (global)
// kind: class
// source: dump.cs lines 542321-542384

public class ScreenGroupInput : MonoBehaviour // TypeDefIndex: 10706
{
	// Fields
	public ScreenGroupHorizontal screenGroup; // 0x18
	public Vector2 firstPressPosMouse; // 0x20
	private Vector2 firstPressCoords; // 0x28
	public Vector2 thisFramePos; // 0x30
	private Vector2 lastFramePos; // 0x38
	private Vector2 tempPressPosMouse; // 0x40
	private Vector2 tempSwipeMouse; // 0x48
	private float thisFrameXOffset; // 0x50
	private float totalXOffset; // 0x54
	public float pressDistance; // 0x58
	public float touchDeadzone; // 0x5C
	public int lockDirection; // 0x60
	public const int CONST_NO_LOCK = 0;
	public const int CONST_LOCK_VERTICAL = 1;
	public const int CONST_LOCK_HORIZONTAL = 2;
	private bool runOnce; // 0x64
	private bool inputDetected; // 0x65
	public bool attemptTouch; // 0x66
	public bool useTouch; // 0x67
	private float screenWidthScale; // 0x68
	private float screenHeightScale; // 0x6C
	private bool canSwipe; // 0x70
	private bool horizontalSwipeEnabled; // 0x71
	private bool verticalSwipeEnabled; // 0x72
	private Touch touch; // 0x74
	private bool selectionNeedsReenabling; // 0xB8
	private bool uiNeedsReenabling; // 0xB9
	private GameObject uiElementClicked; // 0xC0
	private bool uiDisabled; // 0xC8
	private int guiBuffer; // 0xCC
	private bool disableEventSystem; // 0xD0
	private EventSystem eventsController; // 0xD8
	private bool hasHorizontalDeadZones; // 0xE0
	public List<Collider> horizontalSwipeDeadZones; // 0xE8
	private bool clickedHorizontalDeadzone; // 0xF0

	// Methods

	// RVA: 0x1060054 Offset: 0x1060054 VA: 0x1060054
	public void SetScreenGroup(ScreenGroupHorizontal screens) { }

	// RVA: 0x1061554 Offset: 0x1061554 VA: 0x1061554
	public void Swipe() { }

	// RVA: 0x1061E44 Offset: 0x1061E44 VA: 0x1061E44
	private void Update() { }

	// RVA: 0x10620BC Offset: 0x10620BC VA: 0x10620BC
	public void SetSwipeState(bool swipable) { }

	// RVA: 0x10620E8 Offset: 0x10620E8 VA: 0x10620E8
	public void SetHorizontalSwipeState(bool swipable) { }

	// RVA: 0x10620F4 Offset: 0x10620F4 VA: 0x10620F4
	public void SetVerticalSwipeState(bool swipable) { }

	// RVA: 0x1062100 Offset: 0x1062100 VA: 0x1062100
	public void .ctor() { }
}

// Namespace: 
