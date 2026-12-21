// namespace: Cinemachine
// kind: class
// source: dump.cs lines 355723-355832

public class CinemachineCollider : CinemachineExtension // TypeDefIndex: 6146
{
	// Fields
	[HeaderAttribute] // RVA: 0xE06F6C Offset: 0xE06F6C VA: 0xE06F6C
	[TooltipAttribute] // RVA: 0xE06F6C Offset: 0xE06F6C VA: 0xE06F6C
	public LayerMask m_CollideAgainst; // 0x28
	[TagFieldAttribute] // RVA: 0xE06FCC Offset: 0xE06FCC VA: 0xE06FCC
	[TooltipAttribute] // RVA: 0xE06FCC Offset: 0xE06FCC VA: 0xE06FCC
	public string m_IgnoreTag; // 0x30
	[TooltipAttribute] // RVA: 0xE07018 Offset: 0xE07018 VA: 0xE07018
	public LayerMask m_TransparentLayers; // 0x38
	[TooltipAttribute] // RVA: 0xE07050 Offset: 0xE07050 VA: 0xE07050
	public float m_MinimumDistanceFromTarget; // 0x3C
	[SpaceAttribute] // RVA: 0xE07088 Offset: 0xE07088 VA: 0xE07088
	[TooltipAttribute] // RVA: 0xE07088 Offset: 0xE07088 VA: 0xE07088
	[FormerlySerializedAsAttribute] // RVA: 0xE07088 Offset: 0xE07088 VA: 0xE07088
	public bool m_AvoidObstacles; // 0x40
	[TooltipAttribute] // RVA: 0xE070F8 Offset: 0xE070F8 VA: 0xE070F8
	[FormerlySerializedAsAttribute] // RVA: 0xE070F8 Offset: 0xE070F8 VA: 0xE070F8
	public float m_DistanceLimit; // 0x44
	[TooltipAttribute] // RVA: 0xE07158 Offset: 0xE07158 VA: 0xE07158
	public float m_MinimumOcclusionTime; // 0x48
	[TooltipAttribute] // RVA: 0xE07190 Offset: 0xE07190 VA: 0xE07190
	public float m_CameraRadius; // 0x4C
	[TooltipAttribute] // RVA: 0xE071C8 Offset: 0xE071C8 VA: 0xE071C8
	public CinemachineCollider.ResolutionStrategy m_Strategy; // 0x50
	[RangeAttribute] // RVA: 0xE07200 Offset: 0xE07200 VA: 0xE07200
	[TooltipAttribute] // RVA: 0xE07200 Offset: 0xE07200 VA: 0xE07200
	public int m_MaximumEffort; // 0x54
	[RangeAttribute] // RVA: 0xE07254 Offset: 0xE07254 VA: 0xE07254
	[TooltipAttribute] // RVA: 0xE07254 Offset: 0xE07254 VA: 0xE07254
	public float m_SmoothingTime; // 0x58
	[RangeAttribute] // RVA: 0xE072A8 Offset: 0xE072A8 VA: 0xE072A8
	[TooltipAttribute] // RVA: 0xE072A8 Offset: 0xE072A8 VA: 0xE072A8
	[FormerlySerializedAsAttribute] // RVA: 0xE072A8 Offset: 0xE072A8 VA: 0xE072A8
	public float m_Damping; // 0x5C
	[RangeAttribute] // RVA: 0xE07320 Offset: 0xE07320 VA: 0xE07320
	[TooltipAttribute] // RVA: 0xE07320 Offset: 0xE07320 VA: 0xE07320
	public float m_DampingWhenOccluded; // 0x60
	[HeaderAttribute] // RVA: 0xE07374 Offset: 0xE07374 VA: 0xE07374
	[TooltipAttribute] // RVA: 0xE07374 Offset: 0xE07374 VA: 0xE07374
	public float m_OptimalTargetDistance; // 0x64
	private const float PrecisionSlush = 0.001;
	private RaycastHit[] m_CornerBuffer; // 0x68
	private const float AngleThreshold = 0.1;
	private Collider[] mColliderBuffer; // 0x70
	private static SphereCollider mCameraCollider; // 0x0
	private static GameObject mCameraColliderGameObject; // 0x8

	// Properties
	public List<List<Vector3>> DebugPaths { get; }

	// Methods

	// RVA: 0x2287D18 Offset: 0x2287D18 VA: 0x2287D18
	public bool IsTargetObscured(ICinemachineCamera vcam) { }

	// RVA: 0x2287D88 Offset: 0x2287D88 VA: 0x2287D88
	public bool CameraWasDisplaced(ICinemachineCamera vcam) { }

	// RVA: 0x2287E00 Offset: 0x2287E00 VA: 0x2287E00
	private void OnValidate() { }

	// RVA: 0x2287ED4 Offset: 0x2287ED4 VA: 0x2287ED4 Slot: 5
	protected override void OnDestroy() { }

	// RVA: 0x2288004 Offset: 0x2288004 VA: 0x2288004
	public List<List<Vector3>> get_DebugPaths() { }

	// RVA: 0x2288168 Offset: 0x2288168 VA: 0x2288168 Slot: 7
	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime) { }

	// RVA: 0x22889AC Offset: 0x22889AC VA: 0x22889AC
	private Vector3 PreserveLignOfSight(ref CameraState state, ref CinemachineCollider.VcamExtraState extra) { }

	// RVA: 0x2289EB4 Offset: 0x2289EB4 VA: 0x2289EB4
	private Vector3 PullCameraInFrontOfNearestObstacle(Vector3 cameraPos, Vector3 lookAtPos, int layerMask, ref RaycastHit hitInfo) { }

	// RVA: 0x228A838 Offset: 0x228A838 VA: 0x228A838
	private bool RaycastIgnoreTag(Ray ray, out RaycastHit hitInfo, float rayLength, int layerMask) { }

	// RVA: 0x228A230 Offset: 0x228A230 VA: 0x228A230
	private Vector3 PushCameraBack(Vector3 currentPos, Vector3 pushDir, RaycastHit obstacle, Vector3 lookAtPos, Plane startPlane, float targetDistance, int iterations, ref CinemachineCollider.VcamExtraState extra) { }

	// RVA: 0x228AAC8 Offset: 0x228AAC8 VA: 0x228AAC8
	private bool GetWalkingDirection(Vector3 pos, Vector3 pushDir, RaycastHit obstacle, ref Vector3 outDir) { }

	// RVA: 0x228B1C8 Offset: 0x228B1C8 VA: 0x228B1C8
	private float GetPushBackDistance(Ray ray, Plane startPlane, float targetDistance, Vector3 lookAtPos) { }

	// RVA: 0x228B420 Offset: 0x228B420 VA: 0x228B420
	private float ClampRayToBounds(Ray ray, float distance, Bounds bounds) { }

	// RVA: 0x2287EFC Offset: 0x2287EFC VA: 0x2287EFC
	private static void DestroyCollider() { }

	// RVA: 0x2288E70 Offset: 0x2288E70 VA: 0x2288E70
	private Vector3 RespectCameraRadius(Vector3 cameraPos, ref CameraState state) { }

	// RVA: 0x2289CC8 Offset: 0x2289CC8 VA: 0x2289CC8
	private bool CheckForTargetObstructions(CameraState state) { }

	// RVA: 0x2289964 Offset: 0x2289964 VA: 0x2289964
	private bool IsTargetOffscreen(CameraState state) { }

	// RVA: 0x228BAF0 Offset: 0x228BAF0 VA: 0x228BAF0
	public void .ctor() { }
}

// Namespace: 
