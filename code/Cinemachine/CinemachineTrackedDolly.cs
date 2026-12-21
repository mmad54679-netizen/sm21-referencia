// namespace: Cinemachine
// kind: class
// source: dump.cs lines 358139-358203

public class CinemachineTrackedDolly : CinemachineComponentBase // TypeDefIndex: 6204
{
	// Fields
	[TooltipAttribute] // RVA: 0xE09F08 Offset: 0xE09F08 VA: 0xE09F08
	public CinemachinePathBase m_Path; // 0x50
	[TooltipAttribute] // RVA: 0xE09F40 Offset: 0xE09F40 VA: 0xE09F40
	public float m_PathPosition; // 0x58
	[TooltipAttribute] // RVA: 0xE09F78 Offset: 0xE09F78 VA: 0xE09F78
	public CinemachinePathBase.PositionUnits m_PositionUnits; // 0x5C
	[TooltipAttribute] // RVA: 0xE09FB0 Offset: 0xE09FB0 VA: 0xE09FB0
	public Vector3 m_PathOffset; // 0x60
	[RangeAttribute] // RVA: 0xE09FE8 Offset: 0xE09FE8 VA: 0xE09FE8
	[TooltipAttribute] // RVA: 0xE09FE8 Offset: 0xE09FE8 VA: 0xE09FE8
	public float m_XDamping; // 0x6C
	[RangeAttribute] // RVA: 0xE0A03C Offset: 0xE0A03C VA: 0xE0A03C
	[TooltipAttribute] // RVA: 0xE0A03C Offset: 0xE0A03C VA: 0xE0A03C
	public float m_YDamping; // 0x70
	[RangeAttribute] // RVA: 0xE0A090 Offset: 0xE0A090 VA: 0xE0A090
	[TooltipAttribute] // RVA: 0xE0A090 Offset: 0xE0A090 VA: 0xE0A090
	public float m_ZDamping; // 0x74
	[TooltipAttribute] // RVA: 0xE0A0E4 Offset: 0xE0A0E4 VA: 0xE0A0E4
	public CinemachineTrackedDolly.CameraUpMode m_CameraUp; // 0x78
	[RangeAttribute] // RVA: 0xE0A11C Offset: 0xE0A11C VA: 0xE0A11C
	[TooltipAttribute] // RVA: 0xE0A11C Offset: 0xE0A11C VA: 0xE0A11C
	public float m_PitchDamping; // 0x7C
	[RangeAttribute] // RVA: 0xE0A170 Offset: 0xE0A170 VA: 0xE0A170
	[TooltipAttribute] // RVA: 0xE0A170 Offset: 0xE0A170 VA: 0xE0A170
	public float m_YawDamping; // 0x80
	[RangeAttribute] // RVA: 0xE0A1C4 Offset: 0xE0A1C4 VA: 0xE0A1C4
	[TooltipAttribute] // RVA: 0xE0A1C4 Offset: 0xE0A1C4 VA: 0xE0A1C4
	public float m_RollDamping; // 0x84
	[TooltipAttribute] // RVA: 0xE0A218 Offset: 0xE0A218 VA: 0xE0A218
	public CinemachineTrackedDolly.AutoDolly m_AutoDolly; // 0x88
	private float m_PreviousPathPosition; // 0x98
	private Quaternion m_PreviousOrientation; // 0x9C
	private Vector3 m_PreviousCameraPosition; // 0xAC

	// Properties
	public override bool IsValid { get; }
	public override CinemachineCore.Stage Stage { get; }
	private Vector3 AngularDamping { get; }

	// Methods

	// RVA: 0x1E9EE54 Offset: 0x1E9EE54 VA: 0x1E9EE54 Slot: 4
	public override bool get_IsValid() { }

	// RVA: 0x1E9EEE4 Offset: 0x1E9EEE4 VA: 0x1E9EEE4 Slot: 6
	public override CinemachineCore.Stage get_Stage() { }

	// RVA: 0x1E9EEEC Offset: 0x1E9EEEC VA: 0x1E9EEEC Slot: 7
	public override void MutateCameraState(ref CameraState curState, float deltaTime) { }

	// RVA: 0x1E9F7E8 Offset: 0x1E9F7E8 VA: 0x1E9F7E8
	private Quaternion GetCameraOrientationAtPathPoint(Quaternion pathOrientation, Vector3 up) { }

	// RVA: 0x1E9FA90 Offset: 0x1E9FA90 VA: 0x1E9FA90
	private Vector3 get_AngularDamping() { }

	// RVA: 0x1E9FB60 Offset: 0x1E9FB60 VA: 0x1E9FB60
	public void .ctor() { }
}

// Namespace: 
[DocumentationSortingAttribute] // RVA: 0xE067B0 Offset: 0xE067B0 VA: 0xE067B0
