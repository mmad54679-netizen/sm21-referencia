// namespace: (global)
// kind: class
// source: dump.cs lines 541916-541971

internal class MobileInput : MonoBehaviour // TypeDefIndex: 10697
{
	// Fields
	private bool inputDetected; // 0x18
	private Vector2 firstPressCoords; // 0x1C
	private Vector2 thisFramePos; // 0x24
	private Vector2 lastFramePos; // 0x2C
	private Vector2 tempPressPosMouse; // 0x34
	private Vector2 tempSwipeMouse; // 0x3C
	private float pressDistance; // 0x44
	private float touchDeadzone; // 0x48
	private int lockDirection; // 0x4C
	private const int CONST_NO_LOCK = 0;
	private const int CONST_LOCK_VERTICAL = 1;
	private const int CONST_LOCK_HORIZONTAL = 2;
	public RectTransform sliderRect; // 0x50
	private Vector2 screenVelocity; // 0x58
	private float friction; // 0x60
	private float snapToX; // 0x64
	private float currentX; // 0x68
	private float currentY; // 0x6C
	private float percentageToNextScreen; // 0x70
	private float t; // 0x74
	private float swipeThreshold; // 0x78
	private float snapTime; // 0x7C
	public int currentScreen; // 0x80
	private bool beingMoved; // 0x84
	public bool useTouch; // 0x85
	private Touch touch; // 0x88
	private UI ui; // 0xD0

	// Methods

	// RVA: 0x114D308 Offset: 0x114D308 VA: 0x114D308
	private void Start() { }

	// RVA: 0x114D378 Offset: 0x114D378 VA: 0x114D378
	private void Update() { }

	// RVA: 0x114D37C Offset: 0x114D37C VA: 0x114D37C
	public void Swipe() { }

	// RVA: 0x114D754 Offset: 0x114D754 VA: 0x114D754
	private void ScreenReleased() { }

	// RVA: 0x114D980 Offset: 0x114D980 VA: 0x114D980
	public void MoveToScreen(int screenVal) { }

	// RVA: 0x114D874 Offset: 0x114D874 VA: 0x114D874
	private void UpdateScreenPosition() { }

	// RVA: 0x114D9D0 Offset: 0x114D9D0 VA: 0x114D9D0
	public void .ctor() { }
}

// Namespace: 
