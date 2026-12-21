// namespace: UnityEngine.EventSystems
// kind: class
// source: dump.cs lines 305439-305493

public abstract class BaseRaycaster : UIBehaviour // TypeDefIndex: 4890
{
	// Fields
	private BaseRaycaster m_RootRaycaster; // 0x18

	// Properties
	public abstract Camera eventCamera { get; }
	[ObsoleteAttribute] // RVA: 0xDEDAE0 Offset: 0xDEDAE0 VA: 0xDEDAE0
	public virtual int priority { get; }
	public virtual int sortOrderPriority { get; }
	public virtual int renderOrderPriority { get; }
	public BaseRaycaster rootRaycaster { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 17
	public abstract void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList);

	// RVA: -1 Offset: -1 Slot: 18
	public abstract Camera get_eventCamera();

	// RVA: 0x1A5EB60 Offset: 0x1A5EB60 VA: 0x1A5EB60 Slot: 19
	public virtual int get_priority() { }

	// RVA: 0x1A5EB68 Offset: 0x1A5EB68 VA: 0x1A5EB68 Slot: 20
	public virtual int get_sortOrderPriority() { }

	// RVA: 0x1A5EB70 Offset: 0x1A5EB70 VA: 0x1A5EB70 Slot: 21
	public virtual int get_renderOrderPriority() { }

	// RVA: 0x1A5EB78 Offset: 0x1A5EB78 VA: 0x1A5EB78
	public BaseRaycaster get_rootRaycaster() { }

	// RVA: 0x1A5EC3C Offset: 0x1A5EC3C VA: 0x1A5EC3C Slot: 3
	public override string ToString() { }

	// RVA: 0x1A5EEC4 Offset: 0x1A5EEC4 VA: 0x1A5EEC4 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x1A5EFF8 Offset: 0x1A5EFF8 VA: 0x1A5EFF8 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x1A5F12C Offset: 0x1A5F12C VA: 0x1A5F12C Slot: 15
	protected override void OnCanvasHierarchyChanged() { }

	// RVA: 0x1A5F138 Offset: 0x1A5F138 VA: 0x1A5F138 Slot: 12
	protected override void OnTransformParentChanged() { }

	// RVA: 0x1A5F144 Offset: 0x1A5F144 VA: 0x1A5F144
	protected void .ctor() { }
}

// Namespace: UnityEngine.EventSystems
[AddComponentMenu] // RVA: 0xDE9C58 Offset: 0xDE9C58 VA: 0xDE9C58
[RequireComponent] // RVA: 0xDE9C58 Offset: 0xDE9C58 VA: 0xDE9C58
