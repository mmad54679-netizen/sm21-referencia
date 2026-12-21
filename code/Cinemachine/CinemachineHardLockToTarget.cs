// namespace: Cinemachine
// kind: class
// source: dump.cs lines 357813-357842

public class CinemachineHardLockToTarget : CinemachineComponentBase // TypeDefIndex: 6194
{
	// Fields
	[TooltipAttribute] // RVA: 0xE09AE4 Offset: 0xE09AE4 VA: 0xE09AE4
	public float m_Damping; // 0x50
	private Vector3 m_PreviousTargetPosition; // 0x54

	// Properties
	public override bool IsValid { get; }
	public override CinemachineCore.Stage Stage { get; }

	// Methods

	// RVA: 0x1E91C40 Offset: 0x1E91C40 VA: 0x1E91C40 Slot: 4
	public override bool get_IsValid() { }

	// RVA: 0x1E91CE0 Offset: 0x1E91CE0 VA: 0x1E91CE0 Slot: 6
	public override CinemachineCore.Stage get_Stage() { }

	// RVA: 0x1E91CE8 Offset: 0x1E91CE8 VA: 0x1E91CE8 Slot: 7
	public override void MutateCameraState(ref CameraState curState, float deltaTime) { }

	// RVA: 0x1E91E20 Offset: 0x1E91E20 VA: 0x1E91E20
	public void .ctor() { }
}

// Namespace: Cinemachine
[DocumentationSortingAttribute] // RVA: 0xE06120 Offset: 0xE06120 VA: 0xE06120
[AddComponentMenu] // RVA: 0xE06120 Offset: 0xE06120 VA: 0xE06120
[SaveDuringPlayAttribute] // RVA: 0xE06120 Offset: 0xE06120 VA: 0xE06120
