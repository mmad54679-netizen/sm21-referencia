// namespace: UnityEngine
// kind: class
// source: dump.cs lines 274770-274868

public class TouchScreenKeyboard // TypeDefIndex: 4029
{
	// Fields
	internal IntPtr m_Ptr; // 0x10

	// Properties
	public static bool isSupported { get; }
	public static bool isInPlaceEditingAllowed { get; }
	public string text { get; set; }
	public static bool hideInput { set; }
	public bool active { get; set; }
	public TouchScreenKeyboard.Status status { get; }
	public int characterLimit { set; }
	public bool canGetSelection { get; }
	public bool canSetSelection { get; }
	public RangeInt selection { get; set; }

	// Methods

	[FreeFunctionAttribute] // RVA: 0xDB9E90 Offset: 0xDB9E90 VA: 0xDB9E90
	// RVA: 0x2AF92BC Offset: 0x2AF92BC VA: 0x2AF92BC
	private static void Internal_Destroy(IntPtr ptr) { }

	// RVA: 0x2AF92FC Offset: 0x2AF92FC VA: 0x2AF92FC
	private void Destroy() { }

	// RVA: 0x2AF93B0 Offset: 0x2AF93B0 VA: 0x2AF93B0 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2AF9418 Offset: 0x2AF9418 VA: 0x2AF9418
	public void .ctor(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure, bool alert, string textPlaceholder, int characterLimit) { }

	[FreeFunctionAttribute] // RVA: 0xDB9ED4 Offset: 0xDB9ED4 VA: 0xDB9ED4
	// RVA: 0x2AF957C Offset: 0x2AF957C VA: 0x2AF957C
	private static IntPtr TouchScreenKeyboard_InternalConstructorHelper(ref TouchScreenKeyboard_InternalConstructorHelperArguments arguments, string text, string textPlaceholder) { }

	// RVA: 0x2AF95D4 Offset: 0x2AF95D4 VA: 0x2AF95D4
	public static bool get_isSupported() { }

	// RVA: 0x2AF9640 Offset: 0x2AF9640 VA: 0x2AF9640
	public static bool get_isInPlaceEditingAllowed() { }

	// RVA: 0x2AF9648 Offset: 0x2AF9648 VA: 0x2AF9648
	public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure, bool alert, string textPlaceholder, int characterLimit) { }

	[ExcludeFromDocsAttribute] // RVA: 0xDB9F0C Offset: 0xDB9F0C VA: 0xDB9F0C
	// RVA: 0x2AF9708 Offset: 0x2AF9708 VA: 0x2AF9708
	public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure) { }

	[NativeNameAttribute] // RVA: 0xDB9F1C Offset: 0xDB9F1C VA: 0xDB9F1C
	// RVA: 0x2AF979C Offset: 0x2AF979C VA: 0x2AF979C
	public string get_text() { }

	[NativeNameAttribute] // RVA: 0xDB9F54 Offset: 0xDB9F54 VA: 0xDB9F54
	// RVA: 0x2AF97DC Offset: 0x2AF97DC VA: 0x2AF97DC
	public void set_text(string value) { }

	[NativeNameAttribute] // RVA: 0xDB9F8C Offset: 0xDB9F8C VA: 0xDB9F8C
	// RVA: 0x2AF982C Offset: 0x2AF982C VA: 0x2AF982C
	public static void set_hideInput(bool value) { }

	[NativeNameAttribute] // RVA: 0xDB9FC4 Offset: 0xDB9FC4 VA: 0xDB9FC4
	// RVA: 0x2AF986C Offset: 0x2AF986C VA: 0x2AF986C
	public bool get_active() { }

	[NativeNameAttribute] // RVA: 0xDB9FFC Offset: 0xDB9FFC VA: 0xDB9FFC
	// RVA: 0x2AF98AC Offset: 0x2AF98AC VA: 0x2AF98AC
	public void set_active(bool value) { }

	[NativeNameAttribute] // RVA: 0xDBA034 Offset: 0xDBA034 VA: 0xDBA034
	// RVA: 0x2AF98FC Offset: 0x2AF98FC VA: 0x2AF98FC
	public TouchScreenKeyboard.Status get_status() { }

	[NativeNameAttribute] // RVA: 0xDBA06C Offset: 0xDBA06C VA: 0xDBA06C
	// RVA: 0x2AF993C Offset: 0x2AF993C VA: 0x2AF993C
	public void set_characterLimit(int value) { }

	[NativeNameAttribute] // RVA: 0xDBA0A4 Offset: 0xDBA0A4 VA: 0xDBA0A4
	// RVA: 0x2AF998C Offset: 0x2AF998C VA: 0x2AF998C
	public bool get_canGetSelection() { }

	[NativeNameAttribute] // RVA: 0xDBA0DC Offset: 0xDBA0DC VA: 0xDBA0DC
	// RVA: 0x2AF99CC Offset: 0x2AF99CC VA: 0x2AF99CC
	public bool get_canSetSelection() { }

	// RVA: 0x2AF9A0C Offset: 0x2AF9A0C VA: 0x2AF9A0C
	public RangeInt get_selection() { }

	// RVA: 0x2AF9AB8 Offset: 0x2AF9AB8 VA: 0x2AF9AB8
	public void set_selection(RangeInt value) { }

	// RVA: 0x2AF9A68 Offset: 0x2AF9A68 VA: 0x2AF9A68
	private static void GetSelection(out int start, out int length) { }

	// RVA: 0x2AF9BC0 Offset: 0x2AF9BC0 VA: 0x2AF9BC0
	private static void SetSelection(int start, int length) { }
}

// Namespace: 
