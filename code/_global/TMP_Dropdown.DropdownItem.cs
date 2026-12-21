// namespace: (global)
// kind: class
// source: dump.cs lines 390781-390836

protected internal class TMP_Dropdown.DropdownItem : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, ICancelHandler // TypeDefIndex: 7061
{
	// Fields
	[SerializeField] // RVA: 0xE23F98 Offset: 0xE23F98 VA: 0xE23F98
	private TMP_Text m_Text; // 0x18
	[SerializeField] // RVA: 0xE23FA8 Offset: 0xE23FA8 VA: 0xE23FA8
	private Image m_Image; // 0x20
	[SerializeField] // RVA: 0xE23FB8 Offset: 0xE23FB8 VA: 0xE23FB8
	private RectTransform m_RectTransform; // 0x28
	[SerializeField] // RVA: 0xE23FC8 Offset: 0xE23FC8 VA: 0xE23FC8
	private Toggle m_Toggle; // 0x30

	// Properties
	public TMP_Text text { get; set; }
	public Image image { get; set; }
	public RectTransform rectTransform { get; set; }
	public Toggle toggle { get; set; }

	// Methods

	// RVA: 0x14F9014 Offset: 0x14F9014 VA: 0x14F9014
	public TMP_Text get_text() { }

	// RVA: 0x14F901C Offset: 0x14F901C VA: 0x14F901C
	public void set_text(TMP_Text value) { }

	// RVA: 0x14F9024 Offset: 0x14F9024 VA: 0x14F9024
	public Image get_image() { }

	// RVA: 0x14F902C Offset: 0x14F902C VA: 0x14F902C
	public void set_image(Image value) { }

	// RVA: 0x14F9034 Offset: 0x14F9034 VA: 0x14F9034
	public RectTransform get_rectTransform() { }

	// RVA: 0x14F903C Offset: 0x14F903C VA: 0x14F903C
	public void set_rectTransform(RectTransform value) { }

	// RVA: 0x14F9044 Offset: 0x14F9044 VA: 0x14F9044
	public Toggle get_toggle() { }

	// RVA: 0x14F904C Offset: 0x14F904C VA: 0x14F904C
	public void set_toggle(Toggle value) { }

	// RVA: 0x14F9054 Offset: 0x14F9054 VA: 0x14F9054 Slot: 6
	public virtual void OnPointerEnter(PointerEventData eventData) { }

	// RVA: 0x14F90E0 Offset: 0x14F90E0 VA: 0x14F90E0 Slot: 7
	public virtual void OnCancel(BaseEventData eventData) { }

	// RVA: 0x14F9184 Offset: 0x14F9184 VA: 0x14F9184
	public void .ctor() { }
}

// Namespace: 
[Serializable]
