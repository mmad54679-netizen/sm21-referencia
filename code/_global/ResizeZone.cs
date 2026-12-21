// namespace: (global)
// kind: class
// source: dump.cs lines 441379-441409

public class ResizeZone : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler // TypeDefIndex: 8417
{
	// Fields
	[SerializeField] // RVA: 0xE3DAA0 Offset: 0xE3DAA0 VA: 0xE3DAA0
	private Window _mainWindow; // 0x18
	[SerializeField] // RVA: 0xE3DAB0 Offset: 0xE3DAB0 VA: 0xE3DAB0
	private Direction _borderDirection; // 0x20
	private Vector2 _mousepos; // 0x24
	private Direction _direction; // 0x2C
	private Vector2 _targetsize; // 0x30

	// Methods

	// RVA: 0x2BE1D4C Offset: 0x2BE1D4C VA: 0x2BE1D4C Slot: 7
	protected virtual void Awake() { }

	// RVA: 0x2BE1DE4 Offset: 0x2BE1DE4 VA: 0x2BE1DE4 Slot: 8
	public virtual void OnBeginDrag(PointerEventData eventData) { }

	// RVA: 0x2BE2264 Offset: 0x2BE2264 VA: 0x2BE2264 Slot: 9
	public virtual void OnDrag(PointerEventData eventData) { }

	// RVA: 0x2BE23CC Offset: 0x2BE23CC VA: 0x2BE23CC Slot: 10
	public virtual void OnEndDrag(PointerEventData eventData) { }

	// RVA: 0x2BE23D0 Offset: 0x2BE23D0 VA: 0x2BE23D0
	public void .ctor() { }
}

// Namespace: 
[FlagsAttribute] // RVA: 0xE37A6C Offset: 0xE37A6C VA: 0xE37A6C
