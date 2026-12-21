// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 280312-280401

public static class RenderPipelineManager // TypeDefIndex: 4284
{
	// Fields
	internal static RenderPipelineAsset s_CurrentPipelineAsset; // 0x0
	private static Camera[] s_Cameras; // 0x8
	private static int s_CameraCapacity; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDB40A8 Offset: 0xDB40A8 VA: 0xDB40A8
	[DebuggerBrowsableAttribute] // RVA: 0xDB40A8 Offset: 0xDB40A8 VA: 0xDB40A8
	private static RenderPipeline <currentPipeline>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDB40E4 Offset: 0xDB40E4 VA: 0xDB40E4
	[DebuggerBrowsableAttribute] // RVA: 0xDB40E4 Offset: 0xDB40E4 VA: 0xDB40E4
	private static Action<ScriptableRenderContext, Camera[]> beginFrameRendering; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xDB4120 Offset: 0xDB4120 VA: 0xDB4120
	[DebuggerBrowsableAttribute] // RVA: 0xDB4120 Offset: 0xDB4120 VA: 0xDB4120
	private static Action<ScriptableRenderContext, Camera> beginCameraRendering; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xDB415C Offset: 0xDB415C VA: 0xDB415C
	[DebuggerBrowsableAttribute] // RVA: 0xDB415C Offset: 0xDB415C VA: 0xDB415C
	private static Action<ScriptableRenderContext, Camera[]> endFrameRendering; // 0x30
	[DebuggerBrowsableAttribute] // RVA: 0xDB4198 Offset: 0xDB4198 VA: 0xDB4198
	[CompilerGeneratedAttribute] // RVA: 0xDB4198 Offset: 0xDB4198 VA: 0xDB4198
	private static Action<ScriptableRenderContext, Camera> endCameraRendering; // 0x38

	// Properties
	public static RenderPipeline currentPipeline { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDBB448 Offset: 0xDBB448 VA: 0xDBB448
	// RVA: 0x22FBBCC Offset: 0x22FBBCC VA: 0x22FBBCC
	public static RenderPipeline get_currentPipeline() { }

	[CompilerGeneratedAttribute] // RVA: 0xDBB458 Offset: 0xDBB458 VA: 0xDBB458
	// RVA: 0x22FBC34 Offset: 0x22FBC34 VA: 0x22FBC34
	private static void set_currentPipeline(RenderPipeline value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDBB468 Offset: 0xDBB468 VA: 0xDBB468
	// RVA: 0x22FBCA0 Offset: 0x22FBCA0 VA: 0x22FBCA0
	public static void add_beginFrameRendering(Action<ScriptableRenderContext, Camera[]> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDBB478 Offset: 0xDBB478 VA: 0xDBB478
	// RVA: 0x22FBD90 Offset: 0x22FBD90 VA: 0x22FBD90
	public static void remove_beginFrameRendering(Action<ScriptableRenderContext, Camera[]> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDBB488 Offset: 0xDBB488 VA: 0xDBB488
	// RVA: 0x22FBE80 Offset: 0x22FBE80 VA: 0x22FBE80
	public static void add_beginCameraRendering(Action<ScriptableRenderContext, Camera> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDBB498 Offset: 0xDBB498 VA: 0xDBB498
	// RVA: 0x22FBF70 Offset: 0x22FBF70 VA: 0x22FBF70
	public static void remove_beginCameraRendering(Action<ScriptableRenderContext, Camera> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDBB4A8 Offset: 0xDBB4A8 VA: 0xDBB4A8
	// RVA: 0x22FC060 Offset: 0x22FC060 VA: 0x22FC060
	public static void add_endCameraRendering(Action<ScriptableRenderContext, Camera> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDBB4B8 Offset: 0xDBB4B8 VA: 0xDBB4B8
	// RVA: 0x22FC150 Offset: 0x22FC150 VA: 0x22FC150
	public static void remove_endCameraRendering(Action<ScriptableRenderContext, Camera> value) { }

	// RVA: 0x22FACC4 Offset: 0x22FACC4 VA: 0x22FACC4
	internal static void BeginFrameRendering(ScriptableRenderContext context, Camera[] cameras) { }

	// RVA: 0x22FADD8 Offset: 0x22FADD8 VA: 0x22FADD8
	internal static void BeginCameraRendering(ScriptableRenderContext context, Camera camera) { }

	// RVA: 0x22FAEEC Offset: 0x22FAEEC VA: 0x22FAEEC
	internal static void EndFrameRendering(ScriptableRenderContext context, Camera[] cameras) { }

	// RVA: 0x22FB000 Offset: 0x22FB000 VA: 0x22FB000
	internal static void EndCameraRendering(ScriptableRenderContext context, Camera camera) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBB4C8 Offset: 0xDBB4C8 VA: 0xDBB4C8
	// RVA: 0x22FB664 Offset: 0x22FB664 VA: 0x22FB664
	internal static void CleanupRenderPipeline() { }

	// RVA: 0x22FC2E8 Offset: 0x22FC2E8 VA: 0x22FC2E8
	private static void GetCameras(ScriptableRenderContext context) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDBB4D8 Offset: 0xDBB4D8 VA: 0xDBB4D8
	// RVA: 0x22FC540 Offset: 0x22FC540 VA: 0x22FC540
	private static void DoRenderLoop_Internal(RenderPipelineAsset pipe, IntPtr loopPtr) { }

	// RVA: 0x22FB8A0 Offset: 0x22FB8A0 VA: 0x22FB8A0
	internal static void PrepareRenderPipeline(RenderPipelineAsset pipelineAsset) { }

	// RVA: 0x22FC6C8 Offset: 0x22FC6C8 VA: 0x22FC6C8
	private static void .cctor() { }
}

// Namespace: UnityEngine.Rendering
