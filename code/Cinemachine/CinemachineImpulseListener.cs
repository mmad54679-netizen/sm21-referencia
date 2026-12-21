// namespace: Cinemachine
// kind: class
// source: dump.cs lines 360603-360623

public class CinemachineImpulseListener : CinemachineExtension // TypeDefIndex: 6273
{
	// Fields
	[TooltipAttribute] // RVA: 0xE0B7C8 Offset: 0xE0B7C8 VA: 0xE0B7C8
	[CinemachineImpulseChannelPropertyAttribute] // RVA: 0xE0B7C8 Offset: 0xE0B7C8 VA: 0xE0B7C8
	public int m_ChannelMask; // 0x28
	[TooltipAttribute] // RVA: 0xE0B814 Offset: 0xE0B814 VA: 0xE0B814
	public float m_Gain; // 0x2C
	[TooltipAttribute] // RVA: 0xE0B84C Offset: 0xE0B84C VA: 0xE0B84C
	public bool m_Use2DDistance; // 0x30

	// Methods

	// RVA: 0x1E92ABC Offset: 0x1E92ABC VA: 0x1E92ABC Slot: 7
	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime) { }

	// RVA: 0x1E93060 Offset: 0x1E93060 VA: 0x1E93060
	public void .ctor() { }
}

// Namespace: Cinemachine
