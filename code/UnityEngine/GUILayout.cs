// namespace: UnityEngine
// kind: class
// source: dump.cs lines 287795-287920

public class GUILayout // TypeDefIndex: 4491
{
	// Methods

	// RVA: 0x2677F30 Offset: 0x2677F30 VA: 0x2677F30
	public static void Label(string text, GUILayoutOption[] options) { }

	// RVA: 0x26780BC Offset: 0x26780BC VA: 0x26780BC
	public static void Label(string text, GUIStyle style, GUILayoutOption[] options) { }

	// RVA: 0x2677FE4 Offset: 0x2677FE4 VA: 0x2677FE4
	private static void DoLabel(GUIContent content, GUIStyle style, GUILayoutOption[] options) { }

	// RVA: 0x26781B8 Offset: 0x26781B8 VA: 0x26781B8
	public static void Box(GUIContent content, GUIStyle style, GUILayoutOption[] options) { }

	// RVA: 0x26781BC Offset: 0x26781BC VA: 0x26781BC
	private static void DoBox(GUIContent content, GUIStyle style, GUILayoutOption[] options) { }

	// RVA: 0x2678294 Offset: 0x2678294 VA: 0x2678294
	public static bool Button(string text, GUILayoutOption[] options) { }

	// RVA: 0x2678420 Offset: 0x2678420 VA: 0x2678420
	public static bool Button(GUIContent content, GUILayoutOption[] options) { }

	// RVA: 0x26784A4 Offset: 0x26784A4 VA: 0x26784A4
	public static bool Button(string text, GUIStyle style, GUILayoutOption[] options) { }

	// RVA: 0x2678524 Offset: 0x2678524 VA: 0x2678524
	public static bool Button(GUIContent content, GUIStyle style, GUILayoutOption[] options) { }

	// RVA: 0x2678348 Offset: 0x2678348 VA: 0x2678348
	private static bool DoButton(GUIContent content, GUIStyle style, GUILayoutOption[] options) { }

	// RVA: 0x2678528 Offset: 0x2678528 VA: 0x2678528
	public static string TextField(string text, GUILayoutOption[] options) { }

	// RVA: 0x2678808 Offset: 0x2678808 VA: 0x2678808
	public static string PasswordField(string password, char maskChar, GUILayoutOption[] options) { }

	// RVA: 0x2678898 Offset: 0x2678898 VA: 0x2678898
	public static string PasswordField(string password, char maskChar, int maxLength, GUIStyle style, GUILayoutOption[] options) { }

	// RVA: 0x26785B4 Offset: 0x26785B4 VA: 0x26785B4
	private static string DoTextField(string text, int maxLength, bool multiline, GUIStyle style, GUILayoutOption[] options) { }

	// RVA: 0x26789B4 Offset: 0x26789B4 VA: 0x26789B4
	public static bool Toggle(bool value, string text, GUILayoutOption[] options) { }

	// RVA: 0x2678A78 Offset: 0x2678A78 VA: 0x2678A78
	private static bool DoToggle(bool value, GUIContent content, GUIStyle style, GUILayoutOption[] options) { }

	// RVA: 0x2678B60 Offset: 0x2678B60 VA: 0x2678B60
	public static float HorizontalSlider(float value, float leftValue, float rightValue, GUIStyle slider, GUIStyle thumb, GUILayoutOption[] options) { }

	// RVA: 0x2678B64 Offset: 0x2678B64 VA: 0x2678B64
	private static float DoHorizontalSlider(float value, float leftValue, float rightValue, GUIStyle slider, GUIStyle thumb, GUILayoutOption[] options) { }

	// RVA: 0x2678C9C Offset: 0x2678C9C VA: 0x2678C9C
	public static void Space(float pixels) { }

	// RVA: 0x26790B0 Offset: 0x26790B0 VA: 0x26790B0
	public static void FlexibleSpace() { }

	// RVA: 0x2679408 Offset: 0x2679408 VA: 0x2679408
	public static void BeginHorizontal(GUILayoutOption[] options) { }

	// RVA: 0x2679640 Offset: 0x2679640 VA: 0x2679640
	public static void BeginHorizontal(GUIStyle style, GUILayoutOption[] options) { }

	// RVA: 0x26794A8 Offset: 0x26794A8 VA: 0x26794A8
	public static void BeginHorizontal(GUIContent content, GUIStyle style, GUILayoutOption[] options) { }

	// RVA: 0x267998C Offset: 0x267998C VA: 0x267998C
	public static void EndHorizontal() { }

	// RVA: 0x2679BE0 Offset: 0x2679BE0 VA: 0x2679BE0
	public static void BeginVertical(GUILayoutOption[] options) { }

	// RVA: 0x2679C80 Offset: 0x2679C80 VA: 0x2679C80
	public static void BeginVertical(GUIContent content, GUIStyle style, GUILayoutOption[] options) { }

	// RVA: 0x2679E1C Offset: 0x2679E1C VA: 0x2679E1C
	public static void EndVertical() { }

	// RVA: 0x2679E78 Offset: 0x2679E78 VA: 0x2679E78
	public static void BeginArea(Rect screenRect) { }

	// RVA: 0x267A170 Offset: 0x267A170 VA: 0x267A170
	public static void BeginArea(Rect screenRect, GUIStyle style) { }

	// RVA: 0x2679F40 Offset: 0x2679F40 VA: 0x2679F40
	public static void BeginArea(Rect screenRect, GUIContent content, GUIStyle style) { }

	// RVA: 0x267A4A4 Offset: 0x267A4A4 VA: 0x267A4A4
	public static void EndArea() { }

	// RVA: 0x267A630 Offset: 0x267A630 VA: 0x267A630
	public static Vector2 BeginScrollView(Vector2 scrollPosition, GUILayoutOption[] options) { }

	// RVA: 0x267A6EC Offset: 0x267A6EC VA: 0x267A6EC
	public static Vector2 BeginScrollView(Vector2 scrollPosition, bool alwaysShowHorizontal, bool alwaysShowVertical, GUIStyle horizontalScrollbar, GUIStyle verticalScrollbar, GUIStyle background, GUILayoutOption[] options) { }

	// RVA: 0x267A968 Offset: 0x267A968 VA: 0x267A968
	public static void EndScrollView() { }

	// RVA: 0x267A970 Offset: 0x267A970 VA: 0x267A970
	internal static void EndScrollView(bool handleScrollWheel) { }

	// RVA: 0x26770FC Offset: 0x26770FC VA: 0x26770FC
	public static GUILayoutOption Width(float width) { }

	// RVA: 0x267718C Offset: 0x267718C VA: 0x267718C
	public static GUILayoutOption Height(float height) { }

	// RVA: 0x267AA34 Offset: 0x267AA34 VA: 0x267AA34
	public static GUILayoutOption MinHeight(float minHeight) { }

	// RVA: 0x2679370 Offset: 0x2679370 VA: 0x2679370
	public static GUILayoutOption ExpandWidth(bool expand) { }

	// RVA: 0x26792D8 Offset: 0x26792D8 VA: 0x26792D8
	public static GUILayoutOption ExpandHeight(bool expand) { }
}

// Namespace: UnityEngine
