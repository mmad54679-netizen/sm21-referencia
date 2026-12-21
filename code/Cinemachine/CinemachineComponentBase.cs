// namespace: Cinemachine
// kind: class
// source: dump.cs lines 359098-359192

public abstract class CinemachineComponentBase : MonoBehaviour // TypeDefIndex: 6223
{
	// Fields
	protected const float Epsilon = 0.0001;
	private CinemachineVirtualCameraBase m_vcamOwner; // 0x18
	private Transform mCachedFollowTarget; // 0x20
	private CinemachineVirtualCameraBase mCachedFollowTargetVcam; // 0x28
	private ICinemachineTargetGroup mCachedFollowTargetGroup; // 0x30
	private Transform mCachedLookAtTarget; // 0x38
	private CinemachineVirtualCameraBase mCachedLookAtTargetVcam; // 0x40
	private ICinemachineTargetGroup mCachedLookAtTargetGroup; // 0x48

	// Properties
	public CinemachineVirtualCameraBase VirtualCamera { get; }
	public Transform FollowTarget { get; }
	public Transform LookAtTarget { get; }
	public ICinemachineTargetGroup AbstractFollowTargetGroup { get; }
	public CinemachineTargetGroup FollowTargetGroup { get; }
	public Vector3 FollowTargetPosition { get; }
	public Quaternion FollowTargetRotation { get; }
	public ICinemachineTargetGroup AbstractLookAtTargetGroup { get; }
	public CinemachineTargetGroup LookAtTargetGroup { get; }
	public Vector3 LookAtTargetPosition { get; }
	public Quaternion LookAtTargetRotation { get; }
	public CameraState VcamState { get; }
	public abstract bool IsValid { get; }
	public abstract CinemachineCore.Stage Stage { get; }

	// Methods

	// RVA: 0x228C880 Offset: 0x228C880 VA: 0x228C880
	public CinemachineVirtualCameraBase get_VirtualCamera() { }

	// RVA: 0x228C9D4 Offset: 0x228C9D4 VA: 0x228C9D4
	public Transform get_FollowTarget() { }

	// RVA: 0x228CA80 Offset: 0x228CA80 VA: 0x228CA80
	public Transform get_LookAtTarget() { }

	// RVA: 0x228CB2C Offset: 0x228CB2C VA: 0x228CB2C
	private void UpdateFollowTargetCache() { }

	// RVA: 0x228CBF4 Offset: 0x228CBF4 VA: 0x228CBF4
	public ICinemachineTargetGroup get_AbstractFollowTargetGroup() { }

	// RVA: 0x228CC90 Offset: 0x228CC90 VA: 0x228CC90
	public CinemachineTargetGroup get_FollowTargetGroup() { }

	// RVA: 0x228CD18 Offset: 0x228CD18 VA: 0x228CD18
	public Vector3 get_FollowTargetPosition() { }

	// RVA: 0x228CEA4 Offset: 0x228CEA4 VA: 0x228CEA4
	public Quaternion get_FollowTargetRotation() { }

	// RVA: 0x228D074 Offset: 0x228D074 VA: 0x228D074
	private void UpdateLookAtTargetCache() { }

	// RVA: 0x228D13C Offset: 0x228D13C VA: 0x228D13C
	public ICinemachineTargetGroup get_AbstractLookAtTargetGroup() { }

	// RVA: 0x228D1D8 Offset: 0x228D1D8 VA: 0x228D1D8
	public CinemachineTargetGroup get_LookAtTargetGroup() { }

	// RVA: 0x228D260 Offset: 0x228D260 VA: 0x228D260
	public Vector3 get_LookAtTargetPosition() { }

	// RVA: 0x228D3EC Offset: 0x228D3EC VA: 0x228D3EC
	public Quaternion get_LookAtTargetRotation() { }

	// RVA: 0x228D578 Offset: 0x228D578 VA: 0x228D578
	public CameraState get_VcamState() { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract bool get_IsValid();

	// RVA: 0x228D658 Offset: 0x228D658 VA: 0x228D658 Slot: 5
	public virtual void PrePipelineMutateCameraState(ref CameraState curState, float deltaTime) { }

	// RVA: -1 Offset: -1 Slot: 6
	public abstract CinemachineCore.Stage get_Stage();

	// RVA: -1 Offset: -1 Slot: 7
	public abstract void MutateCameraState(ref CameraState curState, float deltaTime);

	// RVA: 0x228D65C Offset: 0x228D65C VA: 0x228D65C Slot: 8
	public virtual bool OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime, ref CinemachineVirtualCameraBase.TransitionParams transitionParams) { }

	// RVA: 0x228D664 Offset: 0x228D664 VA: 0x228D664 Slot: 9
	public virtual void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }

	// RVA: 0x2280D40 Offset: 0x2280D40 VA: 0x2280D40
	protected void .ctor() { }
}

// Namespace: Cinemachine
