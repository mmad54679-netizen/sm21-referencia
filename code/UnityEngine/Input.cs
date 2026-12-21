// namespace: UnityEngine
// kind: class
// source: dump.cs lines 289972-290103

public class Input // TypeDefIndex: 4528
{
	// Properties
	[NativeThrowsAttribute] // RVA: 0xDCF7AC Offset: 0xDCF7AC VA: 0xDCF7AC
	public static Vector3 mousePosition { get; }
	[NativeThrowsAttribute] // RVA: 0xDCF7BC Offset: 0xDCF7BC VA: 0xDCF7BC
	public static Vector2 mouseScrollDelta { get; }
	public static IMECompositionMode imeCompositionMode { get; set; }
	public static string compositionString { get; }
	public static Vector2 compositionCursorPos { get; set; }
	public static bool mousePresent { get; }
	public static int touchCount { get; }
	public static bool touchSupported { get; }
	public static bool multiTouchEnabled { set; }
	public static Touch[] touches { get; }

	// Methods

	[NativeThrowsAttribute] // RVA: 0xDCF5EC Offset: 0xDCF5EC VA: 0xDCF5EC
	// RVA: 0x2BC9B34 Offset: 0x2BC9B34 VA: 0x2BC9B34
	private static bool GetKeyInt(KeyCode key) { }

	[NativeThrowsAttribute] // RVA: 0xDCF5FC Offset: 0xDCF5FC VA: 0xDCF5FC
	// RVA: 0x2BC9B74 Offset: 0x2BC9B74 VA: 0x2BC9B74
	private static bool GetKeyUpInt(KeyCode key) { }

	[NativeThrowsAttribute] // RVA: 0xDCF60C Offset: 0xDCF60C VA: 0xDCF60C
	// RVA: 0x2BC9BB4 Offset: 0x2BC9BB4 VA: 0x2BC9BB4
	private static bool GetKeyDownInt(KeyCode key) { }

	[NativeThrowsAttribute] // RVA: 0xDCF61C Offset: 0xDCF61C VA: 0xDCF61C
	// RVA: 0x2BC9BF4 Offset: 0x2BC9BF4 VA: 0x2BC9BF4
	public static float GetAxis(string axisName) { }

	[NativeThrowsAttribute] // RVA: 0xDCF62C Offset: 0xDCF62C VA: 0xDCF62C
	// RVA: 0x2BC9C34 Offset: 0x2BC9C34 VA: 0x2BC9C34
	public static float GetAxisRaw(string axisName) { }

	[NativeThrowsAttribute] // RVA: 0xDCF63C Offset: 0xDCF63C VA: 0xDCF63C
	// RVA: 0x2BC9C74 Offset: 0x2BC9C74 VA: 0x2BC9C74
	public static bool GetButton(string buttonName) { }

	[NativeThrowsAttribute] // RVA: 0xDCF64C Offset: 0xDCF64C VA: 0xDCF64C
	// RVA: 0x2BC9CB4 Offset: 0x2BC9CB4 VA: 0x2BC9CB4
	public static bool GetButtonDown(string buttonName) { }

	[NativeThrowsAttribute] // RVA: 0xDCF65C Offset: 0xDCF65C VA: 0xDCF65C
	// RVA: 0x2BC9CF4 Offset: 0x2BC9CF4 VA: 0x2BC9CF4
	public static bool GetButtonUp(string buttonName) { }

	[NativeThrowsAttribute] // RVA: 0xDCF66C Offset: 0xDCF66C VA: 0xDCF66C
	// RVA: 0x2BC9D34 Offset: 0x2BC9D34 VA: 0x2BC9D34
	public static bool GetMouseButton(int button) { }

	[NativeThrowsAttribute] // RVA: 0xDCF67C Offset: 0xDCF67C VA: 0xDCF67C
	// RVA: 0x2BC9D74 Offset: 0x2BC9D74 VA: 0x2BC9D74
	public static bool GetMouseButtonDown(int button) { }

	[NativeThrowsAttribute] // RVA: 0xDCF68C Offset: 0xDCF68C VA: 0xDCF68C
	// RVA: 0x2BC9DB4 Offset: 0x2BC9DB4 VA: 0x2BC9DB4
	public static bool GetMouseButtonUp(int button) { }

	[NativeThrowsAttribute] // RVA: 0xDCF69C Offset: 0xDCF69C VA: 0xDCF69C
	// RVA: 0x2BC9DF4 Offset: 0x2BC9DF4 VA: 0x2BC9DF4
	public static Touch GetTouch(int index) { }

	// RVA: 0x2BC9EC0 Offset: 0x2BC9EC0 VA: 0x2BC9EC0
	public static bool GetKey(KeyCode key) { }

	// RVA: 0x2BC9F00 Offset: 0x2BC9F00 VA: 0x2BC9F00
	public static bool GetKeyUp(KeyCode key) { }

	// RVA: 0x2BC9F40 Offset: 0x2BC9F40 VA: 0x2BC9F40
	public static bool GetKeyDown(KeyCode key) { }

	// RVA: 0x2BC9F80 Offset: 0x2BC9F80 VA: 0x2BC9F80
	public static Vector3 get_mousePosition() { }

	// RVA: 0x2BCA018 Offset: 0x2BCA018 VA: 0x2BCA018
	public static Vector2 get_mouseScrollDelta() { }

	// RVA: 0x2BCA0A0 Offset: 0x2BCA0A0 VA: 0x2BCA0A0
	public static IMECompositionMode get_imeCompositionMode() { }

	// RVA: 0x2BCA0D4 Offset: 0x2BCA0D4 VA: 0x2BCA0D4
	public static void set_imeCompositionMode(IMECompositionMode value) { }

	// RVA: 0x2BCA114 Offset: 0x2BCA114 VA: 0x2BCA114
	public static string get_compositionString() { }

	// RVA: 0x2BCA148 Offset: 0x2BCA148 VA: 0x2BCA148
	public static Vector2 get_compositionCursorPos() { }

	// RVA: 0x2BCA1D0 Offset: 0x2BCA1D0 VA: 0x2BCA1D0
	public static void set_compositionCursorPos(Vector2 value) { }

	[FreeFunctionAttribute] // RVA: 0xDCF6AC Offset: 0xDCF6AC VA: 0xDCF6AC
	// RVA: 0x2BCA254 Offset: 0x2BCA254 VA: 0x2BCA254
	public static bool get_mousePresent() { }

	[FreeFunctionAttribute] // RVA: 0xDCF6E4 Offset: 0xDCF6E4 VA: 0xDCF6E4
	// RVA: 0x2BCA288 Offset: 0x2BCA288 VA: 0x2BCA288
	public static int get_touchCount() { }

	[FreeFunctionAttribute] // RVA: 0xDCF71C Offset: 0xDCF71C VA: 0xDCF71C
	// RVA: 0x2BCA2BC Offset: 0x2BCA2BC VA: 0x2BCA2BC
	public static bool get_touchSupported() { }

	[FreeFunctionAttribute] // RVA: 0xDCF754 Offset: 0xDCF754 VA: 0xDCF754
	// RVA: 0x2BCA2F0 Offset: 0x2BCA2F0 VA: 0x2BCA2F0
	public static void set_multiTouchEnabled(bool value) { }

	// RVA: 0x2BCA330 Offset: 0x2BCA330 VA: 0x2BCA330
	public static Touch[] get_touches() { }

	// RVA: 0x2BC9E70 Offset: 0x2BC9E70 VA: 0x2BC9E70
	private static void GetTouch_Injected(int index, out Touch ret) { }

	// RVA: 0x2BC9FD8 Offset: 0x2BC9FD8 VA: 0x2BC9FD8
	private static void get_mousePosition_Injected(out Vector3 ret) { }

	// RVA: 0x2BCA060 Offset: 0x2BCA060 VA: 0x2BCA060
	private static void get_mouseScrollDelta_Injected(out Vector2 ret) { }

	// RVA: 0x2BCA190 Offset: 0x2BCA190 VA: 0x2BCA190
	private static void get_compositionCursorPos_Injected(out Vector2 ret) { }

	// RVA: 0x2BCA214 Offset: 0x2BCA214 VA: 0x2BCA214
	private static void set_compositionCursorPos_Injected(ref Vector2 value) { }
}

// Namespace: UnityEngine
