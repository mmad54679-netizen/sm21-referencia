// namespace: (global)
// kind: class
// source: dump.cs lines 542212-542320

public class ScreenGroupHorizontal : MonoBehaviour // TypeDefIndex: 10705
{
	// Fields
	private bool timeReset; // 0x18
	private float t1; // 0x1C
	private float t2; // 0x20
	private float snapTimeX; // 0x24
	private float snapTimeY; // 0x28
	[HideInInspector] // RVA: 0xE48010 Offset: 0xE48010 VA: 0xE48010
	private bool isUltraThin; // 0x2C
	private float snapToX; // 0x30
	private float currentX; // 0x34
	private float snapToY; // 0x38
	private float snapToYMin; // 0x3C
	private float snapToYMax; // 0x40
	private float currentY; // 0x44
	[HideInInspector] // RVA: 0xE48020 Offset: 0xE48020 VA: 0xE48020
	public bool doNotUpdate; // 0x48
	[HideInInspector] // RVA: 0xE48030 Offset: 0xE48030 VA: 0xE48030
	public bool beingMoved; // 0x49
	[HideInInspector] // RVA: 0xE48040 Offset: 0xE48040 VA: 0xE48040
	public bool startedMoving; // 0x4A
	private bool verticallyInBounds; // 0x4B
	[HideInInspector] // RVA: 0xE48050 Offset: 0xE48050 VA: 0xE48050
	public Vector2 screenVelocity; // 0x4C
	[HideInInspector] // RVA: 0xE48060 Offset: 0xE48060 VA: 0xE48060
	public float friction; // 0x54
	[HideInInspector] // RVA: 0xE48070 Offset: 0xE48070 VA: 0xE48070
	public float screenVerticalVelocity; // 0x58
	[HideInInspector] // RVA: 0xE48080 Offset: 0xE48080 VA: 0xE48080
	private float verticalFriction; // 0x5C
	private float verticalVelocityLimit; // 0x60
	[HideInInspector] // RVA: 0xE48090 Offset: 0xE48090 VA: 0xE48090
	public bool detectOffscreenRelease; // 0x64
	private float swipeThreshold; // 0x68
	[HideInInspector] // RVA: 0xE480A0 Offset: 0xE480A0 VA: 0xE480A0
	public float percentageToNextScreen; // 0x6C
	private Transform cameraPos; // 0x70
	private bool screensNeedResetting; // 0x78
	private bool screensInitialised; // 0x79
	[HeaderAttribute] // RVA: 0xE480B0 Offset: 0xE480B0 VA: 0xE480B0
	[HeaderAttribute] // RVA: 0xE480B0 Offset: 0xE480B0 VA: 0xE480B0
	private int currentScreen; // 0x7C
	private RectTransform[] screens; // 0x80
	private float[] screenYOffsets; // 0x88
	private float intermediateX; // 0x90
	private float velocityWorkingX; // 0x94
	[HideInInspector] // RVA: 0xE48110 Offset: 0xE48110 VA: 0xE48110
	private RectTransform localRect; // 0x98
	public Constants.eScreenGroup screenGroup; // 0xA0
	public RectTransform[] scrollLimits; // 0xA8
	public float[] screenHeights; // 0xB0
	private float screenHeight; // 0xB8
	private bool usingFacilitiesCamera; // 0xBC
	private UI UIController; // 0xC0
	public float pow; // 0xC8

	// Properties
	public int CurrentScreen { get; }
	public RectTransform[] Screens { get; }
	public float CurrentScreenHeight { get; }

	// Methods

	// RVA: 0x105FC24 Offset: 0x105FC24 VA: 0x105FC24
	public int get_CurrentScreen() { }

	// RVA: 0x105FC2C Offset: 0x105FC2C VA: 0x105FC2C
	public RectTransform[] get_Screens() { }

	// RVA: 0x105FC34 Offset: 0x105FC34 VA: 0x105FC34
	public float get_CurrentScreenHeight() { }

	// RVA: 0x105FC3C Offset: 0x105FC3C VA: 0x105FC3C
	public void SetupScreens(int startingIndex) { }

	// RVA: 0x10600C0 Offset: 0x10600C0 VA: 0x10600C0
	private void Update() { }

	// RVA: 0x10600D8 Offset: 0x10600D8 VA: 0x10600D8
	private void UpdateScreenPosition() { }

	// RVA: 0x10609D8 Offset: 0x10609D8 VA: 0x10609D8
	public void MoveToScreen(int screenVal, bool snapTo = False) { }

	// RVA: 0x1060CB8 Offset: 0x1060CB8 VA: 0x1060CB8
	public void SlideScreenHorizontally(float movedX, float totalXOffset) { }

	// RVA: 0x1060F34 Offset: 0x1060F34 VA: 0x1060F34
	public void SlideScreenVertically(float movedY) { }

	// RVA: 0x106106C Offset: 0x106106C VA: 0x106106C
	public void ScreenReleased() { }

	// RVA: 0x1061270 Offset: 0x1061270 VA: 0x1061270
	public void ScreenReleasedVertical() { }

	// RVA: 0x1061300 Offset: 0x1061300 VA: 0x1061300
	public void RepositionAdjacentScreens() { }

	// RVA: 0x1060768 Offset: 0x1060768 VA: 0x1060768
	public void ResetScreenPositons() { }

	// RVA: 0x1061514 Offset: 0x1061514 VA: 0x1061514
	public void .ctor() { }
}

// Namespace: 
[RequireComponent] // RVA: 0xE38154 Offset: 0xE38154 VA: 0xE38154
