// namespace: (global)
// kind: class
// source: dump.cs lines 441921-441946

public class WindowHeader : UIBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler // TypeDefIndex: 8426
{
	// Fields
	[SerializeField] // RVA: 0xE3DCC0 Offset: 0xE3DCC0 VA: 0xE3DCC0
	private Window _mainWindow; // 0x18
	private Vector3 _mousepos; // 0x20

	// Methods

	// RVA: 0x158EE7C Offset: 0x158EE7C VA: 0x158EE7C Slot: 4
	protected override void Awake() { }

	// RVA: 0x158EFAC Offset: 0x158EFAC VA: 0x158EFAC Slot: 20
	public virtual void OnBeginDrag(PointerEventData eventData) { }

	// RVA: 0x158F044 Offset: 0x158F044 VA: 0x158F044 Slot: 21
	public virtual void OnEndDrag(PointerEventData eventData) { }

	// RVA: 0x158F048 Offset: 0x158F048 VA: 0x158F048 Slot: 22
	public virtual void OnDrag(PointerEventData eventData) { }

	// RVA: 0x158F19C Offset: 0x158F19C VA: 0x158F19C
	public void .ctor() { }
}

// Namespace: 
