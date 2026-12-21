// namespace: Cinemachine
// kind: class
// source: dump.cs lines 358108-358138

public class CinemachineSameAsFollowTarget : CinemachineComponentBase // TypeDefIndex: 6203
{
	// Fields
	[TooltipAttribute] // RVA: 0xE09EA8 Offset: 0xE09EA8 VA: 0xE09EA8
	[FormerlySerializedAsAttribute] // RVA: 0xE09EA8 Offset: 0xE09EA8 VA: 0xE09EA8
	public float m_Damping; // 0x50
	private Quaternion m_PreviousReferenceOrientation; // 0x54

	// Properties
	public override bool IsValid { get; }
	public override CinemachineCore.Stage Stage { get; }

	// Methods

	// RVA: 0x1E9929C Offset: 0x1E9929C VA: 0x1E9929C Slot: 4
	public override bool get_IsValid() { }

	// RVA: 0x1E9933C Offset: 0x1E9933C VA: 0x1E9933C Slot: 6
	public override CinemachineCore.Stage get_Stage() { }

	// RVA: 0x1E99344 Offset: 0x1E99344 VA: 0x1E99344 Slot: 7
	public override void MutateCameraState(ref CameraState curState, float deltaTime) { }

	// RVA: 0x1E994BC Offset: 0x1E994BC VA: 0x1E994BC
	public void .ctor() { }
}

// Namespace: Cinemachine
[DocumentationSortingAttribute] // RVA: 0xE062A0 Offset: 0xE062A0 VA: 0xE062A0
[AddComponentMenu] // RVA: 0xE062A0 Offset: 0xE062A0 VA: 0xE062A0
[SaveDuringPlayAttribute] // RVA: 0xE062A0 Offset: 0xE062A0 VA: 0xE062A0
