// namespace: (global)
// kind: class
// source: dump.cs lines 297473-297528

protected internal class Dropdown.DropdownItem : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, ICancelHandler // TypeDefIndex: 4720
{
	// Fields
	[SerializeField] // RVA: 0xDEBCDC Offset: 0xDEBCDC VA: 0xDEBCDC
	private Text m_Text; // 0x18
	[SerializeField] // RVA: 0xDEBCEC Offset: 0xDEBCEC VA: 0xDEBCEC
	private Image m_Image; // 0x20
	[SerializeField] // RVA: 0xDEBCFC Offset: 0xDEBCFC VA: 0xDEBCFC
	private RectTransform m_RectTransform; // 0x28
	[SerializeField] // RVA: 0xDEBD0C Offset: 0xDEBD0C VA: 0xDEBD0C
	private Toggle m_Toggle; // 0x30

	// Properties
	public Text text { get; set; }
	public Image image { get; set; }
	public RectTransform rectTransform { get; set; }
	public Toggle toggle { get; set; }

	// Methods

	// RVA: 0x208BE30 Offset: 0x208BE30 VA: 0x208BE30
	public Text get_text() { }

	// RVA: 0x208BE38 Offset: 0x208BE38 VA: 0x208BE38
	public void set_text(Text value) { }

	// RVA: 0x208BE40 Offset: 0x208BE40 VA: 0x208BE40
	public Image get_image() { }

	// RVA: 0x208BE48 Offset: 0x208BE48 VA: 0x208BE48
	public void set_image(Image value) { }

	// RVA: 0x208BE50 Offset: 0x208BE50 VA: 0x208BE50
	public RectTransform get_rectTransform() { }

	// RVA: 0x208BE58 Offset: 0x208BE58 VA: 0x208BE58
	public void set_rectTransform(RectTransform value) { }

	// RVA: 0x208BE60 Offset: 0x208BE60 VA: 0x208BE60
	public Toggle get_toggle() { }

	// RVA: 0x208BE68 Offset: 0x208BE68 VA: 0x208BE68
	public void set_toggle(Toggle value) { }

	// RVA: 0x208BE70 Offset: 0x208BE70 VA: 0x208BE70 Slot: 6
	public virtual void OnPointerEnter(PointerEventData eventData) { }

	// RVA: 0x208BEFC Offset: 0x208BEFC VA: 0x208BEFC Slot: 7
	public virtual void OnCancel(BaseEventData eventData) { }

	// RVA: 0x208BFA4 Offset: 0x208BFA4 VA: 0x208BFA4
	public void .ctor() { }
}

// Namespace: 
[Serializable]
