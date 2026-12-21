// namespace: UnityEngine.EventSystems
// kind: class
// source: dump.cs lines 303843-304092

public class PointerEventData : BaseEventData // TypeDefIndex: 4848
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDEB9DC Offset: 0xDEB9DC VA: 0xDEB9DC
	private GameObject <pointerEnter>k__BackingField; // 0x20
	private GameObject m_PointerPress; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xDEB9EC Offset: 0xDEB9EC VA: 0xDEB9EC
	private GameObject <lastPress>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xDEB9FC Offset: 0xDEB9FC VA: 0xDEB9FC
	private GameObject <rawPointerPress>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xDEBA0C Offset: 0xDEBA0C VA: 0xDEBA0C
	private GameObject <pointerDrag>k__BackingField; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xDEBA1C Offset: 0xDEBA1C VA: 0xDEBA1C
	private RaycastResult <pointerCurrentRaycast>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xDEBA2C Offset: 0xDEBA2C VA: 0xDEBA2C
	private RaycastResult <pointerPressRaycast>k__BackingField; // 0x90
	public List<GameObject> hovered; // 0xD8
	[CompilerGeneratedAttribute] // RVA: 0xDEBA3C Offset: 0xDEBA3C VA: 0xDEBA3C
	private bool <eligibleForClick>k__BackingField; // 0xE0
	[CompilerGeneratedAttribute] // RVA: 0xDEBA4C Offset: 0xDEBA4C VA: 0xDEBA4C
	private int <pointerId>k__BackingField; // 0xE4
	[CompilerGeneratedAttribute] // RVA: 0xDEBA5C Offset: 0xDEBA5C VA: 0xDEBA5C
	private Vector2 <position>k__BackingField; // 0xE8
	[CompilerGeneratedAttribute] // RVA: 0xDEBA6C Offset: 0xDEBA6C VA: 0xDEBA6C
	private Vector2 <delta>k__BackingField; // 0xF0
	[CompilerGeneratedAttribute] // RVA: 0xDEBA7C Offset: 0xDEBA7C VA: 0xDEBA7C
	private Vector2 <pressPosition>k__BackingField; // 0xF8
	[CompilerGeneratedAttribute] // RVA: 0xDEBA8C Offset: 0xDEBA8C VA: 0xDEBA8C
	private Vector3 <worldPosition>k__BackingField; // 0x100
	[CompilerGeneratedAttribute] // RVA: 0xDEBA9C Offset: 0xDEBA9C VA: 0xDEBA9C
	private Vector3 <worldNormal>k__BackingField; // 0x10C
	[CompilerGeneratedAttribute] // RVA: 0xDEBAAC Offset: 0xDEBAAC VA: 0xDEBAAC
	private float <clickTime>k__BackingField; // 0x118
	[CompilerGeneratedAttribute] // RVA: 0xDEBABC Offset: 0xDEBABC VA: 0xDEBABC
	private int <clickCount>k__BackingField; // 0x11C
	[CompilerGeneratedAttribute] // RVA: 0xDEBACC Offset: 0xDEBACC VA: 0xDEBACC
	private Vector2 <scrollDelta>k__BackingField; // 0x120
	[CompilerGeneratedAttribute] // RVA: 0xDEBADC Offset: 0xDEBADC VA: 0xDEBADC
	private bool <useDragThreshold>k__BackingField; // 0x128
	[CompilerGeneratedAttribute] // RVA: 0xDEBAEC Offset: 0xDEBAEC VA: 0xDEBAEC
	private bool <dragging>k__BackingField; // 0x129
	[CompilerGeneratedAttribute] // RVA: 0xDEBAFC Offset: 0xDEBAFC VA: 0xDEBAFC
	private PointerEventData.InputButton <button>k__BackingField; // 0x12C

	// Properties
	public GameObject pointerEnter { get; set; }
	public GameObject lastPress { get; set; }
	public GameObject rawPointerPress { get; set; }
	public GameObject pointerDrag { get; set; }
	public RaycastResult pointerCurrentRaycast { get; set; }
	public RaycastResult pointerPressRaycast { get; set; }
	public bool eligibleForClick { get; set; }
	public int pointerId { get; set; }
	public Vector2 position { get; set; }
	public Vector2 delta { get; set; }
	public Vector2 pressPosition { get; set; }
	[ObsoleteAttribute] // RVA: 0xDED938 Offset: 0xDED938 VA: 0xDED938
	public Vector3 worldPosition { get; set; }
	[ObsoleteAttribute] // RVA: 0xDED970 Offset: 0xDED970 VA: 0xDED970
	public Vector3 worldNormal { get; set; }
	public float clickTime { get; set; }
	public int clickCount { get; set; }
	public Vector2 scrollDelta { get; set; }
	public bool useDragThreshold { get; set; }
	public bool dragging { get; set; }
	public PointerEventData.InputButton button { get; set; }
	public Camera enterEventCamera { get; }
	public Camera pressEventCamera { get; }
	public GameObject pointerPress { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDED374 Offset: 0xDED374 VA: 0xDED374
	// RVA: 0x1A63310 Offset: 0x1A63310 VA: 0x1A63310
	public GameObject get_pointerEnter() { }

	[CompilerGeneratedAttribute] // RVA: 0xDED384 Offset: 0xDED384 VA: 0xDED384
	// RVA: 0x1A63318 Offset: 0x1A63318 VA: 0x1A63318
	public void set_pointerEnter(GameObject value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDED394 Offset: 0xDED394 VA: 0xDED394
	// RVA: 0x1A63320 Offset: 0x1A63320 VA: 0x1A63320
	public GameObject get_lastPress() { }

	[CompilerGeneratedAttribute] // RVA: 0xDED3A4 Offset: 0xDED3A4 VA: 0xDED3A4
	// RVA: 0x1A63328 Offset: 0x1A63328 VA: 0x1A63328
	private void set_lastPress(GameObject value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDED3B4 Offset: 0xDED3B4 VA: 0xDED3B4
	// RVA: 0x1A63330 Offset: 0x1A63330 VA: 0x1A63330
	public GameObject get_rawPointerPress() { }

	[CompilerGeneratedAttribute] // RVA: 0xDED3C4 Offset: 0xDED3C4 VA: 0xDED3C4
	// RVA: 0x1A63338 Offset: 0x1A63338 VA: 0x1A63338
	public void set_rawPointerPress(GameObject value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDED3D4 Offset: 0xDED3D4 VA: 0xDED3D4
	// RVA: 0x1A63340 Offset: 0x1A63340 VA: 0x1A63340
	public GameObject get_pointerDrag() { }

	[CompilerGeneratedAttribute] // RVA: 0xDED3E4 Offset: 0xDED3E4 VA: 0xDED3E4
	// RVA: 0x1A63348 Offset: 0x1A63348 VA: 0x1A63348
	public void set_pointerDrag(GameObject value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDED3F4 Offset: 0xDED3F4 VA: 0xDED3F4
	// RVA: 0x1A63350 Offset: 0x1A63350 VA: 0x1A63350
	public RaycastResult get_pointerCurrentRaycast() { }

	[CompilerGeneratedAttribute] // RVA: 0xDED404 Offset: 0xDED404 VA: 0xDED404
	// RVA: 0x1A63360 Offset: 0x1A63360 VA: 0x1A63360
	public void set_pointerCurrentRaycast(RaycastResult value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDED414 Offset: 0xDED414 VA: 0xDED414
	// RVA: 0x1A6337C Offset: 0x1A6337C VA: 0x1A6337C
	public RaycastResult get_pointerPressRaycast() { }

	[CompilerGeneratedAttribute] // RVA: 0xDED424 Offset: 0xDED424 VA: 0xDED424
	// RVA: 0x1A6338C Offset: 0x1A6338C VA: 0x1A6338C
	public void set_pointerPressRaycast(RaycastResult value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDED434 Offset: 0xDED434 VA: 0xDED434
	// RVA: 0x1A633A8 Offset: 0x1A633A8 VA: 0x1A633A8
	public bool get_eligibleForClick() { }

	[CompilerGeneratedAttribute] // RVA: 0xDED444 Offset: 0xDED444 VA: 0xDED444
	// RVA: 0x1A633B0 Offset: 0x1A633B0 VA: 0x1A633B0
	public void set_eligibleForClick(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDED454 Offset: 0xDED454 VA: 0xDED454
	// RVA: 0x1A633BC Offset: 0x1A633BC VA: 0x1A633BC
	public int get_pointerId() { }

	[CompilerGeneratedAttribute] // RVA: 0xDED464 Offset: 0xDED464 VA: 0xDED464
	// RVA: 0x1A633C4 Offset: 0x1A633C4 VA: 0x1A633C4
	public void set_pointerId(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDED474 Offset: 0xDED474 VA: 0xDED474
	// RVA: 0x1A633CC Offset: 0x1A633CC VA: 0x1A633CC
	public Vector2 get_position() { }

	[CompilerGeneratedAttribute] // RVA: 0xDED484 Offset: 0xDED484 VA: 0xDED484
	// RVA: 0x1A633D4 Offset: 0x1A633D4 VA: 0x1A633D4
	public void set_position(Vector2 value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDED494 Offset: 0xDED494 VA: 0xDED494
	// RVA: 0x1A633DC Offset: 0x1A633DC VA: 0x1A633DC
	public Vector2 get_delta() { }

	[CompilerGeneratedAttribute] // RVA: 0xDED4A4 Offset: 0xDED4A4 VA: 0xDED4A4
	// RVA: 0x1A633E4 Offset: 0x1A633E4 VA: 0x1A633E4
	public void set_delta(Vector2 value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDED4B4 Offset: 0xDED4B4 VA: 0xDED4B4
	// RVA: 0x1A633EC Offset: 0x1A633EC VA: 0x1A633EC
	public Vector2 get_pressPosition() { }

	[CompilerGeneratedAttribute] // RVA: 0xDED4C4 Offset: 0xDED4C4 VA: 0xDED4C4
	// RVA: 0x1A633F4 Offset: 0x1A633F4 VA: 0x1A633F4
	public void set_pressPosition(Vector2 value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDED4D4 Offset: 0xDED4D4 VA: 0xDED4D4
	// RVA: 0x1A633FC Offset: 0x1A633FC VA: 0x1A633FC
	public Vector3 get_worldPosition() { }

	[CompilerGeneratedAttribute] // RVA: 0xDED4E4 Offset: 0xDED4E4 VA: 0xDED4E4
	// RVA: 0x1A6340C Offset: 0x1A6340C VA: 0x1A6340C
	public void set_worldPosition(Vector3 value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDED4F4 Offset: 0xDED4F4 VA: 0xDED4F4
	// RVA: 0x1A6341C Offset: 0x1A6341C VA: 0x1A6341C
	public Vector3 get_worldNormal() { }

	[CompilerGeneratedAttribute] // RVA: 0xDED504 Offset: 0xDED504 VA: 0xDED504
	// RVA: 0x1A6342C Offset: 0x1A6342C VA: 0x1A6342C
	public void set_worldNormal(Vector3 value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDED514 Offset: 0xDED514 VA: 0xDED514
	// RVA: 0x1A6343C Offset: 0x1A6343C VA: 0x1A6343C
	public float get_clickTime() { }

	[CompilerGeneratedAttribute] // RVA: 0xDED524 Offset: 0xDED524 VA: 0xDED524
	// RVA: 0x1A63444 Offset: 0x1A63444 VA: 0x1A63444
	public void set_clickTime(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDED534 Offset: 0xDED534 VA: 0xDED534
	// RVA: 0x1A6344C Offset: 0x1A6344C VA: 0x1A6344C
	public int get_clickCount() { }

	[CompilerGeneratedAttribute] // RVA: 0xDED544 Offset: 0xDED544 VA: 0xDED544
	// RVA: 0x1A63454 Offset: 0x1A63454 VA: 0x1A63454
	public void set_clickCount(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDED554 Offset: 0xDED554 VA: 0xDED554
	// RVA: 0x1A6345C Offset: 0x1A6345C VA: 0x1A6345C
	public Vector2 get_scrollDelta() { }

	[CompilerGeneratedAttribute] // RVA: 0xDED564 Offset: 0xDED564 VA: 0xDED564
	// RVA: 0x1A63468 Offset: 0x1A63468 VA: 0x1A63468
	public void set_scrollDelta(Vector2 value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDED574 Offset: 0xDED574 VA: 0xDED574
	// RVA: 0x1A63474 Offset: 0x1A63474 VA: 0x1A63474
	public bool get_useDragThreshold() { }

	[CompilerGeneratedAttribute] // RVA: 0xDED584 Offset: 0xDED584 VA: 0xDED584
	// RVA: 0x1A6347C Offset: 0x1A6347C VA: 0x1A6347C
	public void set_useDragThreshold(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDED594 Offset: 0xDED594 VA: 0xDED594
	// RVA: 0x1A63488 Offset: 0x1A63488 VA: 0x1A63488
	public bool get_dragging() { }

	[CompilerGeneratedAttribute] // RVA: 0xDED5A4 Offset: 0xDED5A4 VA: 0xDED5A4
	// RVA: 0x1A63490 Offset: 0x1A63490 VA: 0x1A63490
	public void set_dragging(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDED5B4 Offset: 0xDED5B4 VA: 0xDED5B4
	// RVA: 0x1A6349C Offset: 0x1A6349C VA: 0x1A6349C
	public PointerEventData.InputButton get_button() { }

	[CompilerGeneratedAttribute] // RVA: 0xDED5C4 Offset: 0xDED5C4 VA: 0xDED5C4
	// RVA: 0x1A634A4 Offset: 0x1A634A4 VA: 0x1A634A4
	public void set_button(PointerEventData.InputButton value) { }

	// RVA: 0x1A634AC Offset: 0x1A634AC VA: 0x1A634AC
	public void .ctor(EventSystem eventSystem) { }

	// RVA: 0x1A635A0 Offset: 0x1A635A0 VA: 0x1A635A0
	public bool IsPointerMoving() { }

	// RVA: 0x1A635D4 Offset: 0x1A635D4 VA: 0x1A635D4
	public bool IsScrolling() { }

	// RVA: 0x1A63608 Offset: 0x1A63608 VA: 0x1A63608
	public Camera get_enterEventCamera() { }

	// RVA: 0x1A636A8 Offset: 0x1A636A8 VA: 0x1A636A8
	public Camera get_pressEventCamera() { }

	// RVA: 0x1A63748 Offset: 0x1A63748 VA: 0x1A63748
	public GameObject get_pointerPress() { }

	// RVA: 0x1A63750 Offset: 0x1A63750 VA: 0x1A63750
	public void set_pointerPress(GameObject value) { }

	// RVA: 0x1A637DC Offset: 0x1A637DC VA: 0x1A637DC Slot: 3
	public override string ToString() { }
}

// Namespace: 
