// namespace: (global)
// kind: class
// source: dump.cs lines 355023-355042

public class CinemachineCameraOffset : CinemachineExtension // TypeDefIndex: 6127
{
	// Fields
	[TooltipAttribute] // RVA: 0xE06878 Offset: 0xE06878 VA: 0xE06878
	public Vector3 m_Offset; // 0x28
	[TooltipAttribute] // RVA: 0xE068B0 Offset: 0xE068B0 VA: 0xE068B0
	public CinemachineCore.Stage m_ApplyAfter; // 0x34
	[TooltipAttribute] // RVA: 0xE068E8 Offset: 0xE068E8 VA: 0xE068E8
	public bool m_PreserveComposition; // 0x38

	// Methods

	// RVA: 0x27F8350 Offset: 0x27F8350 VA: 0x27F8350 Slot: 7
	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime) { }

	// RVA: 0x27F8780 Offset: 0x27F8780 VA: 0x27F8780
	public void .ctor() { }
}

// Namespace: 
