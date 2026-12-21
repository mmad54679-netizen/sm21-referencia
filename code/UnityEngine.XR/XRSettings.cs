// namespace: UnityEngine.XR
// kind: class
// source: dump.cs lines 306062-306140

public static class XRSettings // TypeDefIndex: 4918
{
	// Properties
	public static bool enabled { get; }
	[NativeNameAttribute] // RVA: 0xDF1D4C Offset: 0xDF1D4C VA: 0xDF1D4C
	[StaticAccessorAttribute] // RVA: 0xDF1D4C Offset: 0xDF1D4C VA: 0xDF1D4C
	public static bool isDeviceActive { get; }
	[StaticAccessorAttribute] // RVA: 0xDF1DB0 Offset: 0xDF1DB0 VA: 0xDF1DB0
	[NativeNameAttribute] // RVA: 0xDF1DB0 Offset: 0xDF1DB0 VA: 0xDF1DB0
	public static float eyeTextureResolutionScale { get; set; }
	[StaticAccessorAttribute] // RVA: 0xDF1E14 Offset: 0xDF1E14 VA: 0xDF1E14
	public static int eyeTextureWidth { get; }
	[StaticAccessorAttribute] // RVA: 0xDF1E50 Offset: 0xDF1E50 VA: 0xDF1E50
	public static int eyeTextureHeight { get; }
	[NativeNameAttribute] // RVA: 0xDF1E8C Offset: 0xDF1E8C VA: 0xDF1E8C
	[StaticAccessorAttribute] // RVA: 0xDF1E8C Offset: 0xDF1E8C VA: 0xDF1E8C
	[NativeConditionalAttribute] // RVA: 0xDF1E8C Offset: 0xDF1E8C VA: 0xDF1E8C
	public static RenderTextureDescriptor eyeTextureDesc { get; }
	[StaticAccessorAttribute] // RVA: 0xDF1F28 Offset: 0xDF1F28 VA: 0xDF1F28
	[NativeNameAttribute] // RVA: 0xDF1F28 Offset: 0xDF1F28 VA: 0xDF1F28
	public static TextureDimension deviceEyeTextureDimension { get; }
	public static float renderViewportScale { get; }
	[NativeNameAttribute] // RVA: 0xDF1F8C Offset: 0xDF1F8C VA: 0xDF1F8C
	[StaticAccessorAttribute] // RVA: 0xDF1F8C Offset: 0xDF1F8C VA: 0xDF1F8C
	internal static float renderViewportScaleInternal { get; }
	[StaticAccessorAttribute] // RVA: 0xDF1FF0 Offset: 0xDF1FF0 VA: 0xDF1FF0
	[NativeNameAttribute] // RVA: 0xDF1FF0 Offset: 0xDF1FF0 VA: 0xDF1FF0
	public static string loadedDeviceName { get; }
	public static string[] supportedDevices { get; }
	[StaticAccessorAttribute] // RVA: 0xDF2054 Offset: 0xDF2054 VA: 0xDF2054
	public static XRSettings.StereoRenderingMode stereoRenderingMode { get; }

	// Methods

	[StaticAccessorAttribute] // RVA: 0xDF1C8C Offset: 0xDF1C8C VA: 0xDF1C8C
	// RVA: 0x2BCF134 Offset: 0x2BCF134 VA: 0x2BCF134
	public static bool get_enabled() { }

	// RVA: 0x2BCF168 Offset: 0x2BCF168 VA: 0x2BCF168
	public static bool get_isDeviceActive() { }

	// RVA: 0x2BCF19C Offset: 0x2BCF19C VA: 0x2BCF19C
	public static float get_eyeTextureResolutionScale() { }

	// RVA: 0x2BCF1D0 Offset: 0x2BCF1D0 VA: 0x2BCF1D0
	public static void set_eyeTextureResolutionScale(float value) { }

	// RVA: 0x2BCF214 Offset: 0x2BCF214 VA: 0x2BCF214
	public static int get_eyeTextureWidth() { }

	// RVA: 0x2BCF248 Offset: 0x2BCF248 VA: 0x2BCF248
	public static int get_eyeTextureHeight() { }

	// RVA: 0x2BCF27C Offset: 0x2BCF27C VA: 0x2BCF27C
	public static RenderTextureDescriptor get_eyeTextureDesc() { }

	// RVA: 0x2BCF338 Offset: 0x2BCF338 VA: 0x2BCF338
	public static TextureDimension get_deviceEyeTextureDimension() { }

	// RVA: 0x2BCF36C Offset: 0x2BCF36C VA: 0x2BCF36C
	public static float get_renderViewportScale() { }

	// RVA: 0x2BCF3A0 Offset: 0x2BCF3A0 VA: 0x2BCF3A0
	internal static float get_renderViewportScaleInternal() { }

	// RVA: 0x2BCF3D4 Offset: 0x2BCF3D4 VA: 0x2BCF3D4
	public static string get_loadedDeviceName() { }

	// RVA: 0x2BCF408 Offset: 0x2BCF408 VA: 0x2BCF408
	public static string[] get_supportedDevices() { }

	// RVA: 0x2BCF43C Offset: 0x2BCF43C VA: 0x2BCF43C
	public static XRSettings.StereoRenderingMode get_stereoRenderingMode() { }

	// RVA: 0x2BCF2F8 Offset: 0x2BCF2F8 VA: 0x2BCF2F8
	private static void get_eyeTextureDesc_Injected(out RenderTextureDescriptor ret) { }
}

// Namespace: 
