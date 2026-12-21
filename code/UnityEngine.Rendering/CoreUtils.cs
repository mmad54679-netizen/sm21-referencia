// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 314337-314573

public static class CoreUtils // TypeDefIndex: 5145
{
	// Fields
	public static readonly Vector3[] lookAtList; // 0x0
	public static readonly Vector3[] upVectorList; // 0x8
	public const int editMenuPriority1 = 320;
	public const int editMenuPriority2 = 331;
	public const int editMenuPriority3 = 342;
	public const int editMenuPriority4 = 353;
	public const int assetCreateMenuPriority1 = 230;
	public const int assetCreateMenuPriority2 = 241;
	public const int assetCreateMenuPriority3 = 300;
	public const int gameObjectMenuPriority = 10;
	private static Cubemap m_BlackCubeTexture; // 0x10
	private static Cubemap m_MagentaCubeTexture; // 0x18
	private static CubemapArray m_MagentaCubeTextureArray; // 0x20
	private static Cubemap m_WhiteCubeTexture; // 0x28
	private static RenderTexture m_EmptyUAV; // 0x30
	private static Texture3D m_BlackVolumeTexture; // 0x38
	private static IEnumerable<Type> m_AssemblyTypes; // 0x40

	// Properties
	public static Cubemap blackCubeTexture { get; }
	public static Cubemap magentaCubeTexture { get; }
	public static CubemapArray magentaCubeTextureArray { get; }
	public static Cubemap whiteCubeTexture { get; }
	public static RenderTexture emptyUAV { get; }
	public static Texture3D blackVolumeTexture { get; }

	// Methods

	// RVA: 0x1BE86BC Offset: 0x1BE86BC VA: 0x1BE86BC
	public static Cubemap get_blackCubeTexture() { }

	// RVA: 0x1BE8864 Offset: 0x1BE8864 VA: 0x1BE8864
	public static Cubemap get_magentaCubeTexture() { }

	// RVA: 0x1BE8A0C Offset: 0x1BE8A0C VA: 0x1BE8A0C
	public static CubemapArray get_magentaCubeTextureArray() { }

	// RVA: 0x1BE8BE8 Offset: 0x1BE8BE8 VA: 0x1BE8BE8
	public static Cubemap get_whiteCubeTexture() { }

	// RVA: 0x1BE8D90 Offset: 0x1BE8D90 VA: 0x1BE8D90
	public static RenderTexture get_emptyUAV() { }

	// RVA: 0x1BE8ED4 Offset: 0x1BE8ED4 VA: 0x1BE8ED4
	public static Texture3D get_blackVolumeTexture() { }

	// RVA: 0x1BE906C Offset: 0x1BE906C VA: 0x1BE906C
	public static void ClearRenderTarget(CommandBuffer cmd, ClearFlag clearFlag, Color clearColor) { }

	// RVA: 0x1BE9098 Offset: 0x1BE9098 VA: 0x1BE9098
	private static int FixupDepthSlice(int depthSlice, RTHandle buffer) { }

	// RVA: 0x1BE90D4 Offset: 0x1BE90D4 VA: 0x1BE90D4
	private static int FixupDepthSlice(int depthSlice, CubemapFace cubemapFace) { }

	// RVA: 0x1BE90EC Offset: 0x1BE90EC VA: 0x1BE90EC
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	// RVA: 0x1BE920C Offset: 0x1BE920C VA: 0x1BE920C
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, ClearFlag clearFlag = 0, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	// RVA: 0x1BE9314 Offset: 0x1BE9314 VA: 0x1BE9314
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthBuffer, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	// RVA: 0x1BE9598 Offset: 0x1BE9598 VA: 0x1BE9598
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	// RVA: 0x1BE9440 Offset: 0x1BE9440 VA: 0x1BE9440
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	// RVA: 0x1BE96D0 Offset: 0x1BE96D0 VA: 0x1BE96D0
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RenderTargetIdentifier depthBuffer) { }

	// RVA: 0x1BE98BC Offset: 0x1BE98BC VA: 0x1BE98BC
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag = 0) { }

	// RVA: 0x1BE97B4 Offset: 0x1BE97B4 VA: 0x1BE97B4
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RenderTargetIdentifier depthBuffer, ClearFlag clearFlag, Color clearColor) { }

	// RVA: 0x1BE99AC Offset: 0x1BE99AC VA: 0x1BE99AC
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, ClearFlag clearFlag, Color clearColor) { }

	// RVA: 0x1BE9AB0 Offset: 0x1BE9AB0 VA: 0x1BE9AB0
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier buffer, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction, ClearFlag clearFlag) { }

	// RVA: 0x1BE9BA8 Offset: 0x1BE9BA8 VA: 0x1BE9BA8
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag, Color clearColor) { }

	// RVA: 0x1BE9CF4 Offset: 0x1BE9CF4 VA: 0x1BE9CF4
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depthBuffer, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction, ClearFlag clearFlag) { }

	// RVA: 0x1BE9E34 Offset: 0x1BE9E34 VA: 0x1BE9E34
	private static void SetViewportAndClear(CommandBuffer cmd, RTHandle buffer, ClearFlag clearFlag, Color clearColor) { }

	// RVA: 0x1BE1A90 Offset: 0x1BE1A90 VA: 0x1BE1A90
	public static void SetRenderTarget(CommandBuffer cmd, RTHandle buffer, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	// RVA: 0x1BDF2BC Offset: 0x1BDF2BC VA: 0x1BDF2BC
	public static void SetRenderTarget(CommandBuffer cmd, RTHandle buffer, ClearFlag clearFlag = 0, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	// RVA: 0x1BDF180 Offset: 0x1BDF180 VA: 0x1BDF180
	public static void SetRenderTarget(CommandBuffer cmd, RTHandle colorBuffer, RTHandle depthBuffer, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	// RVA: 0x1BEA138 Offset: 0x1BEA138 VA: 0x1BEA138
	public static void SetRenderTarget(CommandBuffer cmd, RTHandle colorBuffer, RTHandle depthBuffer, ClearFlag clearFlag, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	// RVA: 0x1BE9F9C Offset: 0x1BE9F9C VA: 0x1BE9F9C
	public static void SetRenderTarget(CommandBuffer cmd, RTHandle colorBuffer, RTHandle depthBuffer, ClearFlag clearFlag, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = -1, int depthSlice = -1) { }

	// RVA: 0x1BDF084 Offset: 0x1BDF084 VA: 0x1BDF084
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RTHandle depthBuffer) { }

	// RVA: 0x1BEA278 Offset: 0x1BEA278 VA: 0x1BEA278
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RTHandle depthBuffer, ClearFlag clearFlag = 0) { }

	// RVA: 0x1BEA350 Offset: 0x1BEA350 VA: 0x1BEA350
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] colorBuffers, RTHandle depthBuffer, ClearFlag clearFlag, Color clearColor) { }

	// RVA: 0x1BE9EE8 Offset: 0x1BE9EE8 VA: 0x1BE9EE8
	public static void SetViewport(CommandBuffer cmd, RTHandle target) { }

	// RVA: 0x1BEA460 Offset: 0x1BEA460 VA: 0x1BEA460
	public static string GetRenderTargetAutoName(int width, int height, int depth, RenderTextureFormat format, string name, bool mips = False, bool enableMSAA = False, MSAASamples msaaSamples = 1) { }

	// RVA: 0x1BEA720 Offset: 0x1BEA720 VA: 0x1BEA720
	public static string GetRenderTargetAutoName(int width, int height, int depth, GraphicsFormat format, string name, bool mips = False, bool enableMSAA = False, MSAASamples msaaSamples = 1) { }

	// RVA: 0x1BEA568 Offset: 0x1BEA568 VA: 0x1BEA568
	private static string GetRenderTargetAutoName(int width, int height, int depth, string format, string name, bool mips = False, bool enableMSAA = False, MSAASamples msaaSamples = 1) { }

	// RVA: 0x1BEA828 Offset: 0x1BEA828 VA: 0x1BEA828
	public static string GetTextureAutoName(int width, int height, TextureFormat format, TextureDimension dim = 0, string name = "", bool mips = False, int depth = 0) { }

	// RVA: 0x1BEACBC Offset: 0x1BEACBC VA: 0x1BEACBC
	public static string GetTextureAutoName(int width, int height, GraphicsFormat format, TextureDimension dim = 0, string name = "", bool mips = False, int depth = 0) { }

	// RVA: 0x1BEA920 Offset: 0x1BEA920 VA: 0x1BEA920
	private static string GetTextureAutoName(int width, int height, string format, TextureDimension dim = 0, string name = "", bool mips = False, int depth = 0) { }

	// RVA: 0x1BEADB4 Offset: 0x1BEADB4 VA: 0x1BEADB4
	public static void ClearCubemap(CommandBuffer cmd, RenderTexture renderTexture, Color clearColor, bool clearMips = False) { }

	// RVA: 0x1BEAF4C Offset: 0x1BEAF4C VA: 0x1BEAF4C
	public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, MaterialPropertyBlock properties, int shaderPassId = 0) { }

	// RVA: 0x1BEB01C Offset: 0x1BEB01C VA: 0x1BEB01C
	public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, RenderTargetIdentifier colorBuffer, MaterialPropertyBlock properties, int shaderPassId = 0) { }

	// RVA: 0x1BEB128 Offset: 0x1BEB128 VA: 0x1BEB128
	public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthStencilBuffer, MaterialPropertyBlock properties, int shaderPassId = 0) { }

	// RVA: 0x1BEB268 Offset: 0x1BEB268 VA: 0x1BEB268
	public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, RenderTargetIdentifier[] colorBuffers, RenderTargetIdentifier depthStencilBuffer, MaterialPropertyBlock properties, int shaderPassId = 0) { }

	// RVA: 0x1BEB388 Offset: 0x1BEB388 VA: 0x1BEB388
	public static void DrawFullScreen(CommandBuffer commandBuffer, Material material, RenderTargetIdentifier[] colorBuffers, MaterialPropertyBlock properties, int shaderPassId = 0) { }

	// RVA: 0x1BEB468 Offset: 0x1BEB468 VA: 0x1BEB468
	public static Color ConvertSRGBToActiveColorSpace(Color color) { }

	// RVA: 0x1BEB4E4 Offset: 0x1BEB4E4 VA: 0x1BEB4E4
	public static Color ConvertLinearToActiveColorSpace(Color color) { }

	// RVA: 0x1BEB560 Offset: 0x1BEB560 VA: 0x1BEB560
	public static Material CreateEngineMaterial(string shaderPath) { }

	// RVA: 0x1BEB684 Offset: 0x1BEB684 VA: 0x1BEB684
	public static Material CreateEngineMaterial(Shader shader) { }

	// RVA: -1 Offset: -1
	public static bool HasFlag<T>(T mask, T flag) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x16ACF4C Offset: 0x16ACF4C VA: 0x16ACF4C
	|-CoreUtils.HasFlag<object>
	*/

	// RVA: -1 Offset: -1
	public static void Swap<T>(ref T a, ref T b) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193D050 Offset: 0x193D050 VA: 0x193D050
	|-CoreUtils.Swap<int>
	|
	|-RVA: 0x193D064 Offset: 0x193D064 VA: 0x193D064
	|-CoreUtils.Swap<object>
	*/

	// RVA: 0x1BEB770 Offset: 0x1BEB770 VA: 0x1BEB770
	public static void SetKeyword(CommandBuffer cmd, string keyword, bool state) { }

	// RVA: 0x1BEB794 Offset: 0x1BEB794 VA: 0x1BEB794
	public static void SetKeyword(Material material, string keyword, bool state) { }

	// RVA: 0x1BEB7B8 Offset: 0x1BEB7B8 VA: 0x1BEB7B8
	public static void Destroy(Object obj) { }

	// RVA: 0x1BEB858 Offset: 0x1BEB858 VA: 0x1BEB858
	public static IEnumerable<Type> GetAllAssemblyTypes() { }

	// RVA: -1 Offset: -1
	public static IEnumerable<Type> GetAllTypesDerivedFrom<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x18DED58 Offset: 0x18DED58 VA: 0x18DED58
	|-CoreUtils.GetAllTypesDerivedFrom<object>
	|-CoreUtils.GetAllTypesDerivedFrom<VolumeComponent>
	*/

	// RVA: 0x1BEB9F4 Offset: 0x1BEB9F4 VA: 0x1BEB9F4
	public static void SafeRelease(ComputeBuffer buffer) { }

	// RVA: 0x1BEBA04 Offset: 0x1BEBA04 VA: 0x1BEBA04
	public static Mesh CreateCubeMesh(Vector3 min, Vector3 max) { }

	// RVA: 0x1BEBF08 Offset: 0x1BEBF08 VA: 0x1BEBF08
	public static bool ArePostProcessesEnabled(Camera camera) { }

	// RVA: 0x1BEBF10 Offset: 0x1BEBF10 VA: 0x1BEBF10
	public static bool AreAnimatedMaterialsEnabled(Camera camera) { }

	// RVA: 0x1BEBF18 Offset: 0x1BEBF18 VA: 0x1BEBF18
	public static bool IsSceneLightingDisabled(Camera camera) { }

	// RVA: 0x1BEBF20 Offset: 0x1BEBF20 VA: 0x1BEBF20
	public static bool IsSceneViewFogEnabled(Camera camera) { }

	// RVA: 0x1BEBF28 Offset: 0x1BEBF28 VA: 0x1BEBF28
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDF50CC Offset: 0xDF50CC VA: 0xDF50CC
[Serializable]
