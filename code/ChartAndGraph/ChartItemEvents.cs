// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 576642-576706

internal class ChartItemEvents : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, InternalItemEvents // TypeDefIndex: 11647
{
	// Fields
	[TooltipAttribute] // RVA: 0xE49FC4 Offset: 0xE49FC4 VA: 0xE49FC4
	public ChartItemEvents.Event OnMouseHover; // 0x18
	[TooltipAttribute] // RVA: 0xE49FFC Offset: 0xE49FFC VA: 0xE49FFC
	public ChartItemEvents.Event OnMouseLeave; // 0x20
	[TooltipAttribute] // RVA: 0xE4A034 Offset: 0xE4A034 VA: 0xE4A034
	public ChartItemEvents.Event OnSelected; // 0x28
	private bool mMouseOver; // 0x30
	private bool mMouseDown; // 0x31
	private IInternalUse mParent; // 0x38
	private object mUserData; // 0x40

	// Properties
	private IInternalUse ChartAndGraph.InternalItemEvents.Parent { get; set; }
	private object ChartAndGraph.InternalItemEvents.UserData { get; set; }

	// Methods

	// RVA: 0x1D606E0 Offset: 0x1D606E0 VA: 0x1D606E0 Slot: 8
	private IInternalUse ChartAndGraph.InternalItemEvents.get_Parent() { }

	// RVA: 0x1D606E8 Offset: 0x1D606E8 VA: 0x1D606E8 Slot: 9
	private void ChartAndGraph.InternalItemEvents.set_Parent(IInternalUse value) { }

	// RVA: 0x1D606F0 Offset: 0x1D606F0 VA: 0x1D606F0 Slot: 10
	private object ChartAndGraph.InternalItemEvents.get_UserData() { }

	// RVA: 0x1D606F8 Offset: 0x1D606F8 VA: 0x1D606F8 Slot: 11
	private void ChartAndGraph.InternalItemEvents.set_UserData(object value) { }

	// RVA: 0x1D60700 Offset: 0x1D60700 VA: 0x1D60700
	private void Start() { }

	// RVA: 0x1D60704 Offset: 0x1D60704 VA: 0x1D60704
	private void OnMouseEnter() { }

	// RVA: 0x1D60808 Offset: 0x1D60808 VA: 0x1D60808
	private void OnMouseExit() { }

	// RVA: 0x1D60908 Offset: 0x1D60908 VA: 0x1D60908
	private void OnMouseDown() { }

	// RVA: 0x1D60A0C Offset: 0x1D60A0C VA: 0x1D60A0C
	private void OnMouseUp() { }

	// RVA: 0x1D60A14 Offset: 0x1D60A14 VA: 0x1D60A14 Slot: 4
	public void OnPointerEnter(PointerEventData eventData) { }

	// RVA: 0x1D60A18 Offset: 0x1D60A18 VA: 0x1D60A18 Slot: 5
	public void OnPointerExit(PointerEventData eventData) { }

	// RVA: 0x1D60A1C Offset: 0x1D60A1C VA: 0x1D60A1C Slot: 6
	public void OnPointerDown(PointerEventData eventData) { }

	// RVA: 0x1D60A20 Offset: 0x1D60A20 VA: 0x1D60A20 Slot: 7
	public void OnPointerUp(PointerEventData eventData) { }

	// RVA: 0x1D60A28 Offset: 0x1D60A28 VA: 0x1D60A28
	public void .ctor() { }
}

// Namespace: 
[Serializable]
