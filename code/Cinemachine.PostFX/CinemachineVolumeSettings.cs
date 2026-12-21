// namespace: Cinemachine.PostFX
// kind: class
// source: dump.cs lines 360845-360894

public class CinemachineVolumeSettings : CinemachineExtension // TypeDefIndex: 6283
{
	// Fields
	[TooltipAttribute] // RVA: 0xE0B8A4 Offset: 0xE0B8A4 VA: 0xE0B8A4
	public bool m_FocusTracksTarget; // 0x28
	[TooltipAttribute] // RVA: 0xE0B8DC Offset: 0xE0B8DC VA: 0xE0B8DC
	public float m_FocusOffset; // 0x2C
	[TooltipAttribute] // RVA: 0xE0B914 Offset: 0xE0B914 VA: 0xE0B914
	public VolumeProfile m_Profile; // 0x30
	private static string sVolumeOwnerName; // 0x0
	private static List<Volume> sVolumes; // 0x8

	// Properties
	public bool IsValid { get; }

	// Methods

	// RVA: 0x27F25CC Offset: 0x27F25CC VA: 0x27F25CC
	public bool get_IsValid() { }

	// RVA: 0x27F266C Offset: 0x27F266C VA: 0x27F266C
	public void InvalidateCachedProfile() { }

	// RVA: 0x27F2794 Offset: 0x27F2794 VA: 0x27F2794 Slot: 5
	protected override void OnDestroy() { }

	// RVA: 0x27F27BC Offset: 0x27F27BC VA: 0x27F27BC Slot: 7
	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime) { }

	// RVA: 0x27F2BEC Offset: 0x27F2BEC VA: 0x27F2BEC
	private static void OnCameraCut(CinemachineBrain brain) { }

	// RVA: 0x27F2BF0 Offset: 0x27F2BF0 VA: 0x27F2BF0
	private static void ApplyPostFX(CinemachineBrain brain) { }

	// RVA: 0x27F2E88 Offset: 0x27F2E88 VA: 0x27F2E88
	private static List<Volume> GetDynamicBrainVolumes(CinemachineBrain brain, int minVolumes) { }

	[RuntimeInitializeOnLoadMethodAttribute] // RVA: 0xE0D0E8 Offset: 0xE0D0E8 VA: 0xE0D0E8
	// RVA: 0x27F322C Offset: 0x27F322C VA: 0x27F322C
	private static void InitializeModule() { }

	// RVA: 0x27F33C0 Offset: 0x27F33C0 VA: 0x27F33C0
	public void .ctor() { }

	// RVA: 0x27F33C8 Offset: 0x27F33C8 VA: 0x27F33C8
	private static void .cctor() { }
}

// Namespace: 
