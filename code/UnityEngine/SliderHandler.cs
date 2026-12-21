// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 289315-289416

internal struct SliderHandler // TypeDefIndex: 4513
{
	// Fields
	private readonly Rect position; // 0x0
	private readonly float currentValue; // 0x10
	private readonly float size; // 0x14
	private readonly float start; // 0x18
	private readonly float end; // 0x1C
	private readonly GUIStyle slider; // 0x20
	private readonly GUIStyle thumb; // 0x28
	private readonly GUIStyle thumbExtent; // 0x30
	private readonly bool horiz; // 0x38
	private readonly int id; // 0x3C

	// Methods

	// RVA: 0xF5DBD8 Offset: 0xF5DBD8 VA: 0xF5DBD8
	public void .ctor(Rect position, float currentValue, float size, float start, float end, GUIStyle slider, GUIStyle thumb, bool horiz, int id, GUIStyle thumbExtent) { }

	// RVA: 0xF5DC00 Offset: 0xF5DC00 VA: 0xF5DC00
	public float Handle() { }

	// RVA: 0xF5DC08 Offset: 0xF5DC08 VA: 0xF5DC08
	private float OnMouseDown() { }

	// RVA: 0xF5DC10 Offset: 0xF5DC10 VA: 0xF5DC10
	private float OnMouseDrag() { }

	// RVA: 0xF5DC18 Offset: 0xF5DC18 VA: 0xF5DC18
	private float OnMouseUp() { }

	// RVA: 0xF5DC20 Offset: 0xF5DC20 VA: 0xF5DC20
	private float OnRepaint() { }

	// RVA: 0xF5DC28 Offset: 0xF5DC28 VA: 0xF5DC28
	private EventType CurrentEventType() { }

	// RVA: 0xF5DC30 Offset: 0xF5DC30 VA: 0xF5DC30
	private int CurrentScrollTroughSide() { }

	// RVA: 0xF5DC38 Offset: 0xF5DC38 VA: 0xF5DC38
	private bool IsEmptySlider() { }

	// RVA: 0xF5DC48 Offset: 0xF5DC48 VA: 0xF5DC48
	private bool SupportsPageMovements() { }

	// RVA: 0xF5DC50 Offset: 0xF5DC50 VA: 0xF5DC50
	private float PageMovementValue() { }

	// RVA: 0xF5DC58 Offset: 0xF5DC58 VA: 0xF5DC58
	private float PageUpMovementBound() { }

	// RVA: 0xF5DC60 Offset: 0xF5DC60 VA: 0xF5DC60
	private Event CurrentEvent() { }

	// RVA: 0xF5DCB0 Offset: 0xF5DCB0 VA: 0xF5DCB0
	private float ValueForCurrentMousePosition() { }

	// RVA: 0xF5DCB8 Offset: 0xF5DCB8 VA: 0xF5DCB8
	private float Clamp(float value) { }

	// RVA: 0xF5DCC0 Offset: 0xF5DCC0 VA: 0xF5DCC0
	private Rect ThumbSelectionRect() { }

	// RVA: 0xF5DCC8 Offset: 0xF5DCC8 VA: 0xF5DCC8
	private void StartDraggingWithValue(float dragStartValue) { }

	// RVA: 0xF5DCD0 Offset: 0xF5DCD0 VA: 0xF5DCD0
	private SliderState SliderState() { }

	// RVA: 0xF5DCD8 Offset: 0xF5DCD8 VA: 0xF5DCD8
	private Rect ThumbExtRect() { }

	// RVA: 0xF5DCE0 Offset: 0xF5DCE0 VA: 0xF5DCE0
	private Rect ThumbRect() { }

	// RVA: 0xF5DCE8 Offset: 0xF5DCE8 VA: 0xF5DCE8
	private Rect VerticalThumbRect() { }

	// RVA: 0xF5DCF0 Offset: 0xF5DCF0 VA: 0xF5DCF0
	private Rect HorizontalThumbRect() { }

	// RVA: 0xF5DCF8 Offset: 0xF5DCF8 VA: 0xF5DCF8
	private float ClampedCurrentValue() { }

	// RVA: 0xF5DD04 Offset: 0xF5DD04 VA: 0xF5DD04
	private float MousePosition() { }

	// RVA: 0xF5DD0C Offset: 0xF5DD0C VA: 0xF5DD0C
	private float ValuesPerPixel() { }

	// RVA: 0xF5DD14 Offset: 0xF5DD14 VA: 0xF5DD14
	private float ThumbSize() { }

	// RVA: 0xF5DD1C Offset: 0xF5DD1C VA: 0xF5DD1C
	private float MaxValue() { }

	// RVA: 0xF5DD24 Offset: 0xF5DD24 VA: 0xF5DD24
	private float MinValue() { }
}

// Namespace: UnityEngine
