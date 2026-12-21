// namespace: UnityEngine
// kind: class
// source: dump.cs lines 266338-266421

public class Display // TypeDefIndex: 3853
{
	// Fields
	internal IntPtr nativeDisplay; // 0x10
	public static Display[] displays; // 0x0
	private static Display _mainDisplay; // 0x8
	[CompilerGeneratedAttribute] // RVA: 0xDB271C Offset: 0xDB271C VA: 0xDB271C
	[DebuggerBrowsableAttribute] // RVA: 0xDB271C Offset: 0xDB271C VA: 0xDB271C
	private static Display.DisplaysUpdatedDelegate onDisplaysUpdated; // 0x10

	// Properties
	public int renderingWidth { get; }
	public int renderingHeight { get; }
	public int systemWidth { get; }
	public int systemHeight { get; }
	public bool requiresBlitToBackbuffer { get; }
	public bool requiresSrgbBlitToBackbuffer { get; }
	public static Display main { get; }

	// Methods

	// RVA: 0x23115D0 Offset: 0x23115D0 VA: 0x23115D0
	internal void .ctor() { }

	// RVA: 0x2311610 Offset: 0x2311610 VA: 0x2311610
	internal void .ctor(IntPtr nativeDisplay) { }

	// RVA: 0x231163C Offset: 0x231163C VA: 0x231163C
	public int get_renderingWidth() { }

	// RVA: 0x2311738 Offset: 0x2311738 VA: 0x2311738
	public int get_renderingHeight() { }

	// RVA: 0x23117DC Offset: 0x23117DC VA: 0x23117DC
	public int get_systemWidth() { }

	// RVA: 0x23118D8 Offset: 0x23118D8 VA: 0x23118D8
	public int get_systemHeight() { }

	// RVA: 0x231197C Offset: 0x231197C VA: 0x231197C
	public bool get_requiresBlitToBackbuffer() { }

	// RVA: 0x2311A44 Offset: 0x2311A44 VA: 0x2311A44
	public bool get_requiresSrgbBlitToBackbuffer() { }

	// RVA: 0x2311B0C Offset: 0x2311B0C VA: 0x2311B0C
	public static Vector3 RelativeMouseAt(Vector3 inputMouseCoordinates) { }

	// RVA: 0x2311C40 Offset: 0x2311C40 VA: 0x2311C40
	public static Display get_main() { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB5A00 Offset: 0xDB5A00 VA: 0xDB5A00
	// RVA: 0x2311CA8 Offset: 0x2311CA8 VA: 0x2311CA8
	private static void RecreateDisplayList(IntPtr[] nativeDisplay) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDB5A10 Offset: 0xDB5A10 VA: 0xDB5A10
	// RVA: 0x2311E4C Offset: 0x2311E4C VA: 0x2311E4C
	private static void FireDisplaysUpdated() { }

	[FreeFunctionAttribute] // RVA: 0xDB5A20 Offset: 0xDB5A20 VA: 0xDB5A20
	// RVA: 0x2311880 Offset: 0x2311880 VA: 0x2311880
	private static void GetSystemExtImpl(IntPtr nativeDisplay, out int w, out int h) { }

	[FreeFunctionAttribute] // RVA: 0xDB5A58 Offset: 0xDB5A58 VA: 0xDB5A58
	// RVA: 0x23116E0 Offset: 0x23116E0 VA: 0x23116E0
	private static void GetRenderingExtImpl(IntPtr nativeDisplay, out int w, out int h) { }

	[FreeFunctionAttribute] // RVA: 0xDB5A90 Offset: 0xDB5A90 VA: 0xDB5A90
	// RVA: 0x2311BD8 Offset: 0x2311BD8 VA: 0x2311BD8
	private static int RelativeMouseAtImpl(int x, int y, out int rx, out int ry) { }

	[FreeFunctionAttribute] // RVA: 0xDB5AC8 Offset: 0xDB5AC8 VA: 0xDB5AC8
	// RVA: 0x2311A04 Offset: 0x2311A04 VA: 0x2311A04
	private static bool RequiresBlitToBackbufferImpl(IntPtr nativeDisplay) { }

	[FreeFunctionAttribute] // RVA: 0xDB5B00 Offset: 0xDB5B00 VA: 0xDB5B00
	// RVA: 0x2311ACC Offset: 0x2311ACC VA: 0x2311ACC
	private static bool RequiresSrgbBlitToBackbufferImpl(IntPtr nativeDisplay) { }

	// RVA: 0x23120FC Offset: 0x23120FC VA: 0x23120FC
	private static void .cctor() { }
}

// Namespace: 
