using UnityEngine;

public class ScreenGroupHorizontal : MonoBehaviour
{
	private bool timeReset;

	private float t1;

	private float t2;

	private float snapTimeX;

	private float snapTimeY;

	private bool isUltraThin;

	private float snapToX;

	private float currentX;

	private float snapToY;

	private float snapToYMin;

	private float snapToYMax;

	private float currentY;

	public bool doNotUpdate;

	public bool beingMoved;

	public bool startedMoving;

	private bool verticallyInBounds;

	public Vector2 screenVelocity;

	public float friction;

	public float screenVerticalVelocity;

	private float verticalFriction;

	private float verticalVelocityLimit;

	public bool detectOffscreenRelease;

	private float swipeThreshold;

	public float percentageToNextScreen;

	private Transform cameraPos;

	private bool screensNeedResetting;

	private bool screensInitialised;

	private int currentScreen;

	private RectTransform[] screens;

	private float[] screenYOffsets;

	private float intermediateX;

	private float velocityWorkingX;

	private RectTransform localRect;

	public Constants.eScreenGroup screenGroup;

	public RectTransform[] scrollLimits;

	public float[] screenHeights;

	private float screenHeight;

	private bool usingFacilitiesCamera;

	private UI UIController;

	public float pow;

	public int CurrentScreen
	{
		get
		{
			throw null;
		}
	}

	public RectTransform[] Screens
	{
		get
		{
			throw null;
		}
	}

	public float CurrentScreenHeight
	{
		get
		{
			throw null;
		}
	}

	public void SetupScreens(int startingIndex)
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	private void UpdateScreenPosition()
	{
		throw null;
	}

	public void MoveToScreen(int screenVal, bool snapTo = false)
	{
		throw null;
	}

	public void SlideScreenHorizontally(float movedX, float totalXOffset)
	{
		throw null;
	}

	public void SlideScreenVertically(float movedY)
	{
		throw null;
	}

	public void ScreenReleased()
	{
		throw null;
	}

	public void ScreenReleasedVertical()
	{
		throw null;
	}

	public void RepositionAdjacentScreens()
	{
		throw null;
	}

	public void ResetScreenPositons()
	{
		throw null;
	}

	public ScreenGroupHorizontal()
	{
		throw null;
	}
}
