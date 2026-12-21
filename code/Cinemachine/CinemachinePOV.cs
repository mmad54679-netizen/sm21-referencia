// namespace: Cinemachine
// kind: class
// source: dump.cs lines 358043-358094

public class CinemachinePOV : CinemachineComponentBase // TypeDefIndex: 6201
{
	// Fields
	[TooltipAttribute] // RVA: 0xE09D68 Offset: 0xE09D68 VA: 0xE09D68
	public bool m_ApplyBeforeBody; // 0x50
	public CinemachinePOV.RecenterTargetMode m_RecenterTarget; // 0x54
	[TooltipAttribute] // RVA: 0xE09DA0 Offset: 0xE09DA0 VA: 0xE09DA0
	[AxisStatePropertyAttribute] // RVA: 0xE09DA0 Offset: 0xE09DA0 VA: 0xE09DA0
	public AxisState m_VerticalAxis; // 0x58
	[TooltipAttribute] // RVA: 0xE09DEC Offset: 0xE09DEC VA: 0xE09DEC
	public AxisState.Recentering m_VerticalRecentering; // 0xB0
	[TooltipAttribute] // RVA: 0xE09E24 Offset: 0xE09E24 VA: 0xE09E24
	[AxisStatePropertyAttribute] // RVA: 0xE09E24 Offset: 0xE09E24 VA: 0xE09E24
	public AxisState m_HorizontalAxis; // 0xD0
	[TooltipAttribute] // RVA: 0xE09E70 Offset: 0xE09E70 VA: 0xE09E70
	public AxisState.Recentering m_HorizontalRecentering; // 0x128

	// Properties
	public override bool IsValid { get; }
	public override CinemachineCore.Stage Stage { get; }

	// Methods

	// RVA: 0x1E9694C Offset: 0x1E9694C VA: 0x1E9694C Slot: 4
	public override bool get_IsValid() { }

	// RVA: 0x1E96954 Offset: 0x1E96954 VA: 0x1E96954 Slot: 6
	public override CinemachineCore.Stage get_Stage() { }

	// RVA: 0x1E9695C Offset: 0x1E9695C VA: 0x1E9695C
	private void OnValidate() { }

	// RVA: 0x1E969A4 Offset: 0x1E969A4 VA: 0x1E969A4 Slot: 5
	public override void PrePipelineMutateCameraState(ref CameraState curState, float deltaTime) { }

	// RVA: 0x1E96CD4 Offset: 0x1E96CD4 VA: 0x1E96CD4 Slot: 7
	public override void MutateCameraState(ref CameraState curState, float deltaTime) { }

	// RVA: 0x1E969B4 Offset: 0x1E969B4 VA: 0x1E969B4
	private void ApplyPOV(ref CameraState curState, float deltaTime) { }

	// RVA: 0x1E96CE4 Offset: 0x1E96CE4 VA: 0x1E96CE4
	public Vector2 GetRecenterTarget() { }

	// RVA: 0x1E96FA8 Offset: 0x1E96FA8 VA: 0x1E96FA8 Slot: 8
	public override bool OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime, ref CinemachineVirtualCameraBase.TransitionParams transitionParams) { }

	// RVA: 0x1E974D4 Offset: 0x1E974D4 VA: 0x1E974D4
	public void .ctor() { }
}

// Namespace: 
