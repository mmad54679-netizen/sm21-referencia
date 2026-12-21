// namespace: UnityEngine
// kind: class
// source: dump.cs lines 287956-288039

public class GUILayoutUtility // TypeDefIndex: 4494
{
	// Fields
	private static readonly Dictionary<int, GUILayoutUtility.LayoutCache> s_StoredLayouts; // 0x0
	private static readonly Dictionary<int, GUILayoutUtility.LayoutCache> s_StoredWindows; // 0x8
	internal static GUILayoutUtility.LayoutCache current; // 0x10
	internal static readonly Rect kDummyRect; // 0x18
	private static GUIStyle s_SpaceStyle; // 0x28

	// Properties
	internal static GUIStyle spaceStyle { get; }

	// Methods

	// RVA: 0x267E63C Offset: 0x267E63C VA: 0x267E63C
	private static Rect Internal_GetWindowRect(int windowID) { }

	// RVA: 0x267E72C Offset: 0x267E72C VA: 0x267E72C
	private static void Internal_MoveWindow(int windowID, Rect r) { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDCB964 Offset: 0xDCB964 VA: 0xDCB964
	// RVA: 0x2676F90 Offset: 0x2676F90 VA: 0x2676F90
	internal static GUILayoutUtility.LayoutCache SelectIDList(int instanceID, bool isWindow) { }

	// RVA: 0x267E8D8 Offset: 0x267E8D8 VA: 0x267E8D8
	internal static void Begin(int instanceID) { }

	// RVA: 0x2677220 Offset: 0x2677220 VA: 0x2677220
	internal static void BeginWindow(int windowID, GUIStyle style, GUILayoutOption[] options) { }

	// RVA: 0x2677750 Offset: 0x2677750 VA: 0x2677750
	internal static void Layout() { }

	// RVA: 0x267EED8 Offset: 0x267EED8 VA: 0x267EED8
	internal static void LayoutFromEditorWindow() { }

	// RVA: 0x267EB20 Offset: 0x267EB20 VA: 0x267EB20
	internal static void LayoutFreeGroup(GUILayoutGroup toplevel) { }

	// RVA: 0x267EC88 Offset: 0x267EC88 VA: 0x267EC88
	private static void LayoutSingleGroup(GUILayoutGroup i) { }

	// RVA: 0x267F0CC Offset: 0x267F0CC VA: 0x267F0CC
	private static GUILayoutGroup CreateGUILayoutGroupInstanceOfType(Type LayoutType) { }

	// RVA: 0x26796C0 Offset: 0x26796C0 VA: 0x26796C0
	internal static GUILayoutGroup BeginLayoutGroup(GUIStyle style, GUILayoutOption[] options, Type layoutType) { }

	// RVA: 0x26799E8 Offset: 0x26799E8 VA: 0x26799E8
	internal static void EndLayoutGroup() { }

	// RVA: 0x267A210 Offset: 0x267A210 VA: 0x267A210
	internal static GUILayoutGroup BeginLayoutArea(GUIStyle style, Type layoutType) { }

	// RVA: 0x267813C Offset: 0x267813C VA: 0x267813C
	public static Rect GetRect(GUIContent content, GUIStyle style, GUILayoutOption[] options) { }

	// RVA: 0x267F1F4 Offset: 0x267F1F4 VA: 0x267F1F4
	private static Rect DoGetRect(GUIContent content, GUIStyle style, GUILayoutOption[] options) { }

	// RVA: 0x267901C Offset: 0x267901C VA: 0x267901C
	public static Rect GetRect(float width, float height, GUIStyle style, GUILayoutOption[] options) { }

	// RVA: 0x267F704 Offset: 0x267F704 VA: 0x267F704
	private static Rect DoGetRect(float minWidth, float maxWidth, float minHeight, float maxHeight, GUIStyle style, GUILayoutOption[] options) { }

	// RVA: 0x267F90C Offset: 0x267F90C VA: 0x267F90C
	public static Rect GetLastRect() { }

	// RVA: 0x2678F0C Offset: 0x2678F0C VA: 0x2678F0C
	internal static GUIStyle get_spaceStyle() { }

	// RVA: 0x267FB0C Offset: 0x267FB0C VA: 0x267FB0C
	private static void .cctor() { }

	// RVA: 0x267E6DC Offset: 0x267E6DC VA: 0x267E6DC
	private static void Internal_GetWindowRect_Injected(int windowID, out Rect ret) { }

	// RVA: 0x267E7C8 Offset: 0x267E7C8 VA: 0x267E7C8
	private static void Internal_MoveWindow_Injected(int windowID, ref Rect r) { }
}

// Namespace: 
[VisibleToOtherModulesAttribute] // RVA: 0xDCA50C Offset: 0xDCA50C VA: 0xDCA50C
