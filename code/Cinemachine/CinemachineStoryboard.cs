// namespace: Cinemachine
// kind: class
// source: dump.cs lines 356825-356894

public class CinemachineStoryboard : CinemachineExtension // TypeDefIndex: 6172
{
	// Fields
	[TooltipAttribute] // RVA: 0xE08330 Offset: 0xE08330 VA: 0xE08330
	public static bool s_StoryboardGlobalMute; // 0x0
	[TooltipAttribute] // RVA: 0xE08368 Offset: 0xE08368 VA: 0xE08368
	public bool m_ShowImage; // 0x28
	[TooltipAttribute] // RVA: 0xE083A0 Offset: 0xE083A0 VA: 0xE083A0
	public Texture m_Image; // 0x30
	[TooltipAttribute] // RVA: 0xE083D8 Offset: 0xE083D8 VA: 0xE083D8
	public CinemachineStoryboard.FillStrategy m_Aspect; // 0x38
	[TooltipAttribute] // RVA: 0xE08410 Offset: 0xE08410 VA: 0xE08410
	[RangeAttribute] // RVA: 0xE08410 Offset: 0xE08410 VA: 0xE08410
	public float m_Alpha; // 0x3C
	[TooltipAttribute] // RVA: 0xE08464 Offset: 0xE08464 VA: 0xE08464
	public Vector2 m_Center; // 0x40
	[TooltipAttribute] // RVA: 0xE0849C Offset: 0xE0849C VA: 0xE0849C
	public Vector3 m_Rotation; // 0x48
	[TooltipAttribute] // RVA: 0xE084D4 Offset: 0xE084D4 VA: 0xE084D4
	public Vector2 m_Scale; // 0x54
	[TooltipAttribute] // RVA: 0xE0850C Offset: 0xE0850C VA: 0xE0850C
	public bool m_SyncScale; // 0x5C
	[TooltipAttribute] // RVA: 0xE08544 Offset: 0xE08544 VA: 0xE08544
	public bool m_MuteCamera; // 0x5D
	[RangeAttribute] // RVA: 0xE0857C Offset: 0xE0857C VA: 0xE0857C
	[TooltipAttribute] // RVA: 0xE0857C Offset: 0xE0857C VA: 0xE0857C
	public float m_SplitView; // 0x60
	private List<CinemachineStoryboard.CanvasInfo> mCanvasInfo; // 0x68

	// Properties
	private string CanvasName { get; }

	// Methods

	// RVA: 0x1E9BE58 Offset: 0x1E9BE58 VA: 0x1E9BE58 Slot: 7
	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float wipeAmountTime) { }

	// RVA: 0x1E9BF50 Offset: 0x1E9BF50 VA: 0x1E9BF50 Slot: 6
	protected override void ConnectToVcam(bool connect) { }

	// RVA: 0x1E9C28C Offset: 0x1E9C28C VA: 0x1E9C28C
	private string get_CanvasName() { }

	// RVA: 0x1E9C320 Offset: 0x1E9C320 VA: 0x1E9C320
	private void CameraUpdatedCallback(CinemachineBrain brain) { }

	// RVA: 0x1E9C504 Offset: 0x1E9C504 VA: 0x1E9C504
	private CinemachineStoryboard.CanvasInfo LocateMyCanvas(CinemachineBrain parent, bool createIfNotFound) { }

	// RVA: 0x1E9C864 Offset: 0x1E9C864 VA: 0x1E9C864
	private void CreateCanvas(CinemachineStoryboard.CanvasInfo ci) { }

	// RVA: 0x1E9C0B0 Offset: 0x1E9C0B0 VA: 0x1E9C0B0
	private void DestroyCanvas() { }

	// RVA: 0x1E9CBF0 Offset: 0x1E9CBF0 VA: 0x1E9CBF0
	private void PlaceImage(CinemachineStoryboard.CanvasInfo ci, float alpha) { }

	// RVA: 0x1E9D268 Offset: 0x1E9D268 VA: 0x1E9D268
	private static void StaticBlendingHandler(CinemachineBrain brain) { }

	[RuntimeInitializeOnLoadMethodAttribute] // RVA: 0xE0CAB8 Offset: 0xE0CAB8 VA: 0xE0CAB8
	// RVA: 0x1E9D468 Offset: 0x1E9D468 VA: 0x1E9D468
	private static void InitializeModule() { }

	// RVA: 0x1E9D574 Offset: 0x1E9D574 VA: 0x1E9D574
	public void .ctor() { }
}

// Namespace: 
