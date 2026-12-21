// namespace: UnityEngine.EventSystems
// kind: class
// source: dump.cs lines 305002-305063

public abstract class PointerInputModule : BaseInputModule // TypeDefIndex: 4880
{
	// Fields
	public const int kMouseLeftId = -1;
	public const int kMouseRightId = -2;
	public const int kMouseMiddleId = -3;
	public const int kFakeTouchesId = -4;
	protected Dictionary<int, PointerEventData> m_PointerData; // 0x48
	private readonly PointerInputModule.MouseState m_MouseState; // 0x50

	// Methods

	// RVA: 0x1A640FC Offset: 0x1A640FC VA: 0x1A640FC
	protected bool GetPointerData(int id, out PointerEventData data, bool create) { }

	// RVA: 0x1A641DC Offset: 0x1A641DC VA: 0x1A641DC
	protected void RemovePointerData(PointerEventData data) { }

	// RVA: 0x1A64248 Offset: 0x1A64248 VA: 0x1A64248
	protected PointerEventData GetTouchPointerEventData(Touch input, out bool pressed, out bool released) { }

	// RVA: 0x1A644EC Offset: 0x1A644EC VA: 0x1A644EC
	protected void CopyFromTo(PointerEventData from, PointerEventData to) { }

	// RVA: 0x1A64548 Offset: 0x1A64548 VA: 0x1A64548
	protected PointerEventData.FramePressState StateForMouseButton(int buttonId) { }

	// RVA: 0x1A645D0 Offset: 0x1A645D0 VA: 0x1A645D0 Slot: 26
	protected virtual PointerInputModule.MouseState GetMousePointerEventData() { }

	// RVA: 0x1A645E4 Offset: 0x1A645E4 VA: 0x1A645E4 Slot: 27
	protected virtual PointerInputModule.MouseState GetMousePointerEventData(int id) { }

	// RVA: 0x1A6494C Offset: 0x1A6494C VA: 0x1A6494C
	protected PointerEventData GetLastPointerEventData(int id) { }

	// RVA: 0x1A64978 Offset: 0x1A64978 VA: 0x1A64978
	private static bool ShouldStartDrag(Vector2 pressPos, Vector2 currentPos, float threshold, bool useDragThreshold) { }

	// RVA: 0x1A64A48 Offset: 0x1A64A48 VA: 0x1A64A48 Slot: 28
	protected virtual void ProcessMove(PointerEventData pointerEvent) { }

	// RVA: 0x1A64A88 Offset: 0x1A64A88 VA: 0x1A64A88 Slot: 29
	protected virtual void ProcessDrag(PointerEventData pointerEvent) { }

	// RVA: 0x1A64D5C Offset: 0x1A64D5C VA: 0x1A64D5C Slot: 20
	public override bool IsPointerOverGameObject(int pointerId) { }

	// RVA: 0x1A64E08 Offset: 0x1A64E08 VA: 0x1A64E08
	protected void ClearSelection() { }

	// RVA: 0x1A64F58 Offset: 0x1A64F58 VA: 0x1A64F58 Slot: 3
	public override string ToString() { }

	// RVA: 0x1A6513C Offset: 0x1A6513C VA: 0x1A6513C
	protected void DeselectIfSelectionChanged(GameObject currentOverGo, BaseEventData pointerEvent) { }

	// RVA: 0x1A65228 Offset: 0x1A65228 VA: 0x1A65228
	protected void .ctor() { }
}

// Namespace: 
