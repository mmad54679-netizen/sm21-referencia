// namespace: Cinemachine
// kind: class
// source: dump.cs lines 357309-357356

public class CinemachineBasicMultiChannelPerlin : CinemachineComponentBase // TypeDefIndex: 6185
{
	// Fields
	[TooltipAttribute] // RVA: 0xE088A4 Offset: 0xE088A4 VA: 0xE088A4
	[FormerlySerializedAsAttribute] // RVA: 0xE088A4 Offset: 0xE088A4 VA: 0xE088A4
	[NoiseSettingsPropertyAttribute] // RVA: 0xE088A4 Offset: 0xE088A4 VA: 0xE088A4
	public NoiseSettings m_NoiseProfile; // 0x50
	[TooltipAttribute] // RVA: 0xE08914 Offset: 0xE08914 VA: 0xE08914
	public Vector3 m_PivotOffset; // 0x58
	[TooltipAttribute] // RVA: 0xE0894C Offset: 0xE0894C VA: 0xE0894C
	public float m_AmplitudeGain; // 0x64
	[TooltipAttribute] // RVA: 0xE08984 Offset: 0xE08984 VA: 0xE08984
	public float m_FrequencyGain; // 0x68
	private bool mInitialized; // 0x6C
	private float mNoiseTime; // 0x70
	[SerializeField] // RVA: 0xE089BC Offset: 0xE089BC VA: 0xE089BC
	[HideInInspector] // RVA: 0xE089BC Offset: 0xE089BC VA: 0xE089BC
	private Vector3 mNoiseOffsets; // 0x74

	// Properties
	public override bool IsValid { get; }
	public override CinemachineCore.Stage Stage { get; }

	// Methods

	// RVA: 0x22806CC Offset: 0x22806CC VA: 0x22806CC Slot: 4
	public override bool get_IsValid() { }

	// RVA: 0x228075C Offset: 0x228075C VA: 0x228075C Slot: 6
	public override CinemachineCore.Stage get_Stage() { }

	// RVA: 0x2280764 Offset: 0x2280764 VA: 0x2280764 Slot: 7
	public override void MutateCameraState(ref CameraState curState, float deltaTime) { }

	// RVA: 0x2280C04 Offset: 0x2280C04 VA: 0x2280C04
	public void ReSeed() { }

	// RVA: 0x2280B3C Offset: 0x2280B3C VA: 0x2280B3C
	private void Initialize() { }

	// RVA: 0x2280CB0 Offset: 0x2280CB0 VA: 0x2280CB0
	public void .ctor() { }
}

// Namespace: Cinemachine
[DocumentationSortingAttribute] // RVA: 0xE05FA0 Offset: 0xE05FA0 VA: 0xE05FA0
[AddComponentMenu] // RVA: 0xE05FA0 Offset: 0xE05FA0 VA: 0xE05FA0
[SaveDuringPlayAttribute] // RVA: 0xE05FA0 Offset: 0xE05FA0 VA: 0xE05FA0
