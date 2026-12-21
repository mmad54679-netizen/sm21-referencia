// namespace: UnityEngine.EventSystems
// kind: class
// source: dump.cs lines 304409-304495

public class EventTrigger : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler, IScrollHandler, IUpdateSelectedHandler, ISelectHandler, IDeselectHandler, IMoveHandler, ISubmitHandler, ICancelHandler // TypeDefIndex: 4871
{
	// Fields
	[FormerlySerializedAsAttribute] // RVA: 0xDEBB78 Offset: 0xDEBB78 VA: 0xDEBB78
	[SerializeField] // RVA: 0xDEBB78 Offset: 0xDEBB78 VA: 0xDEBB78
	private List<EventTrigger.Entry> m_Delegates; // 0x18

	// Properties
	[EditorBrowsableAttribute] // RVA: 0xDED9E0 Offset: 0xDED9E0 VA: 0xDED9E0
	[ObsoleteAttribute] // RVA: 0xDED9E0 Offset: 0xDED9E0 VA: 0xDED9E0
	public List<EventTrigger.Entry> delegates { get; set; }
	public List<EventTrigger.Entry> triggers { get; set; }

	// Methods

	// RVA: 0x1A60298 Offset: 0x1A60298 VA: 0x1A60298
	public List<EventTrigger.Entry> get_delegates() { }

	// RVA: 0x1A60310 Offset: 0x1A60310 VA: 0x1A60310
	public void set_delegates(List<EventTrigger.Entry> value) { }

	// RVA: 0x1A60318 Offset: 0x1A60318 VA: 0x1A60318
	protected void .ctor() { }

	// RVA: 0x1A6029C Offset: 0x1A6029C VA: 0x1A6029C
	public List<EventTrigger.Entry> get_triggers() { }

	// RVA: 0x1A60320 Offset: 0x1A60320 VA: 0x1A60320
	public void set_triggers(List<EventTrigger.Entry> value) { }

	// RVA: 0x1A60328 Offset: 0x1A60328 VA: 0x1A60328
	private void Execute(EventTriggerType id, BaseEventData eventData) { }

	// RVA: 0x1A60410 Offset: 0x1A60410 VA: 0x1A60410 Slot: 21
	public virtual void OnPointerEnter(PointerEventData eventData) { }

	// RVA: 0x1A6041C Offset: 0x1A6041C VA: 0x1A6041C Slot: 22
	public virtual void OnPointerExit(PointerEventData eventData) { }

	// RVA: 0x1A60428 Offset: 0x1A60428 VA: 0x1A60428 Slot: 23
	public virtual void OnDrag(PointerEventData eventData) { }

	// RVA: 0x1A60434 Offset: 0x1A60434 VA: 0x1A60434 Slot: 24
	public virtual void OnDrop(PointerEventData eventData) { }

	// RVA: 0x1A60440 Offset: 0x1A60440 VA: 0x1A60440 Slot: 25
	public virtual void OnPointerDown(PointerEventData eventData) { }

	// RVA: 0x1A6044C Offset: 0x1A6044C VA: 0x1A6044C Slot: 26
	public virtual void OnPointerUp(PointerEventData eventData) { }

	// RVA: 0x1A60458 Offset: 0x1A60458 VA: 0x1A60458 Slot: 27
	public virtual void OnPointerClick(PointerEventData eventData) { }

	// RVA: 0x1A60464 Offset: 0x1A60464 VA: 0x1A60464 Slot: 28
	public virtual void OnSelect(BaseEventData eventData) { }

	// RVA: 0x1A60470 Offset: 0x1A60470 VA: 0x1A60470 Slot: 29
	public virtual void OnDeselect(BaseEventData eventData) { }

	// RVA: 0x1A6047C Offset: 0x1A6047C VA: 0x1A6047C Slot: 30
	public virtual void OnScroll(PointerEventData eventData) { }

	// RVA: 0x1A60488 Offset: 0x1A60488 VA: 0x1A60488 Slot: 31
	public virtual void OnMove(AxisEventData eventData) { }

	// RVA: 0x1A60494 Offset: 0x1A60494 VA: 0x1A60494 Slot: 32
	public virtual void OnUpdateSelected(BaseEventData eventData) { }

	// RVA: 0x1A604A0 Offset: 0x1A604A0 VA: 0x1A604A0 Slot: 33
	public virtual void OnInitializePotentialDrag(PointerEventData eventData) { }

	// RVA: 0x1A604AC Offset: 0x1A604AC VA: 0x1A604AC Slot: 34
	public virtual void OnBeginDrag(PointerEventData eventData) { }

	// RVA: 0x1A604B8 Offset: 0x1A604B8 VA: 0x1A604B8 Slot: 35
	public virtual void OnEndDrag(PointerEventData eventData) { }

	// RVA: 0x1A604C4 Offset: 0x1A604C4 VA: 0x1A604C4 Slot: 36
	public virtual void OnSubmit(BaseEventData eventData) { }

	// RVA: 0x1A604D0 Offset: 0x1A604D0 VA: 0x1A604D0 Slot: 37
	public virtual void OnCancel(BaseEventData eventData) { }
}

// Namespace: 
[Serializable]
