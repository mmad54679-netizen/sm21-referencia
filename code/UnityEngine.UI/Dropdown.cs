// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 297267-297472

public class Dropdown : Selectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler, ICancelHandler // TypeDefIndex: 4719
{
	// Fields
	[SerializeField] // RVA: 0xDEA264 Offset: 0xDEA264 VA: 0xDEA264
	private RectTransform m_Template; // 0xF8
	[SerializeField] // RVA: 0xDEA274 Offset: 0xDEA274 VA: 0xDEA274
	private Text m_CaptionText; // 0x100
	[SerializeField] // RVA: 0xDEA284 Offset: 0xDEA284 VA: 0xDEA284
	private Image m_CaptionImage; // 0x108
	[SpaceAttribute] // RVA: 0xDEA294 Offset: 0xDEA294 VA: 0xDEA294
	[SerializeField] // RVA: 0xDEA294 Offset: 0xDEA294 VA: 0xDEA294
	private Text m_ItemText; // 0x110
	[SerializeField] // RVA: 0xDEA2CC Offset: 0xDEA2CC VA: 0xDEA2CC
	private Image m_ItemImage; // 0x118
	[SpaceAttribute] // RVA: 0xDEA2DC Offset: 0xDEA2DC VA: 0xDEA2DC
	[SerializeField] // RVA: 0xDEA2DC Offset: 0xDEA2DC VA: 0xDEA2DC
	private int m_Value; // 0x120
	[SpaceAttribute] // RVA: 0xDEA314 Offset: 0xDEA314 VA: 0xDEA314
	[SerializeField] // RVA: 0xDEA314 Offset: 0xDEA314 VA: 0xDEA314
	private Dropdown.OptionDataList m_Options; // 0x128
	[SpaceAttribute] // RVA: 0xDEA34C Offset: 0xDEA34C VA: 0xDEA34C
	[SerializeField] // RVA: 0xDEA34C Offset: 0xDEA34C VA: 0xDEA34C
	private Dropdown.DropdownEvent m_OnValueChanged; // 0x130
	[SerializeField] // RVA: 0xDEA384 Offset: 0xDEA384 VA: 0xDEA384
	private float m_AlphaFadeSpeed; // 0x138
	private GameObject m_Dropdown; // 0x140
	private GameObject m_Blocker; // 0x148
	private List<Dropdown.DropdownItem> m_Items; // 0x150
	private TweenRunner<FloatTween> m_AlphaTweenRunner; // 0x158
	private bool validTemplate; // 0x160
	private static Dropdown.OptionData s_NoOptionData; // 0x0

	// Properties
	public RectTransform template { get; set; }
	public Text captionText { get; set; }
	public Image captionImage { get; set; }
	public Text itemText { get; set; }
	public Image itemImage { get; set; }
	public List<Dropdown.OptionData> options { get; set; }
	public Dropdown.DropdownEvent onValueChanged { get; set; }
	public float alphaFadeSpeed { get; set; }
	public int value { get; set; }

	// Methods

	// RVA: 0x1A70D34 Offset: 0x1A70D34 VA: 0x1A70D34
	public RectTransform get_template() { }

	// RVA: 0x1A7017C Offset: 0x1A7017C VA: 0x1A7017C
	public void set_template(RectTransform value) { }

	// RVA: 0x1A70D3C Offset: 0x1A70D3C VA: 0x1A70D3C
	public Text get_captionText() { }

	// RVA: 0x1A70184 Offset: 0x1A70184 VA: 0x1A70184
	public void set_captionText(Text value) { }

	// RVA: 0x1A70D44 Offset: 0x1A70D44 VA: 0x1A70D44
	public Image get_captionImage() { }

	// RVA: 0x1A70D4C Offset: 0x1A70D4C VA: 0x1A70D4C
	public void set_captionImage(Image value) { }

	// RVA: 0x1A70D54 Offset: 0x1A70D54 VA: 0x1A70D54
	public Text get_itemText() { }

	// RVA: 0x1A7018C Offset: 0x1A7018C VA: 0x1A7018C
	public void set_itemText(Text value) { }

	// RVA: 0x1A70D5C Offset: 0x1A70D5C VA: 0x1A70D5C
	public Image get_itemImage() { }

	// RVA: 0x1A70D64 Offset: 0x1A70D64 VA: 0x1A70D64
	public void set_itemImage(Image value) { }

	// RVA: 0x1A70194 Offset: 0x1A70194 VA: 0x1A70194
	public List<Dropdown.OptionData> get_options() { }

	// RVA: 0x1A70D6C Offset: 0x1A70D6C VA: 0x1A70D6C
	public void set_options(List<Dropdown.OptionData> value) { }

	// RVA: 0x1A70D88 Offset: 0x1A70D88 VA: 0x1A70D88
	public Dropdown.DropdownEvent get_onValueChanged() { }

	// RVA: 0x1A70D90 Offset: 0x1A70D90 VA: 0x1A70D90
	public void set_onValueChanged(Dropdown.DropdownEvent value) { }

	// RVA: 0x1A70D98 Offset: 0x1A70D98 VA: 0x1A70D98
	public float get_alphaFadeSpeed() { }

	// RVA: 0x1A70DA0 Offset: 0x1A70DA0 VA: 0x1A70DA0
	public void set_alphaFadeSpeed(float value) { }

	// RVA: 0x1A70DA8 Offset: 0x1A70DA8 VA: 0x1A70DA8
	public int get_value() { }

	// RVA: 0x1A70DB0 Offset: 0x1A70DB0 VA: 0x1A70DB0
	public void set_value(int value) { }

	// RVA: 0x1A70ED8 Offset: 0x1A70ED8 VA: 0x1A70ED8
	public void SetValueWithoutNotify(int input) { }

	// RVA: 0x1A70DB8 Offset: 0x1A70DB8 VA: 0x1A70DB8
	private void Set(int value, bool sendCallback = True) { }

	// RVA: 0x1A70EE0 Offset: 0x1A70EE0 VA: 0x1A70EE0
	protected void .ctor() { }

	// RVA: 0x1A70FBC Offset: 0x1A70FBC VA: 0x1A70FBC Slot: 4
	protected override void Awake() { }

	// RVA: 0x1A71108 Offset: 0x1A71108 VA: 0x1A71108 Slot: 6
	protected override void Start() { }

	// RVA: 0x1A71180 Offset: 0x1A71180 VA: 0x1A71180 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x1A701B0 Offset: 0x1A701B0 VA: 0x1A701B0
	public void RefreshShownValue() { }

	// RVA: 0x1A71388 Offset: 0x1A71388 VA: 0x1A71388
	public void AddOptions(List<Dropdown.OptionData> options) { }

	// RVA: 0x1A71400 Offset: 0x1A71400 VA: 0x1A71400
	public void AddOptions(List<string> options) { }

	// RVA: 0x1A714EC Offset: 0x1A714EC VA: 0x1A714EC
	public void AddOptions(List<Sprite> options) { }

	// RVA: 0x1A715D8 Offset: 0x1A715D8 VA: 0x1A715D8
	public void ClearOptions() { }

	// RVA: 0x1A71644 Offset: 0x1A71644 VA: 0x1A71644
	private void SetupTemplate() { }

	// RVA: -1 Offset: -1
	private static T GetOrAddComponent<T>(GameObject go) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F40B10 Offset: 0x1F40B10 VA: 0x1F40B10
	|-Dropdown.GetOrAddComponent<object>
	|-Dropdown.GetOrAddComponent<Canvas>
	|-Dropdown.GetOrAddComponent<CanvasGroup>
	|-Dropdown.GetOrAddComponent<GraphicRaycaster>
	*/

	// RVA: 0x1A71CAC Offset: 0x1A71CAC VA: 0x1A71CAC Slot: 42
	public virtual void OnPointerClick(PointerEventData eventData) { }

	// RVA: 0x1A72968 Offset: 0x1A72968 VA: 0x1A72968 Slot: 43
	public virtual void OnSubmit(BaseEventData eventData) { }

	// RVA: 0x1A7296C Offset: 0x1A7296C VA: 0x1A7296C Slot: 44
	public virtual void OnCancel(BaseEventData eventData) { }

	// RVA: 0x1A71CB0 Offset: 0x1A71CB0 VA: 0x1A71CB0
	public void Show() { }

	// RVA: 0x1A72E44 Offset: 0x1A72E44 VA: 0x1A72E44 Slot: 45
	protected virtual GameObject CreateBlocker(Canvas rootCanvas) { }

	// RVA: 0x1A7329C Offset: 0x1A7329C VA: 0x1A7329C Slot: 46
	protected virtual void DestroyBlocker(GameObject blocker) { }

	// RVA: 0x1A73304 Offset: 0x1A73304 VA: 0x1A73304 Slot: 47
	protected virtual GameObject CreateDropdownList(GameObject template) { }

	// RVA: 0x1A73374 Offset: 0x1A73374 VA: 0x1A73374 Slot: 48
	protected virtual void DestroyDropdownList(GameObject dropdownList) { }

	// RVA: 0x1A733DC Offset: 0x1A733DC VA: 0x1A733DC Slot: 49
	protected virtual Dropdown.DropdownItem CreateItem(Dropdown.DropdownItem itemTemplate) { }

	// RVA: 0x1A7344C Offset: 0x1A7344C VA: 0x1A7344C Slot: 50
	protected virtual void DestroyItem(Dropdown.DropdownItem item) { }

	// RVA: 0x1A72A8C Offset: 0x1A72A8C VA: 0x1A72A8C
	private Dropdown.DropdownItem AddItem(Dropdown.OptionData data, bool selected, Dropdown.DropdownItem itemTemplate, List<Dropdown.DropdownItem> items) { }

	// RVA: 0x1A73450 Offset: 0x1A73450 VA: 0x1A73450
	private void AlphaFadeList(float duration, float alpha) { }

	// RVA: 0x1A72D2C Offset: 0x1A72D2C VA: 0x1A72D2C
	private void AlphaFadeList(float duration, float start, float end) { }

	// RVA: 0x1A734D8 Offset: 0x1A734D8 VA: 0x1A734D8
	private void SetAlpha(float alpha) { }

	// RVA: 0x1A72970 Offset: 0x1A72970 VA: 0x1A72970
	public void Hide() { }

	[IteratorStateMachineAttribute] // RVA: 0xDEBDB0 Offset: 0xDEBDB0 VA: 0xDEBDB0
	// RVA: 0x1A73590 Offset: 0x1A73590 VA: 0x1A73590
	private IEnumerator DelayedDestroyDropdownList(float delay) { }

	// RVA: 0x1A71224 Offset: 0x1A71224 VA: 0x1A71224
	private void ImmediateDestroyDropdownList() { }

	// RVA: 0x1A73610 Offset: 0x1A73610 VA: 0x1A73610
	private void OnSelectItem(Toggle toggle) { }

	// RVA: 0x1A73754 Offset: 0x1A73754 VA: 0x1A73754
	private static void .cctor() { }
}

// Namespace: 
