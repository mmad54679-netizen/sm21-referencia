// namespace: Cinemachine
// kind: class
// source: dump.cs lines 359385-359448

public abstract class CinemachineExtension : MonoBehaviour // TypeDefIndex: 6230
{
	// Fields
	protected const float Epsilon = 0.0001;
	private CinemachineVirtualCameraBase m_vcamOwner; // 0x18
	private Dictionary<ICinemachineCamera, object> mExtraState; // 0x20

	// Properties
	public CinemachineVirtualCameraBase VirtualCamera { get; }

	// Methods

	// RVA: 0x1E88DE0 Offset: 0x1E88DE0 VA: 0x1E88DE0
	public CinemachineVirtualCameraBase get_VirtualCamera() { }

	// RVA: 0x1E88E78 Offset: 0x1E88E78 VA: 0x1E88E78 Slot: 4
	protected virtual void Awake() { }

	// RVA: 0x1E88E88 Offset: 0x1E88E88 VA: 0x1E88E88 Slot: 5
	protected virtual void OnDestroy() { }

	// RVA: 0x1E88E98 Offset: 0x1E88E98 VA: 0x1E88E98 Slot: 6
	protected virtual void ConnectToVcam(bool connect) { }

	// RVA: 0x1E88FDC Offset: 0x1E88FDC VA: 0x1E88FDC
	public void InvokePostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime) { }

	// RVA: -1 Offset: -1 Slot: 7
	protected abstract void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime);

	// RVA: 0x1E88FE8 Offset: 0x1E88FE8 VA: 0x1E88FE8 Slot: 8
	public virtual void OnTargetObjectWarped(Transform target, Vector3 positionDelta) { }

	// RVA: 0x1E88FEC Offset: 0x1E88FEC VA: 0x1E88FEC Slot: 9
	public virtual bool OnTransitionFromCamera(ICinemachineCamera fromCam, Vector3 worldUp, float deltaTime) { }

	// RVA: -1 Offset: -1
	protected T GetExtraState<T>(ICinemachineCamera vcam) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193DC38 Offset: 0x193DC38 VA: 0x193DC38
	|-CinemachineExtension.GetExtraState<CinemachineCollider.VcamExtraState>
	|-CinemachineExtension.GetExtraState<CinemachineConfiner.VcamExtraState>
	|-CinemachineExtension.GetExtraState<CinemachineFollowZoom.VcamExtraState>
	|-CinemachineExtension.GetExtraState<CinemachineVolumeSettings.VcamExtraState>
	|-CinemachineExtension.GetExtraState<object>
	*/

	// RVA: -1 Offset: -1
	protected List<T> GetAllExtraStates<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1343660 Offset: 0x1343660 VA: 0x1343660
	|-CinemachineExtension.GetAllExtraStates<CinemachineCollider.VcamExtraState>
	|-CinemachineExtension.GetAllExtraStates<CinemachineVolumeSettings.VcamExtraState>
	|-CinemachineExtension.GetAllExtraStates<object>
	*/

	// RVA: 0x1E88FF4 Offset: 0x1E88FF4 VA: 0x1E88FF4
	protected void .ctor() { }
}

// Namespace: Cinemachine
[Serializable]
