using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ScreenGroupInput : MonoBehaviour
{
	public ScreenGroupHorizontal screenGroup;

	public Vector2 firstPressPosMouse;

	private Vector2 firstPressCoords;

	public Vector2 thisFramePos;

	private Vector2 lastFramePos;

	private Vector2 tempPressPosMouse;

	private Vector2 tempSwipeMouse;

	private float thisFrameXOffset;

	private float totalXOffset;

	public float pressDistance;

	public float touchDeadzone;

	public int lockDirection;

	public const int CONST_NO_LOCK = 0;

	public const int CONST_LOCK_VERTICAL = 1;

	public const int CONST_LOCK_HORIZONTAL = 2;

	private bool runOnce;

	private bool inputDetected;

	public bool attemptTouch;

	public bool useTouch;

	private float screenWidthScale;

	private float screenHeightScale;

	private bool canSwipe;

	private bool horizontalSwipeEnabled;

	private bool verticalSwipeEnabled;

	private Touch touch;

	private bool selectionNeedsReenabling;

	private bool uiNeedsReenabling;

	private GameObject uiElementClicked;

	private bool uiDisabled;

	private int guiBuffer;

	private bool disableEventSystem;

	private EventSystem eventsController;

	private bool hasHorizontalDeadZones;

	public List<Collider> horizontalSwipeDeadZones;

	private bool clickedHorizontalDeadzone;

	public void SetScreenGroup(ScreenGroupHorizontal screens)
	{
		throw null;
	}

	public void Swipe()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	public void SetSwipeState(bool swipable)
	{
		throw null;
	}

	public void SetHorizontalSwipeState(bool swipable)
	{
		throw null;
	}

	public void SetVerticalSwipeState(bool swipable)
	{
		throw null;
	}

	public ScreenGroupInput()
	{
		throw null;
	}
}
