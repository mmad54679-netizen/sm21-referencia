using UnityEngine;

internal class MobileInput : MonoBehaviour
{
	private bool inputDetected;

	private Vector2 firstPressCoords;

	private Vector2 thisFramePos;

	private Vector2 lastFramePos;

	private Vector2 tempPressPosMouse;

	private Vector2 tempSwipeMouse;

	private float pressDistance;

	private float touchDeadzone;

	private int lockDirection;

	private const int CONST_NO_LOCK = 0;

	private const int CONST_LOCK_VERTICAL = 1;

	private const int CONST_LOCK_HORIZONTAL = 2;

	public RectTransform sliderRect;

	private Vector2 screenVelocity;

	private float friction;

	private float snapToX;

	private float currentX;

	private float currentY;

	private float percentageToNextScreen;

	private float t;

	private float swipeThreshold;

	private float snapTime;

	public int currentScreen;

	private bool beingMoved;

	public bool useTouch;

	private Touch touch;

	private UI ui;

	private void Start()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	public void Swipe()
	{
		throw null;
	}

	private void ScreenReleased()
	{
		throw null;
	}

	public void MoveToScreen(int screenVal)
	{
		throw null;
	}

	private void UpdateScreenPosition()
	{
		throw null;
	}

	public MobileInput()
	{
		throw null;
	}
}
