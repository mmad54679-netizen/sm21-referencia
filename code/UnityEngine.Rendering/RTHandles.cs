// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 313588-313640

public static class RTHandles // TypeDefIndex: 5133
{
	// Fields
	private static RTHandleSystem s_DefaultInstance; // 0x0

	// Properties
	public static int maxWidth { get; }
	public static int maxHeight { get; }
	public static RTHandleProperties rtHandleProperties { get; }

	// Methods

	// RVA: 0x1DBCC98 Offset: 0x1DBCC98 VA: 0x1DBCC98
	public static int get_maxWidth() { }

	// RVA: 0x1DBCD0C Offset: 0x1DBCD0C VA: 0x1DBCD0C
	public static int get_maxHeight() { }

	// RVA: 0x1DBCD80 Offset: 0x1DBCD80 VA: 0x1DBCD80
	public static RTHandleProperties get_rtHandleProperties() { }

	// RVA: 0x1DBCE04 Offset: 0x1DBCE04 VA: 0x1DBCE04
	public static RTHandle Alloc(int width, int height, int slices = 1, DepthBits depthBufferBits = 0, GraphicsFormat colorFormat = 4, FilterMode filterMode = 0, TextureWrapMode wrapMode = 0, TextureDimension dimension = 2, bool enableRandomWrite = False, bool useMipMap = False, bool autoGenerateMips = True, bool isShadowMap = False, int anisoLevel = 1, float mipMapBias = 0, MSAASamples msaaSamples = 1, bool bindTextureMS = False, bool useDynamicScale = False, RenderTextureMemoryless memoryless = 0, string name = "") { }

	// RVA: 0x1DBCF58 Offset: 0x1DBCF58 VA: 0x1DBCF58
	public static RTHandle Alloc(Vector2 scaleFactor, int slices = 1, DepthBits depthBufferBits = 0, GraphicsFormat colorFormat = 4, FilterMode filterMode = 0, TextureWrapMode wrapMode = 0, TextureDimension dimension = 2, bool enableRandomWrite = False, bool useMipMap = False, bool autoGenerateMips = True, bool isShadowMap = False, int anisoLevel = 1, float mipMapBias = 0, bool enableMSAA = False, bool bindTextureMS = False, bool useDynamicScale = False, RenderTextureMemoryless memoryless = 0, string name = "") { }

	// RVA: 0x1DBD0B4 Offset: 0x1DBD0B4 VA: 0x1DBD0B4
	public static RTHandle Alloc(ScaleFunc scaleFunc, int slices = 1, DepthBits depthBufferBits = 0, GraphicsFormat colorFormat = 4, FilterMode filterMode = 0, TextureWrapMode wrapMode = 0, TextureDimension dimension = 2, bool enableRandomWrite = False, bool useMipMap = False, bool autoGenerateMips = True, bool isShadowMap = False, int anisoLevel = 1, float mipMapBias = 0, bool enableMSAA = False, bool bindTextureMS = False, bool useDynamicScale = False, RenderTextureMemoryless memoryless = 0, string name = "") { }

	// RVA: 0x1DBD204 Offset: 0x1DBD204 VA: 0x1DBD204
	public static RTHandle Alloc(Texture tex) { }

	// RVA: 0x1DBD27C Offset: 0x1DBD27C VA: 0x1DBD27C
	private static RTHandle Alloc(RTHandle tex) { }

	// RVA: 0x1DBD2F0 Offset: 0x1DBD2F0 VA: 0x1DBD2F0
	public static void Initialize(int width, int height, bool scaledRTsupportsMSAA, MSAASamples scaledRTMSAASamples) { }

	// RVA: 0x1DBD390 Offset: 0x1DBD390 VA: 0x1DBD390
	public static void Release(RTHandle rth) { }

	// RVA: 0x1DBD418 Offset: 0x1DBD418 VA: 0x1DBD418
	public static void SetHardwareDynamicResolutionState(bool hwDynamicResRequested) { }

	// RVA: 0x1DBD490 Offset: 0x1DBD490 VA: 0x1DBD490
	public static void SetReferenceSize(int width, int height, MSAASamples msaaSamples) { }

	// RVA: 0x1DBD520 Offset: 0x1DBD520 VA: 0x1DBD520
	private static void .cctor() { }
}

// Namespace: UnityEngine.Rendering
