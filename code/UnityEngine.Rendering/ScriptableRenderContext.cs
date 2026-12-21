// namespace: UnityEngine.Rendering
// kind: struct
// source: dump.cs lines 280543-280688

public struct ScriptableRenderContext : IEquatable<ScriptableRenderContext> // TypeDefIndex: 4289
{
	// Fields
	private IntPtr m_Ptr; // 0x0

	// Methods

	[FreeFunctionAttribute] // RVA: 0xDBB4E8 Offset: 0xDBB4E8 VA: 0xDBB4E8
	// RVA: 0x22FDDB0 Offset: 0x22FDDB0 VA: 0x22FDDB0
	private static void Internal_Cull(ref ScriptableCullingParameters parameters, ScriptableRenderContext renderLoop, IntPtr results) { }

	[FreeFunctionAttribute] // RVA: 0xDBB520 Offset: 0xDBB520 VA: 0xDBB520
	// RVA: 0x22FDE64 Offset: 0x22FDE64 VA: 0x22FDE64
	internal static void InitializeSortSettings(Camera camera, out SortingSettings sortingSettings) { }

	// RVA: 0xF54984 Offset: 0xF54984 VA: 0xF54984
	private void Submit_Internal() { }

	// RVA: 0xF549C4 Offset: 0xF549C4 VA: 0xF549C4
	private int GetNumberOfCameras_Internal() { }

	// RVA: 0xF54A04 Offset: 0xF54A04 VA: 0xF54A04
	private Camera GetCamera_Internal(int index) { }

	// RVA: 0xF54A54 Offset: 0xF54A54 VA: 0xF54A54
	private void DrawRenderers_Internal(IntPtr cullResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, IntPtr renderTypes, IntPtr stateBlocks, int stateCount) { }

	// RVA: 0xF54ADC Offset: 0xF54ADC VA: 0xF54ADC
	private void DrawShadows_Internal(IntPtr shadowDrawingSettings) { }

	// RVA: 0xF54B2C Offset: 0xF54B2C VA: 0xF54B2C
	private void ExecuteCommandBuffer_Internal(CommandBuffer commandBuffer) { }

	// RVA: 0xF54B7C Offset: 0xF54B7C VA: 0xF54B7C
	private void SetupCameraProperties_Internal(Camera camera, bool stereoSetup, int eye) { }

	// RVA: 0xF54BE4 Offset: 0xF54BE4 VA: 0xF54BE4
	private void StereoEndRender_Internal(Camera camera, int eye, bool isFinalPass) { }

	// RVA: 0xF54C4C Offset: 0xF54C4C VA: 0xF54C4C
	private void StartMultiEye_Internal(Camera camera, int eye) { }

	// RVA: 0xF54CA4 Offset: 0xF54CA4 VA: 0xF54CA4
	private void StopMultiEye_Internal(Camera camera) { }

	// RVA: 0xF54CF4 Offset: 0xF54CF4 VA: 0xF54CF4
	private void DrawSkybox_Internal(Camera camera) { }

	// RVA: 0xF54D44 Offset: 0xF54D44 VA: 0xF54D44
	private void InvokeOnRenderObjectCallback_Internal() { }

	// RVA: 0xF54D84 Offset: 0xF54D84 VA: 0xF54D84
	internal void .ctor(IntPtr ptr) { }

	// RVA: 0xF54D8C Offset: 0xF54D8C VA: 0xF54D8C
	public void Submit() { }

	// RVA: 0xF54DCC Offset: 0xF54DCC VA: 0xF54DCC
	internal int GetNumberOfCameras() { }

	// RVA: 0xF54E0C Offset: 0xF54E0C VA: 0xF54E0C
	internal Camera GetCamera(int index) { }

	// RVA: 0xF54E5C Offset: 0xF54E5C VA: 0xF54E5C
	public void DrawRenderers(CullingResults cullingResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings) { }

	// RVA: 0xF54E64 Offset: 0xF54E64 VA: 0xF54E64
	public void DrawRenderers(CullingResults cullingResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, ref RenderStateBlock stateBlock) { }

	// RVA: 0xF54E6C Offset: 0xF54E6C VA: 0xF54E6C
	public void DrawShadows(ref ShadowDrawingSettings settings) { }

	// RVA: 0xF54E74 Offset: 0xF54E74 VA: 0xF54E74
	public void ExecuteCommandBuffer(CommandBuffer commandBuffer) { }

	// RVA: 0xF54E7C Offset: 0xF54E7C VA: 0xF54E7C
	public void SetupCameraProperties(Camera camera, bool stereoSetup, int eye) { }

	// RVA: 0xF54EE4 Offset: 0xF54EE4 VA: 0xF54EE4
	public void StereoEndRender(Camera camera, int eye, bool isFinalPass) { }

	// RVA: 0xF54F4C Offset: 0xF54F4C VA: 0xF54F4C
	public void StartMultiEye(Camera camera, int eye) { }

	// RVA: 0xF54FA4 Offset: 0xF54FA4 VA: 0xF54FA4
	public void StopMultiEye(Camera camera) { }

	// RVA: 0xF54FF4 Offset: 0xF54FF4 VA: 0xF54FF4
	public void DrawSkybox(Camera camera) { }

	// RVA: 0xF55044 Offset: 0xF55044 VA: 0xF55044
	public void InvokeOnRenderObjectCallback() { }

	// RVA: 0xF55084 Offset: 0xF55084 VA: 0xF55084
	public CullingResults Cull(ref ScriptableCullingParameters parameters) { }

	// RVA: 0xF5508C Offset: 0xF5508C VA: 0xF5508C Slot: 4
	public bool Equals(ScriptableRenderContext other) { }

	// RVA: 0xF55094 Offset: 0xF55094 VA: 0xF55094 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0xF5509C Offset: 0xF5509C VA: 0xF5509C Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x22FDE0C Offset: 0x22FDE0C VA: 0x22FDE0C
	private static void Internal_Cull_Injected(ref ScriptableCullingParameters parameters, ref ScriptableRenderContext renderLoop, IntPtr results) { }

	// RVA: 0x22FDEF4 Offset: 0x22FDEF4 VA: 0x22FDEF4
	private static void Submit_Internal_Injected(ref ScriptableRenderContext _unity_self) { }

	// RVA: 0x22FDF74 Offset: 0x22FDF74 VA: 0x22FDF74
	private static int GetNumberOfCameras_Internal_Injected(ref ScriptableRenderContext _unity_self) { }

	// RVA: 0x22FE004 Offset: 0x22FE004 VA: 0x22FE004
	private static Camera GetCamera_Internal_Injected(ref ScriptableRenderContext _unity_self, int index) { }

	// RVA: 0x22FE0DC Offset: 0x22FE0DC VA: 0x22FE0DC
	private static void DrawRenderers_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr cullResults, ref DrawingSettings drawingSettings, ref FilteringSettings filteringSettings, IntPtr renderTypes, IntPtr stateBlocks, int stateCount) { }

	// RVA: 0x22FE1B4 Offset: 0x22FE1B4 VA: 0x22FE1B4
	private static void DrawShadows_Internal_Injected(ref ScriptableRenderContext _unity_self, IntPtr shadowDrawingSettings) { }

	// RVA: 0x22FE254 Offset: 0x22FE254 VA: 0x22FE254
	private static void ExecuteCommandBuffer_Internal_Injected(ref ScriptableRenderContext _unity_self, CommandBuffer commandBuffer) { }

	// RVA: 0x22FE30C Offset: 0x22FE30C VA: 0x22FE30C
	private static void SetupCameraProperties_Internal_Injected(ref ScriptableRenderContext _unity_self, Camera camera, bool stereoSetup, int eye) { }

	// RVA: 0x22FE3DC Offset: 0x22FE3DC VA: 0x22FE3DC
	private static void StereoEndRender_Internal_Injected(ref ScriptableRenderContext _unity_self, Camera camera, int eye, bool isFinalPass) { }

	// RVA: 0x22FE49C Offset: 0x22FE49C VA: 0x22FE49C
	private static void StartMultiEye_Internal_Injected(ref ScriptableRenderContext _unity_self, Camera camera, int eye) { }

	// RVA: 0x22FE544 Offset: 0x22FE544 VA: 0x22FE544
	private static void StopMultiEye_Internal_Injected(ref ScriptableRenderContext _unity_self, Camera camera) { }

	// RVA: 0x22FE5E4 Offset: 0x22FE5E4 VA: 0x22FE5E4
	private static void DrawSkybox_Internal_Injected(ref ScriptableRenderContext _unity_self, Camera camera) { }

	// RVA: 0x22FE674 Offset: 0x22FE674 VA: 0x22FE674
	private static void InvokeOnRenderObjectCallback_Internal_Injected(ref ScriptableRenderContext _unity_self) { }
}

// Namespace: UnityEngine.Rendering
