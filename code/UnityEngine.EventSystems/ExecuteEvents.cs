// namespace: UnityEngine.EventSystems
// kind: class
// source: dump.cs lines 304543-304776

public static class ExecuteEvents // TypeDefIndex: 4875
{
	// Fields
	private static readonly ExecuteEvents.EventFunction<IPointerEnterHandler> s_PointerEnterHandler; // 0x0
	private static readonly ExecuteEvents.EventFunction<IPointerExitHandler> s_PointerExitHandler; // 0x8
	private static readonly ExecuteEvents.EventFunction<IPointerDownHandler> s_PointerDownHandler; // 0x10
	private static readonly ExecuteEvents.EventFunction<IPointerUpHandler> s_PointerUpHandler; // 0x18
	private static readonly ExecuteEvents.EventFunction<IPointerClickHandler> s_PointerClickHandler; // 0x20
	private static readonly ExecuteEvents.EventFunction<IInitializePotentialDragHandler> s_InitializePotentialDragHandler; // 0x28
	private static readonly ExecuteEvents.EventFunction<IBeginDragHandler> s_BeginDragHandler; // 0x30
	private static readonly ExecuteEvents.EventFunction<IDragHandler> s_DragHandler; // 0x38
	private static readonly ExecuteEvents.EventFunction<IEndDragHandler> s_EndDragHandler; // 0x40
	private static readonly ExecuteEvents.EventFunction<IDropHandler> s_DropHandler; // 0x48
	private static readonly ExecuteEvents.EventFunction<IScrollHandler> s_ScrollHandler; // 0x50
	private static readonly ExecuteEvents.EventFunction<IUpdateSelectedHandler> s_UpdateSelectedHandler; // 0x58
	private static readonly ExecuteEvents.EventFunction<ISelectHandler> s_SelectHandler; // 0x60
	private static readonly ExecuteEvents.EventFunction<IDeselectHandler> s_DeselectHandler; // 0x68
	private static readonly ExecuteEvents.EventFunction<IMoveHandler> s_MoveHandler; // 0x70
	private static readonly ExecuteEvents.EventFunction<ISubmitHandler> s_SubmitHandler; // 0x78
	private static readonly ExecuteEvents.EventFunction<ICancelHandler> s_CancelHandler; // 0x80
	private static readonly ObjectPool<List<IEventSystemHandler>> s_HandlerListPool; // 0x88
	private static readonly List<Transform> s_InternalTransformList; // 0x90

	// Properties
	public static ExecuteEvents.EventFunction<IPointerEnterHandler> pointerEnterHandler { get; }
	public static ExecuteEvents.EventFunction<IPointerExitHandler> pointerExitHandler { get; }
	public static ExecuteEvents.EventFunction<IPointerDownHandler> pointerDownHandler { get; }
	public static ExecuteEvents.EventFunction<IPointerUpHandler> pointerUpHandler { get; }
	public static ExecuteEvents.EventFunction<IPointerClickHandler> pointerClickHandler { get; }
	public static ExecuteEvents.EventFunction<IInitializePotentialDragHandler> initializePotentialDrag { get; }
	public static ExecuteEvents.EventFunction<IBeginDragHandler> beginDragHandler { get; }
	public static ExecuteEvents.EventFunction<IDragHandler> dragHandler { get; }
	public static ExecuteEvents.EventFunction<IEndDragHandler> endDragHandler { get; }
	public static ExecuteEvents.EventFunction<IDropHandler> dropHandler { get; }
	public static ExecuteEvents.EventFunction<IScrollHandler> scrollHandler { get; }
	public static ExecuteEvents.EventFunction<IUpdateSelectedHandler> updateSelectedHandler { get; }
	public static ExecuteEvents.EventFunction<ISelectHandler> selectHandler { get; }
	public static ExecuteEvents.EventFunction<IDeselectHandler> deselectHandler { get; }
	public static ExecuteEvents.EventFunction<IMoveHandler> moveHandler { get; }
	public static ExecuteEvents.EventFunction<ISubmitHandler> submitHandler { get; }
	public static ExecuteEvents.EventFunction<ICancelHandler> cancelHandler { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static T ValidateEventData<T>(BaseEventData data) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1723FAC Offset: 0x1723FAC VA: 0x1723FAC
	|-ExecuteEvents.ValidateEventData<object>
	|-ExecuteEvents.ValidateEventData<AxisEventData>
	|-ExecuteEvents.ValidateEventData<PointerEventData>
	*/

	// RVA: 0x1A60598 Offset: 0x1A60598 VA: 0x1A60598
	private static void Execute(IPointerEnterHandler handler, BaseEventData eventData) { }

	// RVA: 0x1A6068C Offset: 0x1A6068C VA: 0x1A6068C
	private static void Execute(IPointerExitHandler handler, BaseEventData eventData) { }

	// RVA: 0x1A60780 Offset: 0x1A60780 VA: 0x1A60780
	private static void Execute(IPointerDownHandler handler, BaseEventData eventData) { }

	// RVA: 0x1A60874 Offset: 0x1A60874 VA: 0x1A60874
	private static void Execute(IPointerUpHandler handler, BaseEventData eventData) { }

	// RVA: 0x1A60968 Offset: 0x1A60968 VA: 0x1A60968
	private static void Execute(IPointerClickHandler handler, BaseEventData eventData) { }

	// RVA: 0x1A60A5C Offset: 0x1A60A5C VA: 0x1A60A5C
	private static void Execute(IInitializePotentialDragHandler handler, BaseEventData eventData) { }

	// RVA: 0x1A60B50 Offset: 0x1A60B50 VA: 0x1A60B50
	private static void Execute(IBeginDragHandler handler, BaseEventData eventData) { }

	// RVA: 0x1A60C44 Offset: 0x1A60C44 VA: 0x1A60C44
	private static void Execute(IDragHandler handler, BaseEventData eventData) { }

	// RVA: 0x1A60D38 Offset: 0x1A60D38 VA: 0x1A60D38
	private static void Execute(IEndDragHandler handler, BaseEventData eventData) { }

	// RVA: 0x1A60E2C Offset: 0x1A60E2C VA: 0x1A60E2C
	private static void Execute(IDropHandler handler, BaseEventData eventData) { }

	// RVA: 0x1A60F20 Offset: 0x1A60F20 VA: 0x1A60F20
	private static void Execute(IScrollHandler handler, BaseEventData eventData) { }

	// RVA: 0x1A61014 Offset: 0x1A61014 VA: 0x1A61014
	private static void Execute(IUpdateSelectedHandler handler, BaseEventData eventData) { }

	// RVA: 0x1A610D0 Offset: 0x1A610D0 VA: 0x1A610D0
	private static void Execute(ISelectHandler handler, BaseEventData eventData) { }

	// RVA: 0x1A6118C Offset: 0x1A6118C VA: 0x1A6118C
	private static void Execute(IDeselectHandler handler, BaseEventData eventData) { }

	// RVA: 0x1A61248 Offset: 0x1A61248 VA: 0x1A61248
	private static void Execute(IMoveHandler handler, BaseEventData eventData) { }

	// RVA: 0x1A6133C Offset: 0x1A6133C VA: 0x1A6133C
	private static void Execute(ISubmitHandler handler, BaseEventData eventData) { }

	// RVA: 0x1A613F8 Offset: 0x1A613F8 VA: 0x1A613F8
	private static void Execute(ICancelHandler handler, BaseEventData eventData) { }

	// RVA: 0x1A614B4 Offset: 0x1A614B4 VA: 0x1A614B4
	public static ExecuteEvents.EventFunction<IPointerEnterHandler> get_pointerEnterHandler() { }

	// RVA: 0x1A6151C Offset: 0x1A6151C VA: 0x1A6151C
	public static ExecuteEvents.EventFunction<IPointerExitHandler> get_pointerExitHandler() { }

	// RVA: 0x1A61584 Offset: 0x1A61584 VA: 0x1A61584
	public static ExecuteEvents.EventFunction<IPointerDownHandler> get_pointerDownHandler() { }

	// RVA: 0x1A615EC Offset: 0x1A615EC VA: 0x1A615EC
	public static ExecuteEvents.EventFunction<IPointerUpHandler> get_pointerUpHandler() { }

	// RVA: 0x1A61654 Offset: 0x1A61654 VA: 0x1A61654
	public static ExecuteEvents.EventFunction<IPointerClickHandler> get_pointerClickHandler() { }

	// RVA: 0x1A616BC Offset: 0x1A616BC VA: 0x1A616BC
	public static ExecuteEvents.EventFunction<IInitializePotentialDragHandler> get_initializePotentialDrag() { }

	// RVA: 0x1A61724 Offset: 0x1A61724 VA: 0x1A61724
	public static ExecuteEvents.EventFunction<IBeginDragHandler> get_beginDragHandler() { }

	// RVA: 0x1A6178C Offset: 0x1A6178C VA: 0x1A6178C
	public static ExecuteEvents.EventFunction<IDragHandler> get_dragHandler() { }

	// RVA: 0x1A617F4 Offset: 0x1A617F4 VA: 0x1A617F4
	public static ExecuteEvents.EventFunction<IEndDragHandler> get_endDragHandler() { }

	// RVA: 0x1A6185C Offset: 0x1A6185C VA: 0x1A6185C
	public static ExecuteEvents.EventFunction<IDropHandler> get_dropHandler() { }

	// RVA: 0x1A618C4 Offset: 0x1A618C4 VA: 0x1A618C4
	public static ExecuteEvents.EventFunction<IScrollHandler> get_scrollHandler() { }

	// RVA: 0x1A6192C Offset: 0x1A6192C VA: 0x1A6192C
	public static ExecuteEvents.EventFunction<IUpdateSelectedHandler> get_updateSelectedHandler() { }

	// RVA: 0x1A61994 Offset: 0x1A61994 VA: 0x1A61994
	public static ExecuteEvents.EventFunction<ISelectHandler> get_selectHandler() { }

	// RVA: 0x1A619FC Offset: 0x1A619FC VA: 0x1A619FC
	public static ExecuteEvents.EventFunction<IDeselectHandler> get_deselectHandler() { }

	// RVA: 0x1A61A64 Offset: 0x1A61A64 VA: 0x1A61A64
	public static ExecuteEvents.EventFunction<IMoveHandler> get_moveHandler() { }

	// RVA: 0x1A61ACC Offset: 0x1A61ACC VA: 0x1A61ACC
	public static ExecuteEvents.EventFunction<ISubmitHandler> get_submitHandler() { }

	// RVA: 0x1A61B34 Offset: 0x1A61B34 VA: 0x1A61B34
	public static ExecuteEvents.EventFunction<ICancelHandler> get_cancelHandler() { }

	// RVA: 0x1A61B9C Offset: 0x1A61B9C VA: 0x1A61B9C
	private static void GetEventChain(GameObject root, IList<Transform> eventChain) { }

	// RVA: -1 Offset: -1
	public static bool Execute<T>(GameObject target, BaseEventData eventData, ExecuteEvents.EventFunction<T> functor) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16AAC3C Offset: 0x16AAC3C VA: 0x16AAC3C
	|-ExecuteEvents.Execute<object>
	|-ExecuteEvents.Execute<IBeginDragHandler>
	|-ExecuteEvents.Execute<ICancelHandler>
	|-ExecuteEvents.Execute<IDeselectHandler>
	|-ExecuteEvents.Execute<IDragHandler>
	|-ExecuteEvents.Execute<IEndDragHandler>
	|-ExecuteEvents.Execute<IInitializePotentialDragHandler>
	|-ExecuteEvents.Execute<IMoveHandler>
	|-ExecuteEvents.Execute<IPointerClickHandler>
	|-ExecuteEvents.Execute<IPointerEnterHandler>
	|-ExecuteEvents.Execute<IPointerExitHandler>
	|-ExecuteEvents.Execute<IPointerUpHandler>
	|-ExecuteEvents.Execute<ISelectHandler>
	|-ExecuteEvents.Execute<ISubmitHandler>
	|-ExecuteEvents.Execute<IUpdateSelectedHandler>
	*/

	// RVA: -1 Offset: -1
	public static GameObject ExecuteHierarchy<T>(GameObject root, BaseEventData eventData, ExecuteEvents.EventFunction<T> callbackFunction) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5D410 Offset: 0x1F5D410 VA: 0x1F5D410
	|-ExecuteEvents.ExecuteHierarchy<object>
	|-ExecuteEvents.ExecuteHierarchy<IDropHandler>
	|-ExecuteEvents.ExecuteHierarchy<IPointerDownHandler>
	|-ExecuteEvents.ExecuteHierarchy<IPointerExitHandler>
	|-ExecuteEvents.ExecuteHierarchy<IScrollHandler>
	*/

	// RVA: -1 Offset: -1
	private static bool ShouldSendToComponent<T>(Component component) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16AB034 Offset: 0x16AB034 VA: 0x16AB034
	|-ExecuteEvents.ShouldSendToComponent<object>
	*/

	// RVA: -1 Offset: -1
	private static void GetEventList<T>(GameObject go, IList<IEventSystemHandler> results) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1938CC0 Offset: 0x1938CC0 VA: 0x1938CC0
	|-ExecuteEvents.GetEventList<object>
	*/

	// RVA: -1 Offset: -1
	public static bool CanHandleEvent<T>(GameObject go) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16AAB5C Offset: 0x16AAB5C VA: 0x16AAB5C
	|-ExecuteEvents.CanHandleEvent<object>
	*/

	// RVA: -1 Offset: -1
	public static GameObject GetEventHandler<T>(GameObject root) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F5D574 Offset: 0x1F5D574 VA: 0x1F5D574
	|-ExecuteEvents.GetEventHandler<object>
	|-ExecuteEvents.GetEventHandler<IDragHandler>
	|-ExecuteEvents.GetEventHandler<IPointerClickHandler>
	|-ExecuteEvents.GetEventHandler<IScrollHandler>
	|-ExecuteEvents.GetEventHandler<ISelectHandler>
	*/

	// RVA: 0x1A61D4C Offset: 0x1A61D4C VA: 0x1A61D4C
	private static void .cctor() { }
}

// Namespace: 
