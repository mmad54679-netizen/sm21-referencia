// namespace: UnityEngine.EventSystems
// kind: class
// source: dump.cs lines 305511-305563

public class PhysicsRaycaster : BaseRaycaster // TypeDefIndex: 4892
{
	// Fields
	protected const int kNoEventMaskSet = -1;
	protected Camera m_EventCamera; // 0x20
	[SerializeField] // RVA: 0xDEBCBC Offset: 0xDEBCBC VA: 0xDEBCBC
	protected LayerMask m_EventMask; // 0x28
	[SerializeField] // RVA: 0xDEBCCC Offset: 0xDEBCCC VA: 0xDEBCCC
	protected int m_MaxRayIntersections; // 0x2C
	protected int m_LastMaxRayIntersections; // 0x30
	private RaycastHit[] m_Hits; // 0x38

	// Properties
	public override Camera eventCamera { get; }
	public virtual int depth { get; }
	public int finalEventMask { get; }
	public LayerMask eventMask { get; set; }
	public int maxRayIntersections { get; set; }

	// Methods

	// RVA: 0x1A6239C Offset: 0x1A6239C VA: 0x1A6239C
	protected void .ctor() { }

	// RVA: 0x1A62D24 Offset: 0x1A62D24 VA: 0x1A62D24 Slot: 18
	public override Camera get_eventCamera() { }

	// RVA: 0x1A62DCC Offset: 0x1A62DCC VA: 0x1A62DCC Slot: 22
	public virtual int get_depth() { }

	// RVA: 0x1A62C50 Offset: 0x1A62C50 VA: 0x1A62C50
	public int get_finalEventMask() { }

	// RVA: 0x1A62E8C Offset: 0x1A62E8C VA: 0x1A62E8C
	public LayerMask get_eventMask() { }

	// RVA: 0x1A62E94 Offset: 0x1A62E94 VA: 0x1A62E94
	public void set_eventMask(LayerMask value) { }

	// RVA: 0x1A62E9C Offset: 0x1A62E9C VA: 0x1A62E9C
	public int get_maxRayIntersections() { }

	// RVA: 0x1A62EA4 Offset: 0x1A62EA4 VA: 0x1A62EA4
	public void set_maxRayIntersections(int value) { }

	// RVA: 0x1A628F4 Offset: 0x1A628F4 VA: 0x1A628F4
	protected bool ComputeRayAndDistance(PointerEventData eventData, ref Ray ray, ref int eventDisplayIndex, ref float distanceToClipPlane) { }

	// RVA: 0x1A62EAC Offset: 0x1A62EAC VA: 0x1A62EAC Slot: 17
	public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList) { }
}

// Namespace: 
