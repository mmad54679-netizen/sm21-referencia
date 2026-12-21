// namespace: UnityEngine.Rendering.Universal
// kind: struct
// source: dump.cs lines 344482-344544

public struct CameraData // TypeDefIndex: 5837
{
	// Fields
	private Matrix4x4 m_ViewMatrix; // 0x0
	private Matrix4x4 m_ProjectionMatrix; // 0x40
	public Camera camera; // 0x80
	public CameraRenderType renderType; // 0x88
	public RenderTexture targetTexture; // 0x90
	public RenderTextureDescriptor cameraTargetDescriptor; // 0x98
	internal Rect pixelRect; // 0xCC
	internal int pixelWidth; // 0xDC
	internal int pixelHeight; // 0xE0
	internal float aspectRatio; // 0xE4
	public float renderScale; // 0xE8
	public bool clearDepth; // 0xEC
	public CameraType cameraType; // 0xF0
	public bool isDefaultViewport; // 0xF4
	public bool isHdrEnabled; // 0xF5
	public bool requiresDepthTexture; // 0xF6
	public bool requiresOpaqueTexture; // 0xF7
	public bool isSceneViewCamera; // 0xF8
	public SortingCriteria defaultOpaqueSortFlags; // 0xFC
	public bool isStereoEnabled; // 0x100
	internal int numberOfXRPasses; // 0x104
	internal bool isXRMultipass; // 0x108
	public float maxShadowDistance; // 0x10C
	public bool postProcessEnabled; // 0x110
	public IEnumerator<Action<RenderTargetIdentifier, CommandBuffer>> captureActions; // 0x118
	public LayerMask volumeLayerMask; // 0x120
	public Transform volumeTrigger; // 0x128
	public bool isStopNaNEnabled; // 0x130
	public bool isDitheringEnabled; // 0x131
	public AntialiasingMode antialiasing; // 0x134
	public AntialiasingQuality antialiasingQuality; // 0x138
	internal ScriptableRenderer renderer; // 0x140
	public bool resolveFinalTarget; // 0x148

	// Properties
	public bool isPreviewCamera { get; }

	// Methods

	// RVA: 0xF40D2C Offset: 0xF40D2C VA: 0xF40D2C
	internal void SetViewAndProjectionMatrix(Matrix4x4 viewMatrix, Matrix4x4 projectionMatrix) { }

	// RVA: 0xF40D74 Offset: 0xF40D74 VA: 0xF40D74
	public Matrix4x4 GetViewMatrix() { }

	// RVA: 0xF40D88 Offset: 0xF40D88 VA: 0xF40D88
	public Matrix4x4 GetProjectionMatrix() { }

	// RVA: 0xF40D9C Offset: 0xF40D9C VA: 0xF40D9C
	public Matrix4x4 GetGPUProjectionMatrix() { }

	// RVA: 0xF40DEC Offset: 0xF40DEC VA: 0xF40DEC
	public bool get_isPreviewCamera() { }

	// RVA: 0xF40DFC Offset: 0xF40DFC VA: 0xF40DFC
	public bool IsCameraProjectionMatrixFlipped() { }
}

// Namespace: UnityEngine.Rendering.Universal
[MovedFromAttribute] // RVA: 0xDFEE20 Offset: 0xDFEE20 VA: 0xDFEE20
