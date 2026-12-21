// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 302306-302498

public class Text : MaskableGraphic, ILayoutElement // TypeDefIndex: 4813
{
	// Fields
	[SerializeField] // RVA: 0xDEB8C0 Offset: 0xDEB8C0 VA: 0xDEB8C0
	private FontData m_FontData; // 0xC0
	[TextAreaAttribute] // RVA: 0xDEB8D0 Offset: 0xDEB8D0 VA: 0xDEB8D0
	[SerializeField] // RVA: 0xDEB8D0 Offset: 0xDEB8D0 VA: 0xDEB8D0
	protected string m_Text; // 0xC8
	private TextGenerator m_TextCache; // 0xD0
	private TextGenerator m_TextCacheForLayout; // 0xD8
	protected static Material s_DefaultText; // 0x0
	protected bool m_DisableFontTextureRebuiltCallback; // 0xE0
	private readonly UIVertex[] m_TempVerts; // 0xE8

	// Properties
	public TextGenerator cachedTextGenerator { get; }
	public TextGenerator cachedTextGeneratorForLayout { get; }
	public override Texture mainTexture { get; }
	public Font font { get; set; }
	public virtual string text { get; set; }
	public bool supportRichText { get; set; }
	public bool resizeTextForBestFit { get; set; }
	public int resizeTextMinSize { get; set; }
	public int resizeTextMaxSize { get; set; }
	public TextAnchor alignment { get; set; }
	public bool alignByGeometry { get; set; }
	public int fontSize { get; set; }
	public HorizontalWrapMode horizontalOverflow { get; set; }
	public VerticalWrapMode verticalOverflow { get; set; }
	public float lineSpacing { get; set; }
	public FontStyle fontStyle { get; set; }
	public float pixelsPerUnit { get; }
	public virtual float minWidth { get; }
	public virtual float preferredWidth { get; }
	public virtual float flexibleWidth { get; }
	public virtual float minHeight { get; }
	public virtual float preferredHeight { get; }
	public virtual float flexibleHeight { get; }
	public virtual int layoutPriority { get; }

	// Methods

	// RVA: 0x2B6153C Offset: 0x2B6153C VA: 0x2B6153C
	protected void .ctor() { }

	// RVA: 0x2B615C8 Offset: 0x2B615C8 VA: 0x2B615C8
	public TextGenerator get_cachedTextGenerator() { }

	// RVA: 0x2B61660 Offset: 0x2B61660 VA: 0x2B61660
	public TextGenerator get_cachedTextGeneratorForLayout() { }

	// RVA: 0x2B616CC Offset: 0x2B616CC VA: 0x2B616CC Slot: 35
	public override Texture get_mainTexture() { }

	// RVA: 0x2B618D0 Offset: 0x2B618D0 VA: 0x2B618D0
	public void FontTextureChanged() { }

	// RVA: 0x2B618B4 Offset: 0x2B618B4 VA: 0x2B618B4
	public Font get_font() { }

	// RVA: 0x2B619F0 Offset: 0x2B619F0 VA: 0x2B619F0
	public void set_font(Font value) { }

	// RVA: 0x2B61AE4 Offset: 0x2B61AE4 VA: 0x2B61AE4 Slot: 74
	public virtual string get_text() { }

	// RVA: 0x2B61AEC Offset: 0x2B61AEC VA: 0x2B61AEC Slot: 75
	public virtual void set_text(string value) { }

	// RVA: 0x2B61BC8 Offset: 0x2B61BC8 VA: 0x2B61BC8
	public bool get_supportRichText() { }

	// RVA: 0x2B61BE4 Offset: 0x2B61BE4 VA: 0x2B61BE4
	public void set_supportRichText(bool value) { }

	// RVA: 0x2B61C54 Offset: 0x2B61C54 VA: 0x2B61C54
	public bool get_resizeTextForBestFit() { }

	// RVA: 0x2B61C70 Offset: 0x2B61C70 VA: 0x2B61C70
	public void set_resizeTextForBestFit(bool value) { }

	// RVA: 0x2B61CE0 Offset: 0x2B61CE0 VA: 0x2B61CE0
	public int get_resizeTextMinSize() { }

	// RVA: 0x2B61CFC Offset: 0x2B61CFC VA: 0x2B61CFC
	public void set_resizeTextMinSize(int value) { }

	// RVA: 0x2B61D60 Offset: 0x2B61D60 VA: 0x2B61D60
	public int get_resizeTextMaxSize() { }

	// RVA: 0x2B61D7C Offset: 0x2B61D7C VA: 0x2B61D7C
	public void set_resizeTextMaxSize(int value) { }

	// RVA: 0x2B61DE0 Offset: 0x2B61DE0 VA: 0x2B61DE0
	public TextAnchor get_alignment() { }

	// RVA: 0x2B61DFC Offset: 0x2B61DFC VA: 0x2B61DFC
	public void set_alignment(TextAnchor value) { }

	// RVA: 0x2B61E60 Offset: 0x2B61E60 VA: 0x2B61E60
	public bool get_alignByGeometry() { }

	// RVA: 0x2B61E7C Offset: 0x2B61E7C VA: 0x2B61E7C
	public void set_alignByGeometry(bool value) { }

	// RVA: 0x2B61EC0 Offset: 0x2B61EC0 VA: 0x2B61EC0
	public int get_fontSize() { }

	// RVA: 0x2B61EDC Offset: 0x2B61EDC VA: 0x2B61EDC
	public void set_fontSize(int value) { }

	// RVA: 0x2B61F40 Offset: 0x2B61F40 VA: 0x2B61F40
	public HorizontalWrapMode get_horizontalOverflow() { }

	// RVA: 0x2B61F5C Offset: 0x2B61F5C VA: 0x2B61F5C
	public void set_horizontalOverflow(HorizontalWrapMode value) { }

	// RVA: 0x2B61FC0 Offset: 0x2B61FC0 VA: 0x2B61FC0
	public VerticalWrapMode get_verticalOverflow() { }

	// RVA: 0x2B61FDC Offset: 0x2B61FDC VA: 0x2B61FDC
	public void set_verticalOverflow(VerticalWrapMode value) { }

	// RVA: 0x2B62040 Offset: 0x2B62040 VA: 0x2B62040
	public float get_lineSpacing() { }

	// RVA: 0x2B6205C Offset: 0x2B6205C VA: 0x2B6205C
	public void set_lineSpacing(float value) { }

	// RVA: 0x2B620C0 Offset: 0x2B620C0 VA: 0x2B620C0
	public FontStyle get_fontStyle() { }

	// RVA: 0x2B620DC Offset: 0x2B620DC VA: 0x2B620DC
	public void set_fontStyle(FontStyle value) { }

	// RVA: 0x2B62140 Offset: 0x2B62140 VA: 0x2B62140
	public float get_pixelsPerUnit() { }

	// RVA: 0x2B622AC Offset: 0x2B622AC VA: 0x2B622AC Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x2B62338 Offset: 0x2B62338 VA: 0x2B62338 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x2B623AC Offset: 0x2B623AC VA: 0x2B623AC Slot: 41
	protected override void UpdateGeometry() { }

	// RVA: 0x2B62444 Offset: 0x2B62444 VA: 0x2B62444
	internal void AssignDefaultFont() { }

	// RVA: 0x2B624A8 Offset: 0x2B624A8 VA: 0x2B624A8
	public TextGenerationSettings GetGenerationSettings(Vector2 extents) { }

	// RVA: 0x2B6269C Offset: 0x2B6269C VA: 0x2B6269C
	public static Vector2 GetTextAnchorPivot(TextAnchor anchor) { }

	// RVA: 0x2B627D0 Offset: 0x2B627D0 VA: 0x2B627D0 Slot: 44
	protected override void OnPopulateMesh(VertexHelper toFill) { }

	// RVA: 0x2B63098 Offset: 0x2B63098 VA: 0x2B63098 Slot: 76
	public virtual void CalculateLayoutInputHorizontal() { }

	// RVA: 0x2B6309C Offset: 0x2B6309C VA: 0x2B6309C Slot: 77
	public virtual void CalculateLayoutInputVertical() { }

	// RVA: 0x2B630A0 Offset: 0x2B630A0 VA: 0x2B630A0 Slot: 78
	public virtual float get_minWidth() { }

	// RVA: 0x2B630A8 Offset: 0x2B630A8 VA: 0x2B630A8 Slot: 79
	public virtual float get_preferredWidth() { }

	// RVA: 0x2B631A0 Offset: 0x2B631A0 VA: 0x2B631A0 Slot: 80
	public virtual float get_flexibleWidth() { }

	// RVA: 0x2B631A8 Offset: 0x2B631A8 VA: 0x2B631A8 Slot: 81
	public virtual float get_minHeight() { }

	// RVA: 0x2B631B0 Offset: 0x2B631B0 VA: 0x2B631B0 Slot: 82
	public virtual float get_preferredHeight() { }

	// RVA: 0x2B63294 Offset: 0x2B63294 VA: 0x2B63294 Slot: 83
	public virtual float get_flexibleHeight() { }

	// RVA: 0x2B6329C Offset: 0x2B6329C VA: 0x2B6329C Slot: 84
	public virtual int get_layoutPriority() { }

	// RVA: 0x2B632A4 Offset: 0x2B632A4 VA: 0x2B632A4
	private static void .cctor() { }
}

// Namespace: UnityEngine.UI
[AddComponentMenu] // RVA: 0xDE9874 Offset: 0xDE9874 VA: 0xDE9874
[RequireComponent] // RVA: 0xDE9874 Offset: 0xDE9874 VA: 0xDE9874
