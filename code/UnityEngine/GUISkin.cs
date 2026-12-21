// namespace: UnityEngine
// kind: class
// source: dump.cs lines 288108-288372

public sealed class GUISkin : ScriptableObject // TypeDefIndex: 4497
{
	// Fields
	[SerializeField] // RVA: 0xDCAF30 Offset: 0xDCAF30 VA: 0xDCAF30
	private Font m_Font; // 0x18
	[SerializeField] // RVA: 0xDCAF40 Offset: 0xDCAF40 VA: 0xDCAF40
	private GUIStyle m_box; // 0x20
	[SerializeField] // RVA: 0xDCAF50 Offset: 0xDCAF50 VA: 0xDCAF50
	private GUIStyle m_button; // 0x28
	[SerializeField] // RVA: 0xDCAF60 Offset: 0xDCAF60 VA: 0xDCAF60
	private GUIStyle m_toggle; // 0x30
	[SerializeField] // RVA: 0xDCAF70 Offset: 0xDCAF70 VA: 0xDCAF70
	private GUIStyle m_label; // 0x38
	[SerializeField] // RVA: 0xDCAF80 Offset: 0xDCAF80 VA: 0xDCAF80
	private GUIStyle m_textField; // 0x40
	[SerializeField] // RVA: 0xDCAF90 Offset: 0xDCAF90 VA: 0xDCAF90
	private GUIStyle m_textArea; // 0x48
	[SerializeField] // RVA: 0xDCAFA0 Offset: 0xDCAFA0 VA: 0xDCAFA0
	private GUIStyle m_window; // 0x50
	[SerializeField] // RVA: 0xDCAFB0 Offset: 0xDCAFB0 VA: 0xDCAFB0
	private GUIStyle m_horizontalSlider; // 0x58
	[SerializeField] // RVA: 0xDCAFC0 Offset: 0xDCAFC0 VA: 0xDCAFC0
	private GUIStyle m_horizontalSliderThumb; // 0x60
	private GUIStyle m_horizontalSliderThumbExtent; // 0x68
	[SerializeField] // RVA: 0xDCAFD0 Offset: 0xDCAFD0 VA: 0xDCAFD0
	private GUIStyle m_verticalSlider; // 0x70
	[SerializeField] // RVA: 0xDCAFE0 Offset: 0xDCAFE0 VA: 0xDCAFE0
	private GUIStyle m_verticalSliderThumb; // 0x78
	private GUIStyle m_verticalSliderThumbExtent; // 0x80
	[SerializeField] // RVA: 0xDCAFF0 Offset: 0xDCAFF0 VA: 0xDCAFF0
	private GUIStyle m_horizontalScrollbar; // 0x88
	[SerializeField] // RVA: 0xDCB000 Offset: 0xDCB000 VA: 0xDCB000
	private GUIStyle m_horizontalScrollbarThumb; // 0x90
	[SerializeField] // RVA: 0xDCB010 Offset: 0xDCB010 VA: 0xDCB010
	private GUIStyle m_horizontalScrollbarLeftButton; // 0x98
	[SerializeField] // RVA: 0xDCB020 Offset: 0xDCB020 VA: 0xDCB020
	private GUIStyle m_horizontalScrollbarRightButton; // 0xA0
	[SerializeField] // RVA: 0xDCB030 Offset: 0xDCB030 VA: 0xDCB030
	private GUIStyle m_verticalScrollbar; // 0xA8
	[SerializeField] // RVA: 0xDCB040 Offset: 0xDCB040 VA: 0xDCB040
	private GUIStyle m_verticalScrollbarThumb; // 0xB0
	[SerializeField] // RVA: 0xDCB050 Offset: 0xDCB050 VA: 0xDCB050
	private GUIStyle m_verticalScrollbarUpButton; // 0xB8
	[SerializeField] // RVA: 0xDCB060 Offset: 0xDCB060 VA: 0xDCB060
	private GUIStyle m_verticalScrollbarDownButton; // 0xC0
	[SerializeField] // RVA: 0xDCB070 Offset: 0xDCB070 VA: 0xDCB070
	private GUIStyle m_ScrollView; // 0xC8
	[SerializeField] // RVA: 0xDCB080 Offset: 0xDCB080 VA: 0xDCB080
	internal GUIStyle[] m_CustomStyles; // 0xD0
	[SerializeField] // RVA: 0xDCB090 Offset: 0xDCB090 VA: 0xDCB090
	private GUISettings m_Settings; // 0xD8
	internal static GUIStyle ms_Error; // 0x0
	private Dictionary<string, GUIStyle> m_Styles; // 0xE0
	internal static GUISkin.SkinChangedDelegate m_SkinChanged; // 0x8
	internal static GUISkin current; // 0x10

	// Properties
	public Font font { get; set; }
	public GUIStyle box { get; set; }
	public GUIStyle label { get; set; }
	public GUIStyle textField { get; set; }
	public GUIStyle textArea { get; set; }
	public GUIStyle button { get; set; }
	public GUIStyle toggle { get; set; }
	public GUIStyle window { get; set; }
	public GUIStyle horizontalSlider { get; set; }
	public GUIStyle horizontalSliderThumb { get; set; }
	internal GUIStyle horizontalSliderThumbExtent { get; set; }
	public GUIStyle verticalSlider { get; set; }
	public GUIStyle verticalSliderThumb { get; set; }
	internal GUIStyle verticalSliderThumbExtent { get; set; }
	public GUIStyle horizontalScrollbar { get; set; }
	public GUIStyle horizontalScrollbarThumb { get; set; }
	public GUIStyle horizontalScrollbarLeftButton { get; set; }
	public GUIStyle horizontalScrollbarRightButton { get; set; }
	public GUIStyle verticalScrollbar { get; set; }
	public GUIStyle verticalScrollbarThumb { get; set; }
	public GUIStyle verticalScrollbarUpButton { get; set; }
	public GUIStyle verticalScrollbarDownButton { get; set; }
	public GUIStyle scrollView { get; set; }
	public GUIStyle[] customStyles { get; set; }
	public GUISettings settings { get; }
	internal static GUIStyle error { get; }

	// Methods

	// RVA: 0x26801E4 Offset: 0x26801E4 VA: 0x26801E4
	public void .ctor() { }

	// RVA: 0x2680264 Offset: 0x2680264 VA: 0x2680264
	internal void OnEnable() { }

	// RVA: 0x26802E8 Offset: 0x26802E8 VA: 0x26802E8
	internal static void CleanupRoots() { }

	// RVA: 0x26733C4 Offset: 0x26733C4 VA: 0x26733C4
	public Font get_font() { }

	// RVA: 0x2680340 Offset: 0x2680340 VA: 0x2680340
	public void set_font(Font value) { }

	// RVA: 0x2670FE4 Offset: 0x2670FE4 VA: 0x2670FE4
	public GUIStyle get_box() { }

	// RVA: 0x2680468 Offset: 0x2680468 VA: 0x2680468
	public void set_box(GUIStyle value) { }

	// RVA: 0x2670BD0 Offset: 0x2670BD0 VA: 0x2670BD0
	public GUIStyle get_label() { }

	// RVA: 0x2680470 Offset: 0x2680470 VA: 0x2680470
	public void set_label(GUIStyle value) { }

	// RVA: 0x2671C34 Offset: 0x2671C34 VA: 0x2671C34
	public GUIStyle get_textField() { }

	// RVA: 0x2680478 Offset: 0x2680478 VA: 0x2680478
	public void set_textField(GUIStyle value) { }

	// RVA: 0x2680480 Offset: 0x2680480 VA: 0x2680480
	public GUIStyle get_textArea() { }

	// RVA: 0x2680488 Offset: 0x2680488 VA: 0x2680488
	public void set_textArea(GUIStyle value) { }

	// RVA: 0x267142C Offset: 0x267142C VA: 0x267142C
	public GUIStyle get_button() { }

	// RVA: 0x2680490 Offset: 0x2680490 VA: 0x2680490
	public void set_button(GUIStyle value) { }

	// RVA: 0x2678A70 Offset: 0x2678A70 VA: 0x2678A70
	public GUIStyle get_toggle() { }

	// RVA: 0x2680498 Offset: 0x2680498 VA: 0x2680498
	public void set_toggle(GUIStyle value) { }

	// RVA: 0x26804A0 Offset: 0x26804A0 VA: 0x26804A0
	public GUIStyle get_window() { }

	// RVA: 0x26804A8 Offset: 0x26804A8 VA: 0x26804A8
	public void set_window(GUIStyle value) { }

	// RVA: 0x26804B0 Offset: 0x26804B0 VA: 0x26804B0
	public GUIStyle get_horizontalSlider() { }

	// RVA: 0x26804B8 Offset: 0x26804B8 VA: 0x26804B8
	public void set_horizontalSlider(GUIStyle value) { }

	// RVA: 0x26804C0 Offset: 0x26804C0 VA: 0x26804C0
	public GUIStyle get_horizontalSliderThumb() { }

	// RVA: 0x26804C8 Offset: 0x26804C8 VA: 0x26804C8
	public void set_horizontalSliderThumb(GUIStyle value) { }

	// RVA: 0x26804D0 Offset: 0x26804D0 VA: 0x26804D0
	internal GUIStyle get_horizontalSliderThumbExtent() { }

	// RVA: 0x26804D8 Offset: 0x26804D8 VA: 0x26804D8
	internal void set_horizontalSliderThumbExtent(GUIStyle value) { }

	// RVA: 0x26804E0 Offset: 0x26804E0 VA: 0x26804E0
	public GUIStyle get_verticalSlider() { }

	// RVA: 0x26804E8 Offset: 0x26804E8 VA: 0x26804E8
	public void set_verticalSlider(GUIStyle value) { }

	// RVA: 0x26804F0 Offset: 0x26804F0 VA: 0x26804F0
	public GUIStyle get_verticalSliderThumb() { }

	// RVA: 0x26804F8 Offset: 0x26804F8 VA: 0x26804F8
	public void set_verticalSliderThumb(GUIStyle value) { }

	// RVA: 0x2680500 Offset: 0x2680500 VA: 0x2680500
	internal GUIStyle get_verticalSliderThumbExtent() { }

	// RVA: 0x2680508 Offset: 0x2680508 VA: 0x2680508
	internal void set_verticalSliderThumbExtent(GUIStyle value) { }

	// RVA: 0x2675790 Offset: 0x2675790 VA: 0x2675790
	public GUIStyle get_horizontalScrollbar() { }

	// RVA: 0x2680510 Offset: 0x2680510 VA: 0x2680510
	public void set_horizontalScrollbar(GUIStyle value) { }

	// RVA: 0x2680518 Offset: 0x2680518 VA: 0x2680518
	public GUIStyle get_horizontalScrollbarThumb() { }

	// RVA: 0x2680520 Offset: 0x2680520 VA: 0x2680520
	public void set_horizontalScrollbarThumb(GUIStyle value) { }

	// RVA: 0x2680528 Offset: 0x2680528 VA: 0x2680528
	public GUIStyle get_horizontalScrollbarLeftButton() { }

	// RVA: 0x2680530 Offset: 0x2680530 VA: 0x2680530
	public void set_horizontalScrollbarLeftButton(GUIStyle value) { }

	// RVA: 0x2680538 Offset: 0x2680538 VA: 0x2680538
	public GUIStyle get_horizontalScrollbarRightButton() { }

	// RVA: 0x2680540 Offset: 0x2680540 VA: 0x2680540
	public void set_horizontalScrollbarRightButton(GUIStyle value) { }

	// RVA: 0x2675798 Offset: 0x2675798 VA: 0x2675798
	public GUIStyle get_verticalScrollbar() { }

	// RVA: 0x2680548 Offset: 0x2680548 VA: 0x2680548
	public void set_verticalScrollbar(GUIStyle value) { }

	// RVA: 0x2680550 Offset: 0x2680550 VA: 0x2680550
	public GUIStyle get_verticalScrollbarThumb() { }

	// RVA: 0x2680558 Offset: 0x2680558 VA: 0x2680558
	public void set_verticalScrollbarThumb(GUIStyle value) { }

	// RVA: 0x2680560 Offset: 0x2680560 VA: 0x2680560
	public GUIStyle get_verticalScrollbarUpButton() { }

	// RVA: 0x2680568 Offset: 0x2680568 VA: 0x2680568
	public void set_verticalScrollbarUpButton(GUIStyle value) { }

	// RVA: 0x2680570 Offset: 0x2680570 VA: 0x2680570
	public GUIStyle get_verticalScrollbarDownButton() { }

	// RVA: 0x2680578 Offset: 0x2680578 VA: 0x2680578
	public void set_verticalScrollbarDownButton(GUIStyle value) { }

	// RVA: 0x26757A0 Offset: 0x26757A0 VA: 0x26757A0
	public GUIStyle get_scrollView() { }

	// RVA: 0x2680580 Offset: 0x2680580 VA: 0x2680580
	public void set_scrollView(GUIStyle value) { }

	// RVA: 0x2680588 Offset: 0x2680588 VA: 0x2680588
	public GUIStyle[] get_customStyles() { }

	// RVA: 0x2680590 Offset: 0x2680590 VA: 0x2680590
	public void set_customStyles(GUIStyle[] value) { }

	// RVA: 0x267336C Offset: 0x267336C VA: 0x267336C
	public GUISettings get_settings() { }

	// RVA: 0x2680598 Offset: 0x2680598 VA: 0x2680598
	internal static GUIStyle get_error() { }

	// RVA: 0x2680268 Offset: 0x2680268 VA: 0x2680268
	internal void Apply() { }

	// RVA: 0x26806C8 Offset: 0x26806C8 VA: 0x26806C8
	private void BuildStyleCache() { }

	// RVA: 0x2674194 Offset: 0x2674194 VA: 0x2674194
	public GUIStyle GetStyle(string styleName) { }

	// RVA: 0x26814CC Offset: 0x26814CC VA: 0x26814CC
	public GUIStyle FindStyle(string styleName) { }

	// RVA: 0x2670988 Offset: 0x2670988 VA: 0x2670988
	internal void MakeCurrent() { }

	// RVA: 0x2681768 Offset: 0x2681768 VA: 0x2681768
	public IEnumerator GetEnumerator() { }
}

// Namespace: 
