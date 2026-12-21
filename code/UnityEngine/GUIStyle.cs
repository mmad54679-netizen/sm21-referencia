// namespace: UnityEngine
// kind: class
// source: dump.cs lines 288457-288810

public sealed class GUIStyle // TypeDefIndex: 4501
{
	// Fields
	internal IntPtr m_Ptr; // 0x10
	private GUIStyleState m_Normal; // 0x18
	private GUIStyleState m_Hover; // 0x20
	private GUIStyleState m_Active; // 0x28
	private GUIStyleState m_Focused; // 0x30
	private GUIStyleState m_OnNormal; // 0x38
	private GUIStyleState m_OnHover; // 0x40
	private GUIStyleState m_OnActive; // 0x48
	private GUIStyleState m_OnFocused; // 0x50
	private RectOffset m_Border; // 0x58
	private RectOffset m_Padding; // 0x60
	private RectOffset m_Margin; // 0x68
	private RectOffset m_Overflow; // 0x70
	private string m_Name; // 0x78
	internal static bool showKeyboardFocus; // 0x0
	private static GUIStyle s_None; // 0x8

	// Properties
	[NativePropertyAttribute] // RVA: 0xDCC9E4 Offset: 0xDCC9E4 VA: 0xDCC9E4
	internal string rawName { get; set; }
	[NativePropertyAttribute] // RVA: 0xDCCA24 Offset: 0xDCCA24 VA: 0xDCCA24
	public Font font { get; }
	[NativePropertyAttribute] // RVA: 0xDCCA64 Offset: 0xDCCA64 VA: 0xDCCA64
	public ImagePosition imagePosition { get; set; }
	[NativePropertyAttribute] // RVA: 0xDCCAA4 Offset: 0xDCCAA4 VA: 0xDCCAA4
	public TextAnchor alignment { set; }
	[NativePropertyAttribute] // RVA: 0xDCCAE4 Offset: 0xDCCAE4 VA: 0xDCCAE4
	public bool wordWrap { get; set; }
	[NativePropertyAttribute] // RVA: 0xDCCB24 Offset: 0xDCCB24 VA: 0xDCCB24
	public TextClipping clipping { set; }
	[NativePropertyAttribute] // RVA: 0xDCCB64 Offset: 0xDCCB64 VA: 0xDCCB64
	public Vector2 contentOffset { get; set; }
	[NativePropertyAttribute] // RVA: 0xDCCBA4 Offset: 0xDCCBA4 VA: 0xDCCBA4
	public float fixedWidth { get; set; }
	[NativePropertyAttribute] // RVA: 0xDCCBE4 Offset: 0xDCCBE4 VA: 0xDCCBE4
	public float fixedHeight { get; set; }
	[NativePropertyAttribute] // RVA: 0xDCCC24 Offset: 0xDCCC24 VA: 0xDCCC24
	public bool stretchWidth { get; set; }
	[NativePropertyAttribute] // RVA: 0xDCCC64 Offset: 0xDCCC64 VA: 0xDCCC64
	public bool stretchHeight { get; set; }
	[NativePropertyAttribute] // RVA: 0xDCCCA4 Offset: 0xDCCCA4 VA: 0xDCCCA4
	public int fontSize { set; }
	[NativePropertyAttribute] // RVA: 0xDCCCE4 Offset: 0xDCCCE4 VA: 0xDCCCE4
	public FontStyle fontStyle { set; }
	[NativePropertyAttribute] // RVA: 0xDCCD24 Offset: 0xDCCD24 VA: 0xDCCD24
	internal Vector2 Internal_clipOffset { set; }
	public string name { get; set; }
	public GUIStyleState normal { get; }
	public GUIStyleState active { get; }
	public RectOffset border { set; }
	public RectOffset margin { get; set; }
	public RectOffset padding { get; set; }
	public float lineHeight { get; }
	public static GUIStyle none { get; }
	public bool isHeightDependantOnWidth { get; }

	// Methods

	// RVA: 0x26819E4 Offset: 0x26819E4 VA: 0x26819E4
	internal string get_rawName() { }

	// RVA: 0x2681A24 Offset: 0x2681A24 VA: 0x2681A24
	internal void set_rawName(string value) { }

	// RVA: 0x2673384 Offset: 0x2673384 VA: 0x2673384
	public Font get_font() { }

	// RVA: 0x2681A74 Offset: 0x2681A74 VA: 0x2681A74
	public ImagePosition get_imagePosition() { }

	// RVA: 0x2681AB4 Offset: 0x2681AB4 VA: 0x2681AB4
	public void set_imagePosition(ImagePosition value) { }

	// RVA: 0x2681B04 Offset: 0x2681B04 VA: 0x2681B04
	public void set_alignment(TextAnchor value) { }

	// RVA: 0x2681B54 Offset: 0x2681B54 VA: 0x2681B54
	public bool get_wordWrap() { }

	// RVA: 0x2681B94 Offset: 0x2681B94 VA: 0x2681B94
	public void set_wordWrap(bool value) { }

	// RVA: 0x2681BE4 Offset: 0x2681BE4 VA: 0x2681BE4
	public void set_clipping(TextClipping value) { }

	// RVA: 0x2681C34 Offset: 0x2681C34 VA: 0x2681C34
	public Vector2 get_contentOffset() { }

	// RVA: 0x2681CDC Offset: 0x2681CDC VA: 0x2681CDC
	public void set_contentOffset(Vector2 value) { }

	// RVA: 0x26750C0 Offset: 0x26750C0 VA: 0x26750C0
	public float get_fixedWidth() { }

	// RVA: 0x2681D80 Offset: 0x2681D80 VA: 0x2681D80
	public void set_fixedWidth(float value) { }

	// RVA: 0x2675100 Offset: 0x2675100 VA: 0x2675100
	public float get_fixedHeight() { }

	// RVA: 0x2681DD0 Offset: 0x2681DD0 VA: 0x2681DD0
	public void set_fixedHeight(float value) { }

	// RVA: 0x267AFC0 Offset: 0x267AFC0 VA: 0x267AFC0
	public bool get_stretchWidth() { }

	// RVA: 0x267FABC Offset: 0x267FABC VA: 0x267FABC
	public void set_stretchWidth(bool value) { }

	// RVA: 0x267B000 Offset: 0x267B000 VA: 0x267B000
	public bool get_stretchHeight() { }

	// RVA: 0x26813C4 Offset: 0x26813C4 VA: 0x26813C4
	public void set_stretchHeight(bool value) { }

	// RVA: 0x2681E20 Offset: 0x2681E20 VA: 0x2681E20
	public void set_fontSize(int value) { }

	// RVA: 0x2681E70 Offset: 0x2681E70 VA: 0x2681E70
	public void set_fontStyle(FontStyle value) { }

	// RVA: 0x2681EC0 Offset: 0x2681EC0 VA: 0x2681EC0
	internal void set_Internal_clipOffset(Vector2 value) { }

	[FreeFunctionAttribute] // RVA: 0xDCBAE0 Offset: 0xDCBAE0 VA: 0xDCBAE0
	// RVA: 0x2681F64 Offset: 0x2681F64 VA: 0x2681F64
	private static IntPtr Internal_Create(GUIStyle self) { }

	[FreeFunctionAttribute] // RVA: 0xDCBB24 Offset: 0xDCBB24 VA: 0xDCBB24
	// RVA: 0x2681FA4 Offset: 0x2681FA4 VA: 0x2681FA4
	private static IntPtr Internal_Copy(GUIStyle self, GUIStyle other) { }

	[FreeFunctionAttribute] // RVA: 0xDCBB68 Offset: 0xDCBB68 VA: 0xDCBB68
	// RVA: 0x2681FF4 Offset: 0x2681FF4 VA: 0x2681FF4
	private static void Internal_Destroy(IntPtr self) { }

	[FreeFunctionAttribute] // RVA: 0xDCBBAC Offset: 0xDCBBAC VA: 0xDCBBAC
	// RVA: 0x2682034 Offset: 0x2682034 VA: 0x2682034
	private IntPtr GetStyleStatePtr(int idx) { }

	[FreeFunctionAttribute] // RVA: 0xDCBBF4 Offset: 0xDCBBF4 VA: 0xDCBBF4
	// RVA: 0x2682084 Offset: 0x2682084 VA: 0x2682084
	private IntPtr GetRectOffsetPtr(int idx) { }

	[FreeFunctionAttribute] // RVA: 0xDCBC38 Offset: 0xDCBC38 VA: 0xDCBC38
	// RVA: 0x26820D4 Offset: 0x26820D4 VA: 0x26820D4
	private void AssignRectOffset(int idx, IntPtr srcRectOffset) { }

	[FreeFunctionAttribute] // RVA: 0xDCBC7C Offset: 0xDCBC7C VA: 0xDCBC7C
	// RVA: 0x268212C Offset: 0x268212C VA: 0x268212C
	private static float Internal_GetLineHeight(IntPtr target) { }

	[FreeFunctionAttribute] // RVA: 0xDCBCB8 Offset: 0xDCBCB8 VA: 0xDCBCB8
	// RVA: 0x268216C Offset: 0x268216C VA: 0x268216C
	private void Internal_Draw(Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus) { }

	[FreeFunctionAttribute] // RVA: 0xDCBCFC Offset: 0xDCBCFC VA: 0xDCBCFC
	// RVA: 0x268228C Offset: 0x268228C VA: 0x268228C
	private void Internal_Draw2(Rect position, GUIContent content, int controlID, bool on) { }

	[FreeFunctionAttribute] // RVA: 0xDCBD40 Offset: 0xDCBD40 VA: 0xDCBD40
	// RVA: 0x268237C Offset: 0x268237C VA: 0x268237C
	private void Internal_DrawCursor(Rect position, GUIContent content, int pos, Color cursorColor) { }

	[FreeFunctionAttribute] // RVA: 0xDCBD84 Offset: 0xDCBD84 VA: 0xDCBD84
	// RVA: 0x2682468 Offset: 0x2682468 VA: 0x2682468
	private void Internal_DrawWithTextSelection(Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus, bool drawSelectionAsComposition, int cursorFirst, int cursorLast, Color cursorColor, Color selectionColor) { }

	[FreeFunctionAttribute] // RVA: 0xDCBDC8 Offset: 0xDCBDC8 VA: 0xDCBDC8
	// RVA: 0x26825FC Offset: 0x26825FC VA: 0x26825FC
	internal Vector2 Internal_GetCursorPixelPosition(Rect position, GUIContent content, int cursorStringIndex) { }

	[FreeFunctionAttribute] // RVA: 0xDCBE0C Offset: 0xDCBE0C VA: 0xDCBE0C
	// RVA: 0x26826E8 Offset: 0x26826E8 VA: 0x26826E8
	internal int Internal_GetCursorStringIndex(Rect position, GUIContent content, Vector2 cursorPixelPosition) { }

	[FreeFunctionAttribute] // RVA: 0xDCBE50 Offset: 0xDCBE50 VA: 0xDCBE50
	// RVA: 0x26827C0 Offset: 0x26827C0 VA: 0x26827C0
	internal string Internal_GetSelectedRenderedText(Rect localPosition, GUIContent mContent, int selectIndex, int cursorIndex) { }

	[FreeFunctionAttribute] // RVA: 0xDCBE94 Offset: 0xDCBE94 VA: 0xDCBE94
	// RVA: 0x26828B0 Offset: 0x26828B0 VA: 0x26828B0
	internal Vector2 Internal_CalcSize(GUIContent content) { }

	[FreeFunctionAttribute] // RVA: 0xDCBED8 Offset: 0xDCBED8 VA: 0xDCBED8
	// RVA: 0x2682968 Offset: 0x2682968 VA: 0x2682968
	internal Vector2 Internal_CalcSizeWithConstraints(GUIContent content, Vector2 maxSize) { }

	[FreeFunctionAttribute] // RVA: 0xDCBF1C Offset: 0xDCBF1C VA: 0xDCBF1C
	// RVA: 0x2682A3C Offset: 0x2682A3C VA: 0x2682A3C
	private float Internal_CalcHeight(GUIContent content, float width) { }

	[FreeFunctionAttribute] // RVA: 0xDCBF60 Offset: 0xDCBF60 VA: 0xDCBF60
	// RVA: 0x2682A9C Offset: 0x2682A9C VA: 0x2682A9C
	private Vector2 Internal_CalcMinMaxWidth(GUIContent content) { }

	[FreeFunctionAttribute] // RVA: 0xDCBFA4 Offset: 0xDCBFA4 VA: 0xDCBFA4
	// RVA: 0x2673BB0 Offset: 0x2673BB0 VA: 0x2673BB0
	internal static void SetMouseTooltip(string tooltip, Rect screenRect) { }

	[FreeFunctionAttribute] // RVA: 0xDCBFE0 Offset: 0xDCBFE0 VA: 0xDCBFE0
	// RVA: 0x2682BA4 Offset: 0x2682BA4 VA: 0x2682BA4
	private static float Internal_GetCursorFlashOffset() { }

	[FreeFunctionAttribute] // RVA: 0xDCC01C Offset: 0xDCC01C VA: 0xDCC01C
	// RVA: 0x2680428 Offset: 0x2680428 VA: 0x2680428
	internal static void SetDefaultFont(Font font) { }

	// RVA: 0x267FA24 Offset: 0x267FA24 VA: 0x267FA24
	public void .ctor() { }

	// RVA: 0x2682BD8 Offset: 0x2682BD8 VA: 0x2682BD8
	public void .ctor(GUIStyle other) { }

	// RVA: 0x2682CC0 Offset: 0x2682CC0 VA: 0x2682CC0 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2674144 Offset: 0x2674144 VA: 0x2674144
	public string get_name() { }

	// RVA: 0x2680674 Offset: 0x2680674 VA: 0x2680674
	public void set_name(string value) { }

	// RVA: 0x2681414 Offset: 0x2681414 VA: 0x2681414
	public GUIStyleState get_normal() { }

	// RVA: 0x2682E2C Offset: 0x2682E2C VA: 0x2682E2C
	public GUIStyleState get_active() { }

	// RVA: 0x2682E8C Offset: 0x2682E8C VA: 0x2682E8C
	public void set_border(RectOffset value) { }

	// RVA: 0x26765B8 Offset: 0x26765B8 VA: 0x26765B8
	public RectOffset get_margin() { }

	// RVA: 0x2682EE8 Offset: 0x2682EE8 VA: 0x2682EE8
	public void set_margin(RectOffset value) { }

	// RVA: 0x267C964 Offset: 0x267C964 VA: 0x267C964
	public RectOffset get_padding() { }

	// RVA: 0x2682F44 Offset: 0x2682F44 VA: 0x2682F44
	public void set_padding(RectOffset value) { }

	// RVA: 0x2682FA0 Offset: 0x2682FA0 VA: 0x2682FA0
	public float get_lineHeight() { }

	// RVA: 0x2676668 Offset: 0x2676668 VA: 0x2676668
	public void Draw(Rect position, bool isHover, bool isActive, bool on, bool hasKeyboardFocus) { }

	// RVA: 0x2673B40 Offset: 0x2673B40 VA: 0x2673B40
	public void Draw(Rect position, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus) { }

	// RVA: 0x267556C Offset: 0x267556C VA: 0x267556C
	public void Draw(Rect position, GUIContent content, int controlID) { }

	// RVA: 0x2673358 Offset: 0x2673358 VA: 0x2673358
	public void Draw(Rect position, GUIContent content, int controlID, bool on) { }

	// RVA: 0x2671294 Offset: 0x2671294 VA: 0x2671294
	public void Draw(Rect position, GUIContent content, int controlID, bool on, bool hover) { }

	// RVA: 0x26830CC Offset: 0x26830CC VA: 0x26830CC
	private void Draw(Rect position, GUIContent content, int controlId, bool isHover, bool isActive, bool on, bool hasKeyboardFocus) { }

	// RVA: 0x2683198 Offset: 0x2683198 VA: 0x2683198
	public void DrawCursor(Rect position, GUIContent content, int controlID, int character) { }

	// RVA: 0x26833F4 Offset: 0x26833F4 VA: 0x26833F4
	internal void DrawWithTextSelection(Rect position, GUIContent content, bool isActive, bool hasKeyboardFocus, int firstSelectedCharacter, int lastSelectedCharacter, bool drawSelectionAsComposition, Color selectionColor) { }

	// RVA: 0x2683654 Offset: 0x2683654 VA: 0x2683654
	internal void DrawWithTextSelection(Rect position, GUIContent content, int controlID, int firstSelectedCharacter, int lastSelectedCharacter, bool drawSelectionAsComposition) { }

	// RVA: 0x26837DC Offset: 0x26837DC VA: 0x26837DC
	public void DrawWithTextSelection(Rect position, GUIContent content, int controlID, int firstSelectedCharacter, int lastSelectedCharacter) { }

	// RVA: 0x26754CC Offset: 0x26754CC VA: 0x26754CC
	public static GUIStyle get_none() { }

	// RVA: 0x26837E4 Offset: 0x26837E4 VA: 0x26837E4
	public Vector2 GetCursorPixelPosition(Rect position, GUIContent content, int cursorStringIndex) { }

	// RVA: 0x26837E8 Offset: 0x26837E8 VA: 0x26837E8
	public int GetCursorStringIndex(Rect position, GUIContent content, Vector2 cursorPixelPosition) { }

	// RVA: 0x26837EC Offset: 0x26837EC VA: 0x26837EC
	public Vector2 CalcSize(GUIContent content) { }

	// RVA: 0x267F700 Offset: 0x267F700 VA: 0x267F700
	internal Vector2 CalcSizeWithConstraints(GUIContent content, Vector2 constraints) { }

	// RVA: 0x26837F0 Offset: 0x26837F0 VA: 0x26837F0
	public float CalcHeight(GUIContent content, float width) { }

	// RVA: 0x267F578 Offset: 0x267F578 VA: 0x267F578
	public bool get_isHeightDependantOnWidth() { }

	// RVA: 0x2683850 Offset: 0x2683850 VA: 0x2683850
	public void CalcMinMaxWidth(GUIContent content, out float minWidth, out float maxWidth) { }

	// RVA: 0x268387C Offset: 0x268387C VA: 0x268387C Slot: 3
	public override string ToString() { }

	// RVA: 0x268396C Offset: 0x268396C VA: 0x268396C
	private static void .cctor() { }

	// RVA: 0x2681C8C Offset: 0x2681C8C VA: 0x2681C8C
	private void get_contentOffset_Injected(out Vector2 ret) { }

	// RVA: 0x2681D30 Offset: 0x2681D30 VA: 0x2681D30
	private void set_contentOffset_Injected(ref Vector2 value) { }

	// RVA: 0x2681F14 Offset: 0x2681F14 VA: 0x2681F14
	private void set_Internal_clipOffset_Injected(ref Vector2 value) { }

	// RVA: 0x2682204 Offset: 0x2682204 VA: 0x2682204
	private void Internal_Draw_Injected(ref Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus) { }

	// RVA: 0x268230C Offset: 0x268230C VA: 0x268230C
	private void Internal_Draw2_Injected(ref Rect position, GUIContent content, int controlID, bool on) { }

	// RVA: 0x26823F8 Offset: 0x26823F8 VA: 0x26823F8
	private void Internal_DrawCursor_Injected(ref Rect position, GUIContent content, int pos, ref Color cursorColor) { }

	// RVA: 0x268253C Offset: 0x268253C VA: 0x268253C
	private void Internal_DrawWithTextSelection_Injected(ref Rect screenRect, GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus, bool drawSelectionAsComposition, int cursorFirst, int cursorLast, ref Color cursorColor, ref Color selectionColor) { }

	// RVA: 0x2682678 Offset: 0x2682678 VA: 0x2682678
	private void Internal_GetCursorPixelPosition_Injected(ref Rect position, GUIContent content, int cursorStringIndex, out Vector2 ret) { }

	// RVA: 0x2682758 Offset: 0x2682758 VA: 0x2682758
	private int Internal_GetCursorStringIndex_Injected(ref Rect position, GUIContent content, ref Vector2 cursorPixelPosition) { }

	// RVA: 0x2682840 Offset: 0x2682840 VA: 0x2682840
	private string Internal_GetSelectedRenderedText_Injected(ref Rect localPosition, GUIContent mContent, int selectIndex, int cursorIndex) { }

	// RVA: 0x2682910 Offset: 0x2682910 VA: 0x2682910
	private void Internal_CalcSize_Injected(GUIContent content, out Vector2 ret) { }

	// RVA: 0x26829D4 Offset: 0x26829D4 VA: 0x26829D4
	private void Internal_CalcSizeWithConstraints_Injected(GUIContent content, ref Vector2 maxSize, out Vector2 ret) { }

	// RVA: 0x2682AFC Offset: 0x2682AFC VA: 0x2682AFC
	private void Internal_CalcMinMaxWidth_Injected(GUIContent content, out Vector2 ret) { }

	// RVA: 0x2682B54 Offset: 0x2682B54 VA: 0x2682B54
	private static void SetMouseTooltip_Injected(string tooltip, ref Rect screenRect) { }
}

// Namespace: UnityEngine
