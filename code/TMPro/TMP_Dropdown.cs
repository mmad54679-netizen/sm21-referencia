// namespace: TMPro
// kind: class
// source: dump.cs lines 390580-390780

public class TMP_Dropdown : Selectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler, ICancelHandler // TypeDefIndex: 7060
{
	// Fields
	[SerializeField] // RVA: 0xE22EF0 Offset: 0xE22EF0 VA: 0xE22EF0
	private RectTransform m_Template; // 0xF8
	[SerializeField] // RVA: 0xE22F00 Offset: 0xE22F00 VA: 0xE22F00
	private TMP_Text m_CaptionText; // 0x100
	[SerializeField] // RVA: 0xE22F10 Offset: 0xE22F10 VA: 0xE22F10
	private Image m_CaptionImage; // 0x108
	[SpaceAttribute] // RVA: 0xE22F20 Offset: 0xE22F20 VA: 0xE22F20
	[SerializeField] // RVA: 0xE22F20 Offset: 0xE22F20 VA: 0xE22F20
	private TMP_Text m_ItemText; // 0x110
	[SerializeField] // RVA: 0xE22F58 Offset: 0xE22F58 VA: 0xE22F58
	private Image m_ItemImage; // 0x118
	[SpaceAttribute] // RVA: 0xE22F68 Offset: 0xE22F68 VA: 0xE22F68
	[SerializeField] // RVA: 0xE22F68 Offset: 0xE22F68 VA: 0xE22F68
	private int m_Value; // 0x120
	[SpaceAttribute] // RVA: 0xE22FA0 Offset: 0xE22FA0 VA: 0xE22FA0
	[SerializeField] // RVA: 0xE22FA0 Offset: 0xE22FA0 VA: 0xE22FA0
	private TMP_Dropdown.OptionDataList m_Options; // 0x128
	[SpaceAttribute] // RVA: 0xE22FD8 Offset: 0xE22FD8 VA: 0xE22FD8
	[SerializeField] // RVA: 0xE22FD8 Offset: 0xE22FD8 VA: 0xE22FD8
	private TMP_Dropdown.DropdownEvent m_OnValueChanged; // 0x130
	private GameObject m_Dropdown; // 0x138
	private GameObject m_Blocker; // 0x140
	private List<TMP_Dropdown.DropdownItem> m_Items; // 0x148
	private TweenRunner<FloatTween> m_AlphaTweenRunner; // 0x150
	private bool validTemplate; // 0x158
	private static TMP_Dropdown.OptionData s_NoOptionData; // 0x0

	// Properties
	public RectTransform template { get; set; }
	public TMP_Text captionText { get; set; }
	public Image captionImage { get; set; }
	public TMP_Text itemText { get; set; }
	public Image itemImage { get; set; }
	public List<TMP_Dropdown.OptionData> options { get; set; }
	public TMP_Dropdown.DropdownEvent onValueChanged { get; set; }
	public int value { get; set; }
	public bool IsExpanded { get; }

	// Methods

	// RVA: 0x14F6674 Offset: 0x14F6674 VA: 0x14F6674
	public RectTransform get_template() { }

	// RVA: 0x14F6328 Offset: 0x14F6328 VA: 0x14F6328
	public void set_template(RectTransform value) { }

	// RVA: 0x14F667C Offset: 0x14F667C VA: 0x14F667C
	public TMP_Text get_captionText() { }

	// RVA: 0x14F6330 Offset: 0x14F6330 VA: 0x14F6330
	public void set_captionText(TMP_Text value) { }

	// RVA: 0x14F6684 Offset: 0x14F6684 VA: 0x14F6684
	public Image get_captionImage() { }

	// RVA: 0x14F668C Offset: 0x14F668C VA: 0x14F668C
	public void set_captionImage(Image value) { }

	// RVA: 0x14F6694 Offset: 0x14F6694 VA: 0x14F6694
	public TMP_Text get_itemText() { }

	// RVA: 0x14F6338 Offset: 0x14F6338 VA: 0x14F6338
	public void set_itemText(TMP_Text value) { }

	// RVA: 0x14F669C Offset: 0x14F669C VA: 0x14F669C
	public Image get_itemImage() { }

	// RVA: 0x14F66A4 Offset: 0x14F66A4 VA: 0x14F66A4
	public void set_itemImage(Image value) { }

	// RVA: 0x14F6340 Offset: 0x14F6340 VA: 0x14F6340
	public List<TMP_Dropdown.OptionData> get_options() { }

	// RVA: 0x14F66AC Offset: 0x14F66AC VA: 0x14F66AC
	public void set_options(List<TMP_Dropdown.OptionData> value) { }

	// RVA: 0x14F66C8 Offset: 0x14F66C8 VA: 0x14F66C8
	public TMP_Dropdown.DropdownEvent get_onValueChanged() { }

	// RVA: 0x14F66D0 Offset: 0x14F66D0 VA: 0x14F66D0
	public void set_onValueChanged(TMP_Dropdown.DropdownEvent value) { }

	// RVA: 0x14F66D8 Offset: 0x14F66D8 VA: 0x14F66D8
	public int get_value() { }

	// RVA: 0x14F66E0 Offset: 0x14F66E0 VA: 0x14F66E0
	public void set_value(int value) { }

	// RVA: 0x14F6808 Offset: 0x14F6808 VA: 0x14F6808
	public void SetValueWithoutNotify(int input) { }

	// RVA: 0x14F66E8 Offset: 0x14F66E8 VA: 0x14F66E8
	private void SetValue(int value, bool sendCallback = True) { }

	// RVA: 0x14F6810 Offset: 0x14F6810 VA: 0x14F6810
	public bool get_IsExpanded() { }

	// RVA: 0x14F6880 Offset: 0x14F6880 VA: 0x14F6880
	protected void .ctor() { }

	// RVA: 0x14F6A0C Offset: 0x14F6A0C VA: 0x14F6A0C Slot: 4
	protected override void Awake() { }

	// RVA: 0x14F6B58 Offset: 0x14F6B58 VA: 0x14F6B58 Slot: 6
	protected override void Start() { }

	// RVA: 0x14F6B80 Offset: 0x14F6B80 VA: 0x14F6B80 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x14F6364 Offset: 0x14F6364 VA: 0x14F6364
	public void RefreshShownValue() { }

	// RVA: 0x14F6D80 Offset: 0x14F6D80 VA: 0x14F6D80
	public void AddOptions(List<TMP_Dropdown.OptionData> options) { }

	// RVA: 0x14F6DF8 Offset: 0x14F6DF8 VA: 0x14F6DF8
	public void AddOptions(List<string> options) { }

	// RVA: 0x14F6F10 Offset: 0x14F6F10 VA: 0x14F6F10
	public void AddOptions(List<Sprite> options) { }

	// RVA: 0x14F7028 Offset: 0x14F7028 VA: 0x14F7028
	public void ClearOptions() { }

	// RVA: 0x14F7094 Offset: 0x14F7094 VA: 0x14F7094
	private void SetupTemplate() { }

	// RVA: -1 Offset: -1
	private static T GetOrAddComponent<T>(GameObject go) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1723630 Offset: 0x1723630 VA: 0x1723630
	|-TMP_Dropdown.GetOrAddComponent<object>
	|-TMP_Dropdown.GetOrAddComponent<Canvas>
	|-TMP_Dropdown.GetOrAddComponent<CanvasGroup>
	|-TMP_Dropdown.GetOrAddComponent<GraphicRaycaster>
	*/

	// RVA: 0x14F7534 Offset: 0x14F7534 VA: 0x14F7534 Slot: 42
	public virtual void OnPointerClick(PointerEventData eventData) { }

	// RVA: 0x14F81F4 Offset: 0x14F81F4 VA: 0x14F81F4 Slot: 43
	public virtual void OnSubmit(BaseEventData eventData) { }

	// RVA: 0x14F81F8 Offset: 0x14F81F8 VA: 0x14F81F8 Slot: 44
	public virtual void OnCancel(BaseEventData eventData) { }

	// RVA: 0x14F7538 Offset: 0x14F7538 VA: 0x14F7538
	public void Show() { }

	// RVA: 0x14F86E0 Offset: 0x14F86E0 VA: 0x14F86E0 Slot: 45
	protected virtual GameObject CreateBlocker(Canvas rootCanvas) { }

	// RVA: 0x14F8978 Offset: 0x14F8978 VA: 0x14F8978 Slot: 46
	protected virtual void DestroyBlocker(GameObject blocker) { }

	// RVA: 0x14F89E0 Offset: 0x14F89E0 VA: 0x14F89E0 Slot: 47
	protected virtual GameObject CreateDropdownList(GameObject template) { }

	// RVA: 0x14F8A50 Offset: 0x14F8A50 VA: 0x14F8A50 Slot: 48
	protected virtual void DestroyDropdownList(GameObject dropdownList) { }

	// RVA: 0x14F8AB8 Offset: 0x14F8AB8 VA: 0x14F8AB8 Slot: 49
	protected virtual TMP_Dropdown.DropdownItem CreateItem(TMP_Dropdown.DropdownItem itemTemplate) { }

	// RVA: 0x14F8B28 Offset: 0x14F8B28 VA: 0x14F8B28 Slot: 50
	protected virtual void DestroyItem(TMP_Dropdown.DropdownItem item) { }

	// RVA: 0x14F8330 Offset: 0x14F8330 VA: 0x14F8330
	private TMP_Dropdown.DropdownItem AddItem(TMP_Dropdown.OptionData data, bool selected, TMP_Dropdown.DropdownItem itemTemplate, List<TMP_Dropdown.DropdownItem> items) { }

	// RVA: 0x14F8B2C Offset: 0x14F8B2C VA: 0x14F8B2C
	private void AlphaFadeList(float duration, float alpha) { }

	// RVA: 0x14F85C8 Offset: 0x14F85C8 VA: 0x14F85C8
	private void AlphaFadeList(float duration, float start, float end) { }

	// RVA: 0x14F8BB4 Offset: 0x14F8BB4 VA: 0x14F8BB4
	private void SetAlpha(float alpha) { }

	// RVA: 0x14F81FC Offset: 0x14F81FC VA: 0x14F81FC
	public void Hide() { }

	[IteratorStateMachineAttribute] // RVA: 0xE2406C Offset: 0xE2406C VA: 0xE2406C
	// RVA: 0x14F8C6C Offset: 0x14F8C6C VA: 0x14F8C6C
	private IEnumerator DelayedDestroyDropdownList(float delay) { }

	// RVA: 0x14F6C1C Offset: 0x14F6C1C VA: 0x14F6C1C
	private void ImmediateDestroyDropdownList() { }

	// RVA: 0x14F8D18 Offset: 0x14F8D18 VA: 0x14F8D18
	private void OnSelectItem(Toggle toggle) { }

	// RVA: 0x14F8E5C Offset: 0x14F8E5C VA: 0x14F8E5C
	private static void .cctor() { }
}

// Namespace: 
