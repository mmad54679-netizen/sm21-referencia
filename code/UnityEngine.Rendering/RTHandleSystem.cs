// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 313496-313578

public class RTHandleSystem : IDisposable // TypeDefIndex: 5131
{
	// Fields
	private bool m_HardwareDynamicResRequested; // 0x10
	private bool m_ScaledRTSupportsMSAA; // 0x11
	private MSAASamples m_ScaledRTCurrentMSAASamples; // 0x14
	private HashSet<RTHandle> m_AutoSizedRTs; // 0x18
	private RTHandle[] m_AutoSizedRTsArray; // 0x20
	private HashSet<RTHandle> m_ResizeOnDemandRTs; // 0x28
	private RTHandleProperties m_RTHandleProperties; // 0x30
	private int m_MaxWidths; // 0x60
	private int m_MaxHeights; // 0x64

	// Properties
	public RTHandleProperties rtHandleProperties { get; }

	// Methods

	// RVA: 0x1DBAB90 Offset: 0x1DBAB90 VA: 0x1DBAB90
	public RTHandleProperties get_rtHandleProperties() { }

	// RVA: 0x1DBABA4 Offset: 0x1DBABA4 VA: 0x1DBABA4
	public void .ctor() { }

	// RVA: 0x1DBAC48 Offset: 0x1DBAC48 VA: 0x1DBAC48 Slot: 4
	public void Dispose() { }

	// RVA: 0x1DBADF0 Offset: 0x1DBADF0 VA: 0x1DBADF0
	public void Initialize(int width, int height, bool scaledRTsupportsMSAA, MSAASamples scaledRTMSAASamples) { }

	// RVA: 0x1DBAEF0 Offset: 0x1DBAEF0 VA: 0x1DBAEF0
	public void Release(RTHandle rth) { }

	// RVA: 0x1DBA7BC Offset: 0x1DBA7BC VA: 0x1DBA7BC
	internal void Remove(RTHandle rth) { }

	// RVA: 0x1DBAF00 Offset: 0x1DBAF00 VA: 0x1DBAF00
	public void SetReferenceSize(int width, int height, MSAASamples msaaSamples) { }

	// RVA: 0x1DBB580 Offset: 0x1DBB580 VA: 0x1DBB580
	public void SetHardwareDynamicResolutionState(bool enableHWDynamicRes) { }

	// RVA: 0x1DBB6B4 Offset: 0x1DBB6B4 VA: 0x1DBB6B4
	internal void SwitchResizeMode(RTHandle rth, RTHandleSystem.ResizeMode mode) { }

	// RVA: 0x1DBB7B8 Offset: 0x1DBB7B8 VA: 0x1DBB7B8
	private void DemandResize(RTHandle rth) { }

	// RVA: 0x1DBBA58 Offset: 0x1DBBA58 VA: 0x1DBBA58
	public int GetMaxWidth() { }

	// RVA: 0x1DBBA60 Offset: 0x1DBBA60 VA: 0x1DBBA60
	public int GetMaxHeight() { }

	// RVA: 0x1DBAC50 Offset: 0x1DBAC50 VA: 0x1DBAC50
	private void Dispose(bool disposing) { }

	// RVA: 0x1DBB230 Offset: 0x1DBB230 VA: 0x1DBB230
	private void Resize(int width, int height, MSAASamples msaaSamples, bool sizeChanged, bool msaaSampleChanged) { }

	// RVA: 0x1DBBA68 Offset: 0x1DBBA68 VA: 0x1DBBA68
	public RTHandle Alloc(int width, int height, int slices = 1, DepthBits depthBufferBits = 0, GraphicsFormat colorFormat = 4, FilterMode filterMode = 0, TextureWrapMode wrapMode = 0, TextureDimension dimension = 2, bool enableRandomWrite = False, bool useMipMap = False, bool autoGenerateMips = True, bool isShadowMap = False, int anisoLevel = 1, float mipMapBias = 0, MSAASamples msaaSamples = 1, bool bindTextureMS = False, bool useDynamicScale = False, RenderTextureMemoryless memoryless = 0, string name = "") { }

	// RVA: 0x1DBBF64 Offset: 0x1DBBF64 VA: 0x1DBBF64
	public RTHandle Alloc(Vector2 scaleFactor, int slices = 1, DepthBits depthBufferBits = 0, GraphicsFormat colorFormat = 4, FilterMode filterMode = 0, TextureWrapMode wrapMode = 0, TextureDimension dimension = 2, bool enableRandomWrite = False, bool useMipMap = False, bool autoGenerateMips = True, bool isShadowMap = False, int anisoLevel = 1, float mipMapBias = 0, bool enableMSAA = False, bool bindTextureMS = False, bool useDynamicScale = False, RenderTextureMemoryless memoryless = 0, string name = "") { }

	// RVA: 0x1DBC68C Offset: 0x1DBC68C VA: 0x1DBC68C
	public RTHandle Alloc(ScaleFunc scaleFunc, int slices = 1, DepthBits depthBufferBits = 0, GraphicsFormat colorFormat = 4, FilterMode filterMode = 0, TextureWrapMode wrapMode = 0, TextureDimension dimension = 2, bool enableRandomWrite = False, bool useMipMap = False, bool autoGenerateMips = True, bool isShadowMap = False, int anisoLevel = 1, float mipMapBias = 0, bool enableMSAA = False, bool bindTextureMS = False, bool useDynamicScale = False, RenderTextureMemoryless memoryless = 0, string name = "") { }

	// RVA: 0x1DBC134 Offset: 0x1DBC134 VA: 0x1DBC134
	private RTHandle AllocAutoSizedRenderTexture(int width, int height, int slices, DepthBits depthBufferBits, GraphicsFormat colorFormat, FilterMode filterMode, TextureWrapMode wrapMode, TextureDimension dimension, bool enableRandomWrite, bool useMipMap, bool autoGenerateMips, bool isShadowMap, int anisoLevel, float mipMapBias, bool enableMSAA, bool bindTextureMS, bool useDynamicScale, RenderTextureMemoryless memoryless, string name) { }

	// RVA: 0x1DBC89C Offset: 0x1DBC89C VA: 0x1DBC89C
	public RTHandle Alloc(Texture texture) { }

	// RVA: 0x1DBC970 Offset: 0x1DBC970 VA: 0x1DBC970
	private static RTHandle Alloc(RTHandle tex) { }

	// RVA: 0x1DBC9E4 Offset: 0x1DBC9E4 VA: 0x1DBC9E4
	internal string DumpRTInfo() { }
}

// Namespace: 
