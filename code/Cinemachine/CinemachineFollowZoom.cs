// namespace: Cinemachine
// kind: class
// source: dump.cs lines 356053-356080

public class CinemachineFollowZoom : CinemachineExtension // TypeDefIndex: 6155
{
	// Fields
	[TooltipAttribute] // RVA: 0xE0772C Offset: 0xE0772C VA: 0xE0772C
	public float m_Width; // 0x28
	[RangeAttribute] // RVA: 0xE07764 Offset: 0xE07764 VA: 0xE07764
	[TooltipAttribute] // RVA: 0xE07764 Offset: 0xE07764 VA: 0xE07764
	public float m_Damping; // 0x2C
	[RangeAttribute] // RVA: 0xE077B8 Offset: 0xE077B8 VA: 0xE077B8
	[TooltipAttribute] // RVA: 0xE077B8 Offset: 0xE077B8 VA: 0xE077B8
	public float m_MinFOV; // 0x30
	[RangeAttribute] // RVA: 0xE07810 Offset: 0xE07810 VA: 0xE07810
	[TooltipAttribute] // RVA: 0xE07810 Offset: 0xE07810 VA: 0xE07810
	public float m_MaxFOV; // 0x34

	// Methods

	// RVA: 0x1E897EC Offset: 0x1E897EC VA: 0x1E897EC
	private void OnValidate() { }

	// RVA: 0x1E898AC Offset: 0x1E898AC VA: 0x1E898AC Slot: 7
	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime) { }

	// RVA: 0x1E89BC4 Offset: 0x1E89BC4 VA: 0x1E89BC4
	public void .ctor() { }
}

// Namespace: 
