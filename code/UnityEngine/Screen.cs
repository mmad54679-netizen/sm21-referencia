// namespace: UnityEngine
// kind: class
// source: dump.cs lines 266454-266508

public sealed class Screen // TypeDefIndex: 3856
{
	// Properties
	public static int width { get; }
	public static int height { get; }
	public static float dpi { get; }
	public static ScreenOrientation orientation { get; }
	[NativePropertyAttribute] // RVA: 0xDBE24C Offset: 0xDBE24C VA: 0xDBE24C
	public static int sleepTimeout { set; }
	public static Resolution currentResolution { get; }
	public static FullScreenMode fullScreenMode { get; }
	public static Rect safeArea { get; }

	// Methods

	[NativeMethodAttribute] // RVA: 0xDB5B38 Offset: 0xDB5B38 VA: 0xDB5B38
	// RVA: 0x23027B0 Offset: 0x23027B0 VA: 0x23027B0
	public static int get_width() { }

	[NativeMethodAttribute] // RVA: 0xDB5B7C Offset: 0xDB5B7C VA: 0xDB5B7C
	// RVA: 0x23027E4 Offset: 0x23027E4 VA: 0x23027E4
	public static int get_height() { }

	[NativeNameAttribute] // RVA: 0xDB5BC0 Offset: 0xDB5BC0 VA: 0xDB5BC0
	// RVA: 0x2302818 Offset: 0x2302818 VA: 0x2302818
	public static float get_dpi() { }

	// RVA: 0x230284C Offset: 0x230284C VA: 0x230284C
	private static ScreenOrientation GetScreenOrientation() { }

	// RVA: 0x2302880 Offset: 0x2302880 VA: 0x2302880
	public static ScreenOrientation get_orientation() { }

	// RVA: 0x23028B4 Offset: 0x23028B4 VA: 0x23028B4
	public static void set_sleepTimeout(int value) { }

	// RVA: 0x23028F4 Offset: 0x23028F4 VA: 0x23028F4
	public static Resolution get_currentResolution() { }

	[NativeNameAttribute] // RVA: 0xDB5BF8 Offset: 0xDB5BF8 VA: 0xDB5BF8
	// RVA: 0x230298C Offset: 0x230298C VA: 0x230298C
	public static FullScreenMode get_fullScreenMode() { }

	// RVA: 0x23029C0 Offset: 0x23029C0 VA: 0x23029C0
	public static Rect get_safeArea() { }

	// RVA: 0x230294C Offset: 0x230294C VA: 0x230294C
	private static void get_currentResolution_Injected(out Resolution ret) { }

	// RVA: 0x2302A14 Offset: 0x2302A14 VA: 0x2302A14
	private static void get_safeArea_Injected(out Rect ret) { }
}

// Namespace: UnityEngine
[NativeTypeAttribute] // RVA: 0xDAD9D0 Offset: 0xDAD9D0 VA: 0xDAD9D0
