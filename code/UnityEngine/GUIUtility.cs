// namespace: UnityEngine
// kind: class
// source: dump.cs lines 288851-289051

public class GUIUtility // TypeDefIndex: 4505
{
	// Fields
	[VisibleToOtherModulesAttribute] // RVA: 0xDCB0A0 Offset: 0xDCB0A0 VA: 0xDCB0A0
	internal static int s_SkinMode; // 0x0
	[VisibleToOtherModulesAttribute] // RVA: 0xDCB118 Offset: 0xDCB118 VA: 0xDCB118
	internal static int s_OriginalID; // 0x4
	[VisibleToOtherModulesAttribute] // RVA: 0xDCB190 Offset: 0xDCB190 VA: 0xDCB190
	internal static Action takeCapture; // 0x8
	[VisibleToOtherModulesAttribute] // RVA: 0xDCB208 Offset: 0xDCB208 VA: 0xDCB208
	internal static Action releaseCapture; // 0x10
	[VisibleToOtherModulesAttribute] // RVA: 0xDCB280 Offset: 0xDCB280 VA: 0xDCB280
	internal static Func<int, IntPtr, bool> processEvent; // 0x18
	[VisibleToOtherModulesAttribute] // RVA: 0xDCB2F8 Offset: 0xDCB2F8 VA: 0xDCB2F8
	internal static Func<Exception, bool> endContainerGUIFromException; // 0x20
	[VisibleToOtherModulesAttribute] // RVA: 0xDCB370 Offset: 0xDCB370 VA: 0xDCB370
	internal static Action guiChanged; // 0x28
	[DebuggerBrowsableAttribute] // RVA: 0xDCB3E8 Offset: 0xDCB3E8 VA: 0xDCB3E8
	[CompilerGeneratedAttribute] // RVA: 0xDCB3E8 Offset: 0xDCB3E8 VA: 0xDCB3E8
	private static bool <guiIsExiting>k__BackingField; // 0x30
	internal static Func<bool> s_HasCurrentWindowKeyFocusFunc; // 0x38

	// Properties
	[NativePropertyAttribute] // RVA: 0xDCCD64 Offset: 0xDCCD64 VA: 0xDCCD64
	internal static float pixelsPerPoint { get; }
	[NativePropertyAttribute] // RVA: 0xDCCDA4 Offset: 0xDCCDA4 VA: 0xDCCDA4
	internal static int guiDepth { get; }
	[NativePropertyAttribute] // RVA: 0xDCCDE4 Offset: 0xDCCDE4 VA: 0xDCCDE4
	internal static bool mouseUsed { set; }
	[StaticAccessorAttribute] // RVA: 0xDCCE24 Offset: 0xDCCE24 VA: 0xDCCE24
	internal static bool textFieldInput { set; }
	public static string systemCopyBuffer { get; set; }
	[StaticAccessorAttribute] // RVA: 0xDCCE60 Offset: 0xDCCE60 VA: 0xDCCE60
	internal static string compositionString { get; }
	[StaticAccessorAttribute] // RVA: 0xDCCE9C Offset: 0xDCCE9C VA: 0xDCCE9C
	internal static Vector2 compositionCursorPos { set; }
	internal static bool guiIsExiting { set; }
	public static int hotControl { get; set; }
	public static int keyboardControl { get; set; }

	// Methods

	[VisibleToOtherModulesAttribute] // RVA: 0xDCC068 Offset: 0xDCC068 VA: 0xDCC068
	// RVA: 0x267EAEC Offset: 0x267EAEC VA: 0x267EAEC
	internal static float get_pixelsPerPoint() { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDCC0E0 Offset: 0xDCC0E0 VA: 0xDCC0E0
	// RVA: 0x2683D90 Offset: 0x2683D90 VA: 0x2683D90
	internal static int get_guiDepth() { }

	// RVA: 0x2675580 Offset: 0x2675580 VA: 0x2675580
	internal static void set_mouseUsed(bool value) { }

	// RVA: 0x2673400 Offset: 0x2673400 VA: 0x2673400
	internal static void set_textFieldInput(bool value) { }

	[FreeFunctionAttribute] // RVA: 0xDCC158 Offset: 0xDCC158 VA: 0xDCC158
	// RVA: 0x2683DC4 Offset: 0x2683DC4 VA: 0x2683DC4
	public static string get_systemCopyBuffer() { }

	[FreeFunctionAttribute] // RVA: 0xDCC190 Offset: 0xDCC190 VA: 0xDCC190
	// RVA: 0x2683DF8 Offset: 0x2683DF8 VA: 0x2683DF8
	public static void set_systemCopyBuffer(string value) { }

	[StaticAccessorAttribute] // RVA: 0xDCC1C8 Offset: 0xDCC1C8 VA: 0xDCC1C8
	// RVA: 0x26714FC Offset: 0x26714FC VA: 0x26714FC
	public static int GetControlID(int hint, FocusType focusType, Rect rect) { }

	// RVA: 0x2683E90 Offset: 0x2683E90 VA: 0x2683E90
	public static Rect AlignRectToDevice(Rect rect, out int widthInPixels, out int heightInPixels) { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDCC204 Offset: 0xDCC204 VA: 0xDCC204
	// RVA: 0x26733CC Offset: 0x26733CC VA: 0x26733CC
	internal static string get_compositionString() { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDCC27C Offset: 0xDCC27C VA: 0xDCC27C
	// RVA: 0x2683F70 Offset: 0x2683F70 VA: 0x2683F70
	internal static void set_compositionCursorPos(Vector2 value) { }

	// RVA: 0x2683FF4 Offset: 0x2683FF4 VA: 0x2683FF4
	private static int Internal_GetHotControl() { }

	// RVA: 0x2684028 Offset: 0x2684028 VA: 0x2684028
	private static int Internal_GetKeyboardControl() { }

	// RVA: 0x268405C Offset: 0x268405C VA: 0x268405C
	private static void Internal_SetHotControl(int value) { }

	// RVA: 0x268409C Offset: 0x268409C VA: 0x268409C
	private static void Internal_SetKeyboardControl(int value) { }

	// RVA: 0x26840DC Offset: 0x26840DC VA: 0x26840DC
	private static object Internal_GetDefaultSkin(int skinMode) { }

	// RVA: 0x268411C Offset: 0x268411C VA: 0x268411C
	private static void Internal_ExitGUI() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDCC2F4 Offset: 0xDCC2F4 VA: 0xDCC2F4
	// RVA: 0x2684150 Offset: 0x2684150 VA: 0x2684150
	private static void MarkGUIChanged() { }

	// RVA: 0x2672238 Offset: 0x2672238 VA: 0x2672238
	public static int GetControlID(FocusType focus) { }

	// RVA: 0x2671C28 Offset: 0x2671C28 VA: 0x2671C28
	public static int GetControlID(FocusType focus, Rect position) { }

	// RVA: 0x2671264 Offset: 0x2671264 VA: 0x2671264
	public static int GetControlID(int hint, FocusType focus) { }

	// RVA: 0x26725E0 Offset: 0x26725E0 VA: 0x26725E0
	public static object GetStateObject(Type t, int controlID) { }

	[CompilerGeneratedAttribute] // RVA: 0xDCC304 Offset: 0xDCC304 VA: 0xDCC304
	// RVA: 0x26841B4 Offset: 0x26841B4 VA: 0x26841B4
	internal static void set_guiIsExiting(bool value) { }

	// RVA: 0x2671AE8 Offset: 0x2671AE8 VA: 0x2671AE8
	public static int get_hotControl() { }

	// RVA: 0x2671AA8 Offset: 0x2671AA8 VA: 0x2671AA8
	public static void set_hotControl(int value) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDCC314 Offset: 0xDCC314 VA: 0xDCC314
	// RVA: 0x268420C Offset: 0x268420C VA: 0x268420C
	internal static void TakeCapture() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDCC324 Offset: 0xDCC324 VA: 0xDCC324
	// RVA: 0x2684270 Offset: 0x2684270 VA: 0x2684270
	internal static void RemoveCapture() { }

	// RVA: 0x26732E4 Offset: 0x26732E4 VA: 0x26732E4
	public static int get_keyboardControl() { }

	// RVA: 0x2673318 Offset: 0x2673318 VA: 0x2673318
	public static void set_keyboardControl(int value) { }

	// RVA: 0x26830F0 Offset: 0x26830F0 VA: 0x26830F0
	internal static bool HasKeyFocus(int controlID) { }

	// RVA: 0x26708F4 Offset: 0x26708F4 VA: 0x26708F4
	internal static GUISkin GetDefaultSkin() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDCC334 Offset: 0xDCC334 VA: 0xDCC334
	// RVA: 0x26842D4 Offset: 0x26842D4 VA: 0x26842D4
	internal static bool ProcessEvent(int instanceID, IntPtr nativeEventPtr) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDCC344 Offset: 0xDCC344 VA: 0xDCC344
	// RVA: 0x268435C Offset: 0x268435C VA: 0x268435C
	internal static void BeginGUI(int skinMode, int instanceID, int useGUILayout) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDCC354 Offset: 0xDCC354 VA: 0xDCC354
	// RVA: 0x2684524 Offset: 0x2684524 VA: 0x2684524
	internal static void EndGUI(int layoutType) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDCC364 Offset: 0xDCC364 VA: 0xDCC364
	// RVA: 0x26846F8 Offset: 0x26846F8 VA: 0x26846F8
	internal static bool EndGUIFromException(Exception exception) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDCC374 Offset: 0xDCC374 VA: 0xDCC374
	// RVA: 0x2684740 Offset: 0x2684740 VA: 0x2684740
	internal static bool EndContainerGUIFromException(Exception exception) { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDCC384 Offset: 0xDCC384 VA: 0xDCC384
	// RVA: 0x2684408 Offset: 0x2684408 VA: 0x2684408
	internal static void ResetGlobalState() { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDCC3FC Offset: 0xDCC3FC VA: 0xDCC3FC
	// RVA: 0x26847B4 Offset: 0x26847B4 VA: 0x26847B4
	internal static bool IsExitGUIException(Exception exception) { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDCC474 Offset: 0xDCC474 VA: 0xDCC474
	// RVA: 0x268473C Offset: 0x268473C VA: 0x268473C
	internal static bool ShouldRethrowException(Exception exception) { }

	// RVA: 0x2670734 Offset: 0x2670734 VA: 0x2670734
	internal static void CheckOnGUI() { }

	// RVA: 0x2684834 Offset: 0x2684834 VA: 0x2684834
	public static Rect AlignRectToDevice(Rect rect) { }

	// RVA: 0x2684860 Offset: 0x2684860 VA: 0x2684860
	internal static bool HitTest(Rect rect, Vector2 point, int offset) { }

	// RVA: 0x2684910 Offset: 0x2684910 VA: 0x2684910
	internal static bool HitTest(Rect rect, Vector2 point, bool isDirectManipulationDevice) { }

	// RVA: 0x2673ABC Offset: 0x2673ABC VA: 0x2673ABC
	internal static bool HitTest(Rect rect, Event evt) { }

	// RVA: 0x2683E38 Offset: 0x2683E38 VA: 0x2683E38
	private static int GetControlID_Injected(int hint, FocusType focusType, ref Rect rect) { }

	// RVA: 0x2683F08 Offset: 0x2683F08 VA: 0x2683F08
	private static void AlignRectToDevice_Injected(ref Rect rect, out int widthInPixels, out int heightInPixels, out Rect ret) { }

	// RVA: 0x2683FB4 Offset: 0x2683FB4 VA: 0x2683FB4
	private static void set_compositionCursorPos_Injected(ref Vector2 value) { }
}

// Namespace: UnityEngine
