// namespace: UnityEngine
// kind: class
// source: dump.cs lines 287425-287663

public class GUI // TypeDefIndex: 4486
{
	// Fields
	private static int s_ScrollControlId; // 0x0
	private static int s_HotTextField; // 0x4
	private static readonly int s_BoxHash; // 0x8
	private static readonly int s_ButonHash; // 0xC
	private static readonly int s_RepeatButtonHash; // 0x10
	private static readonly int s_ToggleHash; // 0x14
	private static readonly int s_ButtonGridHash; // 0x18
	private static readonly int s_SliderHash; // 0x1C
	private static readonly int s_BeginGroupHash; // 0x20
	private static readonly int s_ScrollviewHash; // 0x24
	[CompilerGeneratedAttribute] // RVA: 0xDCAD48 Offset: 0xDCAD48 VA: 0xDCAD48
	[DebuggerBrowsableAttribute] // RVA: 0xDCAD48 Offset: 0xDCAD48 VA: 0xDCAD48
	private static int <scrollTroughSide>k__BackingField; // 0x28
	[DebuggerBrowsableAttribute] // RVA: 0xDCAD84 Offset: 0xDCAD84 VA: 0xDCAD84
	[CompilerGeneratedAttribute] // RVA: 0xDCAD84 Offset: 0xDCAD84 VA: 0xDCAD84
	private static DateTime <nextScrollStepTime>k__BackingField; // 0x30
	private static GUISkin s_Skin; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xDCADC0 Offset: 0xDCADC0 VA: 0xDCADC0
	[DebuggerBrowsableAttribute] // RVA: 0xDCADC0 Offset: 0xDCADC0 VA: 0xDCADC0
	private static GenericStack <scrollViewStates>k__BackingField; // 0x40

	// Properties
	public static Color color { get; set; }
	public static Color backgroundColor { set; }
	public static bool changed { get; set; }
	public static bool enabled { get; set; }
	internal static bool usePageScrollbars { get; }
	internal static int scrollTroughSide { get; set; }
	internal static DateTime nextScrollStepTime { get; set; }
	public static GUISkin skin { get; set; }
	internal static GenericStack scrollViewStates { get; }

	// Methods

	// RVA: 0x266FDE4 Offset: 0x266FDE4 VA: 0x266FDE4
	public static Color get_color() { }

	// RVA: 0x266FEBC Offset: 0x266FEBC VA: 0x266FEBC
	public static void set_color(Color value) { }

	// RVA: 0x266FF90 Offset: 0x266FF90 VA: 0x266FF90
	public static void set_backgroundColor(Color value) { }

	// RVA: 0x2670064 Offset: 0x2670064 VA: 0x2670064
	public static bool get_changed() { }

	// RVA: 0x2670098 Offset: 0x2670098 VA: 0x2670098
	public static void set_changed(bool value) { }

	// RVA: 0x26700D8 Offset: 0x26700D8 VA: 0x26700D8
	public static bool get_enabled() { }

	// RVA: 0x267010C Offset: 0x267010C VA: 0x267010C
	public static void set_enabled(bool value) { }

	// RVA: 0x267014C Offset: 0x267014C VA: 0x267014C
	internal static bool get_usePageScrollbars() { }

	// RVA: 0x2670180 Offset: 0x2670180 VA: 0x2670180
	internal static void GrabMouseControl(int id) { }

	// RVA: 0x26701C0 Offset: 0x26701C0 VA: 0x26701C0
	internal static bool HasMouseControl(int id) { }

	// RVA: 0x2670200 Offset: 0x2670200 VA: 0x2670200
	internal static void ReleaseMouseControl() { }

	[FreeFunctionAttribute] // RVA: 0xDCB6F4 Offset: 0xDCB6F4 VA: 0xDCB6F4
	// RVA: 0x2670234 Offset: 0x2670234 VA: 0x2670234
	public static void SetNextControlName(string name) { }

	[FreeFunctionAttribute] // RVA: 0xDCB72C Offset: 0xDCB72C VA: 0xDCB72C
	// RVA: 0x2670274 Offset: 0x2670274 VA: 0x2670274
	public static void FocusControl(string name) { }

	// RVA: 0x26702B4 Offset: 0x26702B4 VA: 0x26702B4
	internal static void InternalRepaintEditorWindow() { }

	// RVA: 0x26702E8 Offset: 0x26702E8 VA: 0x26702E8
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xDCB764 Offset: 0xDCB764 VA: 0xDCB764
	// RVA: 0x2670524 Offset: 0x2670524 VA: 0x2670524
	internal static int get_scrollTroughSide() { }

	[CompilerGeneratedAttribute] // RVA: 0xDCB774 Offset: 0xDCB774 VA: 0xDCB774
	// RVA: 0x267058C Offset: 0x267058C VA: 0x267058C
	internal static void set_scrollTroughSide(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDCB784 Offset: 0xDCB784 VA: 0xDCB784
	// RVA: 0x26705F8 Offset: 0x26705F8 VA: 0x26705F8
	internal static DateTime get_nextScrollStepTime() { }

	[CompilerGeneratedAttribute] // RVA: 0xDCB794 Offset: 0xDCB794 VA: 0xDCB794
	// RVA: 0x2670660 Offset: 0x2670660 VA: 0x2670660
	internal static void set_nextScrollStepTime(DateTime value) { }

	// RVA: 0x26706CC Offset: 0x26706CC VA: 0x26706CC
	public static void set_skin(GUISkin value) { }

	// RVA: 0x2670888 Offset: 0x2670888 VA: 0x2670888
	public static GUISkin get_skin() { }

	// RVA: 0x26707D8 Offset: 0x26707D8 VA: 0x26707D8
	internal static void DoSetSkin(GUISkin newSkin) { }

	// RVA: 0x2670A50 Offset: 0x2670A50 VA: 0x2670A50
	public static void Label(Rect position, string text) { }

	// RVA: 0x2670C80 Offset: 0x2670C80 VA: 0x2670C80
	public static void Label(Rect position, string text, GUIStyle style) { }

	// RVA: 0x2670BD8 Offset: 0x2670BD8 VA: 0x2670BD8
	public static void Label(Rect position, GUIContent content, GUIStyle style) { }

	// RVA: 0x2670F08 Offset: 0x2670F08 VA: 0x2670F08
	public static void Box(Rect position, string text) { }

	// RVA: 0x2671190 Offset: 0x2671190 VA: 0x2671190
	public static void Box(Rect position, string text, GUIStyle style) { }

	// RVA: 0x2670FEC Offset: 0x2670FEC VA: 0x2670FEC
	public static void Box(Rect position, GUIContent content, GUIStyle style) { }

	// RVA: 0x2671350 Offset: 0x2671350 VA: 0x2671350
	public static bool Button(Rect position, string text) { }

	// RVA: 0x2671434 Offset: 0x2671434 VA: 0x2671434
	public static bool Button(Rect position, GUIContent content, GUIStyle style) { }

	// RVA: 0x2671564 Offset: 0x2671564 VA: 0x2671564
	internal static bool Button(Rect position, int id, GUIContent content, GUIStyle style) { }

	// RVA: 0x2671738 Offset: 0x2671738 VA: 0x2671738
	private static bool DoRepeatButton(Rect position, GUIContent content, GUIStyle style, FocusType focusType) { }

	// RVA: 0x2671B1C Offset: 0x2671B1C VA: 0x2671B1C
	public static string TextField(Rect position, string text) { }

	// RVA: 0x2671D0C Offset: 0x2671D0C VA: 0x2671D0C
	public static string TextField(Rect position, string text, GUIStyle style) { }

	// RVA: 0x2671E1C Offset: 0x2671E1C VA: 0x2671E1C
	public static string PasswordField(Rect position, string password, char maskChar, int maxLength, GUIStyle style) { }

	// RVA: 0x26720E4 Offset: 0x26720E4 VA: 0x26720E4
	internal static string PasswordFieldGetStrToShow(string password, char maskChar) { }

	// RVA: 0x2671C3C Offset: 0x2671C3C VA: 0x2671C3C
	internal static void DoTextField(Rect position, int id, GUIContent content, bool multiline, int maxLength, GUIStyle style) { }

	// RVA: 0x2672500 Offset: 0x2672500 VA: 0x2672500
	internal static void DoTextField(Rect position, int id, GUIContent content, bool multiline, int maxLength, GUIStyle style, string secureText) { }

	// RVA: 0x2672244 Offset: 0x2672244 VA: 0x2672244
	internal static void DoTextField(Rect position, int id, GUIContent content, bool multiline, int maxLength, GUIStyle style, string secureText, char maskChar) { }

	// RVA: 0x2672654 Offset: 0x2672654 VA: 0x2672654
	private static void HandleTextFieldEventForTouchscreen(Rect position, int id, GUIContent content, bool multiline, int maxLength, GUIStyle style, string secureText, char maskChar, TextEditor editor) { }

	// RVA: 0x2672A90 Offset: 0x2672A90 VA: 0x2672A90
	private static void HandleTextFieldEventForDesktop(Rect position, int id, GUIContent content, bool multiline, int maxLength, GUIStyle style, TextEditor editor) { }

	// RVA: 0x2673440 Offset: 0x2673440 VA: 0x2673440
	public static bool Toggle(Rect position, bool value, GUIContent content, GUIStyle style) { }

	// RVA: 0x2673644 Offset: 0x2673644 VA: 0x2673644
	private static bool DoControl(Rect position, int id, bool on, bool hover, GUIContent content, GUIStyle style) { }

	// RVA: 0x2670D54 Offset: 0x2670D54 VA: 0x2670D54
	private static void DoLabel(Rect position, GUIContent content, GUIStyle style) { }

	// RVA: 0x2673514 Offset: 0x2673514 VA: 0x2673514
	internal static bool DoToggle(Rect position, int id, bool value, GUIContent content, GUIStyle style) { }

	// RVA: 0x2671614 Offset: 0x2671614 VA: 0x2671614
	internal static bool DoButton(Rect position, int id, GUIContent content, GUIStyle style) { }

	// RVA: 0x2673C4C Offset: 0x2673C4C VA: 0x2673C4C
	public static float HorizontalSlider(Rect position, float value, float leftValue, float rightValue, GUIStyle slider, GUIStyle thumb) { }

	// RVA: 0x2673D28 Offset: 0x2673D28 VA: 0x2673D28
	public static float Slider(Rect position, float value, float size, float start, float end, GUIStyle slider, GUIStyle thumb, bool horiz, int id, GUIStyle thumbExtent) { }

	// RVA: 0x2673F20 Offset: 0x2673F20 VA: 0x2673F20
	public static float HorizontalScrollbar(Rect position, float value, float size, float leftValue, float rightValue, GUIStyle style) { }

	// RVA: 0x2674B58 Offset: 0x2674B58 VA: 0x2674B58
	internal static bool ScrollerRepeatButton(int scrollerID, Rect rect, GUIStyle style) { }

	// RVA: 0x2674E9C Offset: 0x2674E9C VA: 0x2674E9C
	public static float VerticalScrollbar(Rect position, float value, float size, float topValue, float bottomValue, GUIStyle style) { }

	// RVA: 0x2674454 Offset: 0x2674454 VA: 0x2674454
	internal static float Scroller(Rect position, float value, float size, float leftValue, float rightValue, GUIStyle slider, GUIStyle thumb, GUIStyle leftButton, GUIStyle rightButton, bool horiz) { }

	// RVA: 0x2675140 Offset: 0x2675140 VA: 0x2675140
	public static void BeginGroup(Rect position, GUIContent content, GUIStyle style) { }

	// RVA: 0x2675224 Offset: 0x2675224 VA: 0x2675224
	internal static void BeginGroup(Rect position, GUIContent content, GUIStyle style, Vector2 scrollOffset) { }

	// RVA: 0x26755C8 Offset: 0x26755C8 VA: 0x26755C8
	public static void EndGroup() { }

	[CompilerGeneratedAttribute] // RVA: 0xDCB7A4 Offset: 0xDCB7A4 VA: 0xDCB7A4
	// RVA: 0x2675634 Offset: 0x2675634 VA: 0x2675634
	internal static GenericStack get_scrollViewStates() { }

	// RVA: 0x267569C Offset: 0x267569C VA: 0x267569C
	public static Vector2 BeginScrollView(Rect position, Vector2 scrollPosition, Rect viewRect) { }

	// RVA: 0x26757A8 Offset: 0x26757A8 VA: 0x26757A8
	internal static Vector2 BeginScrollView(Rect position, Vector2 scrollPosition, Rect viewRect, bool alwaysShowHorizontal, bool alwaysShowVertical, GUIStyle horizontalScrollbar, GUIStyle verticalScrollbar, GUIStyle background) { }

	// RVA: 0x2676738 Offset: 0x2676738 VA: 0x2676738
	public static void EndScrollView() { }

	// RVA: 0x2676798 Offset: 0x2676798 VA: 0x2676798
	public static void EndScrollView(bool handleScrollWheel) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDCB7B4 Offset: 0xDCB7B4 VA: 0xDCB7B4
	// RVA: 0x2676C2C Offset: 0x2676C2C VA: 0x2676C2C
	internal static void CallWindowDelegate(GUI.WindowFunction func, int id, int instanceID, GUISkin _skin, int forceRect, float width, float height, GUIStyle style) { }

	// RVA: 0x266FE7C Offset: 0x266FE7C VA: 0x266FE7C
	private static void get_color_Injected(out Color ret) { }

	// RVA: 0x266FF50 Offset: 0x266FF50 VA: 0x266FF50
	private static void set_color_Injected(ref Color value) { }

	// RVA: 0x2670024 Offset: 0x2670024 VA: 0x2670024
	private static void set_backgroundColor_Injected(ref Color value) { }
}

// Namespace: 
