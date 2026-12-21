// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 297660-297795

public class FontData : ISerializationCallbackReceiver // TypeDefIndex: 4726
{
	// Fields
	[SerializeField] // RVA: 0xDEA394 Offset: 0xDEA394 VA: 0xDEA394
	[FormerlySerializedAsAttribute] // RVA: 0xDEA394 Offset: 0xDEA394 VA: 0xDEA394
	private Font m_Font; // 0x10
	[SerializeField] // RVA: 0xDEA3E0 Offset: 0xDEA3E0 VA: 0xDEA3E0
	[FormerlySerializedAsAttribute] // RVA: 0xDEA3E0 Offset: 0xDEA3E0 VA: 0xDEA3E0
	private int m_FontSize; // 0x18
	[SerializeField] // RVA: 0xDEA42C Offset: 0xDEA42C VA: 0xDEA42C
	[FormerlySerializedAsAttribute] // RVA: 0xDEA42C Offset: 0xDEA42C VA: 0xDEA42C
	private FontStyle m_FontStyle; // 0x1C
	[SerializeField] // RVA: 0xDEA478 Offset: 0xDEA478 VA: 0xDEA478
	private bool m_BestFit; // 0x20
	[SerializeField] // RVA: 0xDEA488 Offset: 0xDEA488 VA: 0xDEA488
	private int m_MinSize; // 0x24
	[SerializeField] // RVA: 0xDEA498 Offset: 0xDEA498 VA: 0xDEA498
	private int m_MaxSize; // 0x28
	[SerializeField] // RVA: 0xDEA4A8 Offset: 0xDEA4A8 VA: 0xDEA4A8
	[FormerlySerializedAsAttribute] // RVA: 0xDEA4A8 Offset: 0xDEA4A8 VA: 0xDEA4A8
	private TextAnchor m_Alignment; // 0x2C
	[SerializeField] // RVA: 0xDEA4F4 Offset: 0xDEA4F4 VA: 0xDEA4F4
	private bool m_AlignByGeometry; // 0x30
	[SerializeField] // RVA: 0xDEA504 Offset: 0xDEA504 VA: 0xDEA504
	[FormerlySerializedAsAttribute] // RVA: 0xDEA504 Offset: 0xDEA504 VA: 0xDEA504
	private bool m_RichText; // 0x31
	[SerializeField] // RVA: 0xDEA550 Offset: 0xDEA550 VA: 0xDEA550
	private HorizontalWrapMode m_HorizontalOverflow; // 0x34
	[SerializeField] // RVA: 0xDEA560 Offset: 0xDEA560 VA: 0xDEA560
	private VerticalWrapMode m_VerticalOverflow; // 0x38
	[SerializeField] // RVA: 0xDEA570 Offset: 0xDEA570 VA: 0xDEA570
	private float m_LineSpacing; // 0x3C

	// Properties
	public static FontData defaultFontData { get; }
	public Font font { get; set; }
	public int fontSize { get; set; }
	public FontStyle fontStyle { get; set; }
	public bool bestFit { get; set; }
	public int minSize { get; set; }
	public int maxSize { get; set; }
	public TextAnchor alignment { get; set; }
	public bool alignByGeometry { get; set; }
	public bool richText { get; set; }
	public HorizontalWrapMode horizontalOverflow { get; set; }
	public VerticalWrapMode verticalOverflow { get; set; }
	public float lineSpacing { get; set; }

	// Methods

	// RVA: 0x208C0E8 Offset: 0x208C0E8 VA: 0x208C0E8
	public static FontData get_defaultFontData() { }

	// RVA: 0x208C188 Offset: 0x208C188 VA: 0x208C188
	public Font get_font() { }

	// RVA: 0x208C190 Offset: 0x208C190 VA: 0x208C190
	public void set_font(Font value) { }

	// RVA: 0x208C198 Offset: 0x208C198 VA: 0x208C198
	public int get_fontSize() { }

	// RVA: 0x208C1A0 Offset: 0x208C1A0 VA: 0x208C1A0
	public void set_fontSize(int value) { }

	// RVA: 0x208C1A8 Offset: 0x208C1A8 VA: 0x208C1A8
	public FontStyle get_fontStyle() { }

	// RVA: 0x208C1B0 Offset: 0x208C1B0 VA: 0x208C1B0
	public void set_fontStyle(FontStyle value) { }

	// RVA: 0x208C1B8 Offset: 0x208C1B8 VA: 0x208C1B8
	public bool get_bestFit() { }

	// RVA: 0x208C1C0 Offset: 0x208C1C0 VA: 0x208C1C0
	public void set_bestFit(bool value) { }

	// RVA: 0x208C1CC Offset: 0x208C1CC VA: 0x208C1CC
	public int get_minSize() { }

	// RVA: 0x208C1D4 Offset: 0x208C1D4 VA: 0x208C1D4
	public void set_minSize(int value) { }

	// RVA: 0x208C1DC Offset: 0x208C1DC VA: 0x208C1DC
	public int get_maxSize() { }

	// RVA: 0x208C1E4 Offset: 0x208C1E4 VA: 0x208C1E4
	public void set_maxSize(int value) { }

	// RVA: 0x208C1EC Offset: 0x208C1EC VA: 0x208C1EC
	public TextAnchor get_alignment() { }

	// RVA: 0x208C1F4 Offset: 0x208C1F4 VA: 0x208C1F4
	public void set_alignment(TextAnchor value) { }

	// RVA: 0x208C1FC Offset: 0x208C1FC VA: 0x208C1FC
	public bool get_alignByGeometry() { }

	// RVA: 0x208C204 Offset: 0x208C204 VA: 0x208C204
	public void set_alignByGeometry(bool value) { }

	// RVA: 0x208C210 Offset: 0x208C210 VA: 0x208C210
	public bool get_richText() { }

	// RVA: 0x208C218 Offset: 0x208C218 VA: 0x208C218
	public void set_richText(bool value) { }

	// RVA: 0x208C224 Offset: 0x208C224 VA: 0x208C224
	public HorizontalWrapMode get_horizontalOverflow() { }

	// RVA: 0x208C22C Offset: 0x208C22C VA: 0x208C22C
	public void set_horizontalOverflow(HorizontalWrapMode value) { }

	// RVA: 0x208C234 Offset: 0x208C234 VA: 0x208C234
	public VerticalWrapMode get_verticalOverflow() { }

	// RVA: 0x208C23C Offset: 0x208C23C VA: 0x208C23C
	public void set_verticalOverflow(VerticalWrapMode value) { }

	// RVA: 0x208C244 Offset: 0x208C244 VA: 0x208C244
	public float get_lineSpacing() { }

	// RVA: 0x208C24C Offset: 0x208C24C VA: 0x208C24C
	public void set_lineSpacing(float value) { }

	// RVA: 0x208C254 Offset: 0x208C254 VA: 0x208C254 Slot: 4
	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	// RVA: 0x208C258 Offset: 0x208C258 VA: 0x208C258 Slot: 5
	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	// RVA: 0x208C180 Offset: 0x208C180 VA: 0x208C180
	public void .ctor() { }
}

// Namespace: UnityEngine.UI
