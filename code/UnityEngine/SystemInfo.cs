// namespace: UnityEngine
// kind: class
// source: dump.cs lines 274447-274668

public sealed class SystemInfo // TypeDefIndex: 4025
{
	// Properties
	public static string operatingSystem { get; }
	public static OperatingSystemFamily operatingSystemFamily { get; }
	public static string processorType { get; }
	public static int systemMemorySize { get; }
	public static string deviceUniqueIdentifier { get; }
	public static string deviceName { get; }
	public static string deviceModel { get; }
	public static DeviceType deviceType { get; }
	public static int graphicsMemorySize { get; }
	public static string graphicsDeviceName { get; }
	public static string graphicsDeviceVendor { get; }
	public static GraphicsDeviceType graphicsDeviceType { get; }
	public static bool graphicsUVStartsAtTop { get; }
	public static int graphicsShaderLevel { get; }
	public static bool hasHiddenSurfaceRemovalOnGPU { get; }
	public static bool supportsShadows { get; }
	public static CopyTextureSupport copyTextureSupport { get; }
	public static bool supportsInstancing { get; }
	public static int supportedRenderTargetCount { get; }
	public static int supportsMultisampledTextures { get; }
	public static bool supportsMultisampleAutoResolve { get; }
	public static bool usesReversedZBuffer { get; }
	public static int maxTextureSize { get; }

	// Methods

	// RVA: 0x2AF57F0 Offset: 0x2AF57F0 VA: 0x2AF57F0
	public static string get_operatingSystem() { }

	// RVA: 0x2AF5858 Offset: 0x2AF5858 VA: 0x2AF5858
	public static OperatingSystemFamily get_operatingSystemFamily() { }

	// RVA: 0x2AF58C0 Offset: 0x2AF58C0 VA: 0x2AF58C0
	public static string get_processorType() { }

	// RVA: 0x2AF5928 Offset: 0x2AF5928 VA: 0x2AF5928
	public static int get_systemMemorySize() { }

	// RVA: 0x2AF5990 Offset: 0x2AF5990 VA: 0x2AF5990
	public static string get_deviceUniqueIdentifier() { }

	// RVA: 0x2AF59F8 Offset: 0x2AF59F8 VA: 0x2AF59F8
	public static string get_deviceName() { }

	// RVA: 0x2AF5A60 Offset: 0x2AF5A60 VA: 0x2AF5A60
	public static string get_deviceModel() { }

	// RVA: 0x2AF5AC8 Offset: 0x2AF5AC8 VA: 0x2AF5AC8
	public static DeviceType get_deviceType() { }

	// RVA: 0x2AF5B30 Offset: 0x2AF5B30 VA: 0x2AF5B30
	public static int get_graphicsMemorySize() { }

	// RVA: 0x2AF5B98 Offset: 0x2AF5B98 VA: 0x2AF5B98
	public static string get_graphicsDeviceName() { }

	// RVA: 0x2AF5C00 Offset: 0x2AF5C00 VA: 0x2AF5C00
	public static string get_graphicsDeviceVendor() { }

	// RVA: 0x2AF5C68 Offset: 0x2AF5C68 VA: 0x2AF5C68
	public static GraphicsDeviceType get_graphicsDeviceType() { }

	// RVA: 0x2AF5CD0 Offset: 0x2AF5CD0 VA: 0x2AF5CD0
	public static bool get_graphicsUVStartsAtTop() { }

	// RVA: 0x2AF5D38 Offset: 0x2AF5D38 VA: 0x2AF5D38
	public static int get_graphicsShaderLevel() { }

	// RVA: 0x2AF5DA0 Offset: 0x2AF5DA0 VA: 0x2AF5DA0
	public static bool get_hasHiddenSurfaceRemovalOnGPU() { }

	// RVA: 0x2AF5E08 Offset: 0x2AF5E08 VA: 0x2AF5E08
	public static bool get_supportsShadows() { }

	// RVA: 0x2AF5E70 Offset: 0x2AF5E70 VA: 0x2AF5E70
	public static CopyTextureSupport get_copyTextureSupport() { }

	// RVA: 0x2AF5ED8 Offset: 0x2AF5ED8 VA: 0x2AF5ED8
	public static bool get_supportsInstancing() { }

	// RVA: 0x2AF5F40 Offset: 0x2AF5F40 VA: 0x2AF5F40
	public static int get_supportedRenderTargetCount() { }

	// RVA: 0x2AF5FA8 Offset: 0x2AF5FA8 VA: 0x2AF5FA8
	public static int get_supportsMultisampledTextures() { }

	// RVA: 0x2AF6010 Offset: 0x2AF6010 VA: 0x2AF6010
	public static bool get_supportsMultisampleAutoResolve() { }

	// RVA: 0x2AF6078 Offset: 0x2AF6078 VA: 0x2AF6078
	public static bool get_usesReversedZBuffer() { }

	// RVA: 0x2AF60E0 Offset: 0x2AF60E0 VA: 0x2AF60E0
	private static bool IsValidEnumValue(Enum value) { }

	// RVA: 0x2AF6168 Offset: 0x2AF6168 VA: 0x2AF6168
	public static bool SupportsRenderTextureFormat(RenderTextureFormat format) { }

	// RVA: 0x2AF6278 Offset: 0x2AF6278 VA: 0x2AF6278
	public static bool SupportsTextureFormat(TextureFormat format) { }

	// RVA: 0x2AF6388 Offset: 0x2AF6388 VA: 0x2AF6388
	public static int get_maxTextureSize() { }

	[FreeFunctionAttribute] // RVA: 0xDB9870 Offset: 0xDB9870 VA: 0xDB9870
	// RVA: 0x2AF5824 Offset: 0x2AF5824 VA: 0x2AF5824
	private static string GetOperatingSystem() { }

	[FreeFunctionAttribute] // RVA: 0xDB98A8 Offset: 0xDB98A8 VA: 0xDB98A8
	// RVA: 0x2AF588C Offset: 0x2AF588C VA: 0x2AF588C
	private static OperatingSystemFamily GetOperatingSystemFamily() { }

	[FreeFunctionAttribute] // RVA: 0xDB98E0 Offset: 0xDB98E0 VA: 0xDB98E0
	// RVA: 0x2AF58F4 Offset: 0x2AF58F4 VA: 0x2AF58F4
	private static string GetProcessorType() { }

	[FreeFunctionAttribute] // RVA: 0xDB9918 Offset: 0xDB9918 VA: 0xDB9918
	// RVA: 0x2AF595C Offset: 0x2AF595C VA: 0x2AF595C
	private static int GetPhysicalMemoryMB() { }

	[FreeFunctionAttribute] // RVA: 0xDB9950 Offset: 0xDB9950 VA: 0xDB9950
	// RVA: 0x2AF59C4 Offset: 0x2AF59C4 VA: 0x2AF59C4
	private static string GetDeviceUniqueIdentifier() { }

	[FreeFunctionAttribute] // RVA: 0xDB9988 Offset: 0xDB9988 VA: 0xDB9988
	// RVA: 0x2AF5A2C Offset: 0x2AF5A2C VA: 0x2AF5A2C
	private static string GetDeviceName() { }

	[FreeFunctionAttribute] // RVA: 0xDB99C0 Offset: 0xDB99C0 VA: 0xDB99C0
	// RVA: 0x2AF5A94 Offset: 0x2AF5A94 VA: 0x2AF5A94
	private static string GetDeviceModel() { }

	[FreeFunctionAttribute] // RVA: 0xDB99F8 Offset: 0xDB99F8 VA: 0xDB99F8
	// RVA: 0x2AF5AFC Offset: 0x2AF5AFC VA: 0x2AF5AFC
	private static DeviceType GetDeviceType() { }

	[FreeFunctionAttribute] // RVA: 0xDB9A30 Offset: 0xDB9A30 VA: 0xDB9A30
	// RVA: 0x2AF5B64 Offset: 0x2AF5B64 VA: 0x2AF5B64
	private static int GetGraphicsMemorySize() { }

	[FreeFunctionAttribute] // RVA: 0xDB9A68 Offset: 0xDB9A68 VA: 0xDB9A68
	// RVA: 0x2AF5BCC Offset: 0x2AF5BCC VA: 0x2AF5BCC
	private static string GetGraphicsDeviceName() { }

	[FreeFunctionAttribute] // RVA: 0xDB9AA0 Offset: 0xDB9AA0 VA: 0xDB9AA0
	// RVA: 0x2AF5C34 Offset: 0x2AF5C34 VA: 0x2AF5C34
	private static string GetGraphicsDeviceVendor() { }

	[FreeFunctionAttribute] // RVA: 0xDB9AD8 Offset: 0xDB9AD8 VA: 0xDB9AD8
	// RVA: 0x2AF5C9C Offset: 0x2AF5C9C VA: 0x2AF5C9C
	private static GraphicsDeviceType GetGraphicsDeviceType() { }

	[FreeFunctionAttribute] // RVA: 0xDB9B10 Offset: 0xDB9B10 VA: 0xDB9B10
	// RVA: 0x2AF5D04 Offset: 0x2AF5D04 VA: 0x2AF5D04
	private static bool GetGraphicsUVStartsAtTop() { }

	[FreeFunctionAttribute] // RVA: 0xDB9B48 Offset: 0xDB9B48 VA: 0xDB9B48
	// RVA: 0x2AF5D6C Offset: 0x2AF5D6C VA: 0x2AF5D6C
	private static int GetGraphicsShaderLevel() { }

	[FreeFunctionAttribute] // RVA: 0xDB9B80 Offset: 0xDB9B80 VA: 0xDB9B80
	// RVA: 0x2AF5DD4 Offset: 0x2AF5DD4 VA: 0x2AF5DD4
	private static bool HasHiddenSurfaceRemovalOnGPU() { }

	[FreeFunctionAttribute] // RVA: 0xDB9BB8 Offset: 0xDB9BB8 VA: 0xDB9BB8
	// RVA: 0x2AF5E3C Offset: 0x2AF5E3C VA: 0x2AF5E3C
	private static bool SupportsShadows() { }

	[FreeFunctionAttribute] // RVA: 0xDB9BF0 Offset: 0xDB9BF0 VA: 0xDB9BF0
	// RVA: 0x2AF5EA4 Offset: 0x2AF5EA4 VA: 0x2AF5EA4
	private static CopyTextureSupport GetCopyTextureSupport() { }

	[FreeFunctionAttribute] // RVA: 0xDB9C28 Offset: 0xDB9C28 VA: 0xDB9C28
	// RVA: 0x2AF5F0C Offset: 0x2AF5F0C VA: 0x2AF5F0C
	private static bool SupportsInstancing() { }

	[FreeFunctionAttribute] // RVA: 0xDB9C60 Offset: 0xDB9C60 VA: 0xDB9C60
	// RVA: 0x2AF5F74 Offset: 0x2AF5F74 VA: 0x2AF5F74
	private static int SupportedRenderTargetCount() { }

	[FreeFunctionAttribute] // RVA: 0xDB9C98 Offset: 0xDB9C98 VA: 0xDB9C98
	// RVA: 0x2AF5FDC Offset: 0x2AF5FDC VA: 0x2AF5FDC
	private static int SupportsMultisampledTextures() { }

	[FreeFunctionAttribute] // RVA: 0xDB9CD0 Offset: 0xDB9CD0 VA: 0xDB9CD0
	// RVA: 0x2AF6044 Offset: 0x2AF6044 VA: 0x2AF6044
	private static bool SupportsMultisampleAutoResolve() { }

	[FreeFunctionAttribute] // RVA: 0xDB9D08 Offset: 0xDB9D08 VA: 0xDB9D08
	// RVA: 0x2AF60AC Offset: 0x2AF60AC VA: 0x2AF60AC
	private static bool UsesReversedZBuffer() { }

	[FreeFunctionAttribute] // RVA: 0xDB9D40 Offset: 0xDB9D40 VA: 0xDB9D40
	// RVA: 0x2AF6238 Offset: 0x2AF6238 VA: 0x2AF6238
	private static bool HasRenderTextureNative(RenderTextureFormat format) { }

	[FreeFunctionAttribute] // RVA: 0xDB9D78 Offset: 0xDB9D78 VA: 0xDB9D78
	// RVA: 0x2AF6348 Offset: 0x2AF6348 VA: 0x2AF6348
	private static bool SupportsTextureFormatNative(TextureFormat format) { }

	[FreeFunctionAttribute] // RVA: 0xDB9DB0 Offset: 0xDB9DB0 VA: 0xDB9DB0
	// RVA: 0x2AF63BC Offset: 0x2AF63BC VA: 0x2AF63BC
	private static int GetMaxTextureSize() { }

	[FreeFunctionAttribute] // RVA: 0xDB9DE8 Offset: 0xDB9DE8 VA: 0xDB9DE8
	// RVA: 0x2AF63F0 Offset: 0x2AF63F0 VA: 0x2AF63F0
	public static bool IsFormatSupported(GraphicsFormat format, FormatUsage usage) { }

	[FreeFunctionAttribute] // RVA: 0xDB9E20 Offset: 0xDB9E20 VA: 0xDB9E20
	// RVA: 0x2AF6440 Offset: 0x2AF6440 VA: 0x2AF6440
	public static GraphicsFormat GetCompatibleFormat(GraphicsFormat format, FormatUsage usage) { }

	[FreeFunctionAttribute] // RVA: 0xDB9E58 Offset: 0xDB9E58 VA: 0xDB9E58
	// RVA: 0x2AF6490 Offset: 0x2AF6490 VA: 0x2AF6490
	public static GraphicsFormat GetGraphicsFormat(DefaultFormat format) { }
}

// Namespace: UnityEngine
[VisibleToOtherModulesAttribute] // RVA: 0xDAFDDC Offset: 0xDAFDDC VA: 0xDAFDDC
