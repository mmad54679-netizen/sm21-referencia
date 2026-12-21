// namespace: (global)
// kind: class
// source: dump.cs lines 446187-446306

public class MatchCamera : MonoBehaviour // TypeDefIndex: 8527
{
	// Fields
	public CameraBehaviour behaviour; // 0x18
	private const float SMOOTHING = 18;
	private const float FOV_SMOOTHING = 50;
	private const float ROTATION_SMOOTHING = 30;
	private const float MIN_ROTATION_SMOOTHING = 10;
	private const float MAX_ROTATION_SMOOTHING = 30;
	private const float SHOT_SMOOTHING = 5;
	private const float CUTSCENE_ROTATION_SMOOTHING = 30;
	private const float CUTSCENE_FOV_SMOOTHING = 20;
	private const float PANORAMIC_SMOOTHING = 70;
	private const int FOLLOW_NOWT = 0;
	private const int FOLLOW_BALL = 1;
	private const int FOLLOW_TAGGED = 2;
	private const float EASE_IN_TIME = 2;
	public Transform target; // 0x20
	public Transform target2; // 0x28
	public Transform gimbal; // 0x30
	public Camera camera; // 0x38
	public CinemachineVirtualCamera vcamera; // 0x40
	private float defaultFOV; // 0x48
	private float targetFOV; // 0x4C
	private Vector3 smoothingVector; // 0x50
	private float smoothingFloat; // 0x5C
	private float lastSmoothingMagnitude; // 0x60
	private Vector3 smoothingVectorRot; // 0x64
	private Vector3 smoothingVectorZoom; // 0x70
	private Vector3 smoothingVectorLocal; // 0x7C
	private Vector3 defaultCameraPos; // 0x88
	private Quaternion defaultRotation; // 0x94
	private Quaternion defaultCameraRotation; // 0xA4
	private Transform gimbalCameraTarget; // 0xB8
	private Vector3 viewportPoint; // 0xC0
	private float easeInTime; // 0xCC
	private float easeInAmount; // 0xD0
	private int debugFollowBall; // 0xD4
	private float debugBallDist; // 0xD8
	private Vector3 lastFrameMousePos; // 0xDC
	[HideInInspector] // RVA: 0xE3E200 Offset: 0xE3E200 VA: 0xE3E200
	public float cameraMaxSpeed; // 0xE8
	[HideInInspector] // RVA: 0xE3E210 Offset: 0xE3E210 VA: 0xE3E210
	public float editorFOV; // 0xEC
	[HideInInspector] // RVA: 0xE3E220 Offset: 0xE3E220 VA: 0xE3E220
	public float editorZoom; // 0xF0
	[HideInInspector] // RVA: 0xE3E230 Offset: 0xE3E230 VA: 0xE3E230
	public float editorTilt; // 0xF4
	[HideInInspector] // RVA: 0xE3E240 Offset: 0xE3E240 VA: 0xE3E240
	public float editorRotation; // 0xF8
	private float editorFOVChange; // 0xFC
	private float editorZoomChange; // 0x100
	private float editorTiltChange; // 0x104
	public float closeVerticalTilt; // 0x108
	public float farVerticalTilt; // 0x10C
	public float closeZoomFOV; // 0x110
	public float farZoomFOV; // 0x114
	public float closeObjectDistance; // 0x118
	public float farObjectDistance; // 0x11C
	private float distanceToTarget; // 0x120
	private float closenessFactor; // 0x124
	private Vector3 targetPos; // 0x128
	private Quaternion targetDir; // 0x134
	private float previousTilt; // 0x144
	private float tiltSmoothing; // 0x148
	public MatchCamera.RotationLimits limits; // 0x150
	public bool preventRotationDuringGoal; // 0x158

	// Properties
	public float FOV { get; set; }
	public float NearClipPlane { get; set; }
	public float Aspect { get; }

	// Methods

	// RVA: 0x1450FD0 Offset: 0x1450FD0 VA: 0x1450FD0
	public void set_FOV(float value) { }

	// RVA: 0x14510C0 Offset: 0x14510C0 VA: 0x14510C0
	public float get_FOV() { }

	// RVA: 0x14511A0 Offset: 0x14511A0 VA: 0x14511A0
	public void set_NearClipPlane(float value) { }

	// RVA: 0x1451290 Offset: 0x1451290 VA: 0x1451290
	public float get_NearClipPlane() { }

	// RVA: 0x1451370 Offset: 0x1451370 VA: 0x1451370
	public float get_Aspect() { }

	// RVA: 0x1451464 Offset: 0x1451464 VA: 0x1451464
	public void SetupCamera() { }

	// RVA: 0x1451638 Offset: 0x1451638 VA: 0x1451638
	private void Update() { }

	// RVA: 0x1452BE4 Offset: 0x1452BE4 VA: 0x1452BE4
	public void SetGimbal(Transform gimbalObject) { }

	// RVA: 0x1452C20 Offset: 0x1452C20 VA: 0x1452C20
	public void SetBehaviour(Transform camTarget, CameraBehaviour camBahaviour, bool snapTo = False) { }

	// RVA: 0x1452FFC Offset: 0x1452FFC VA: 0x1452FFC
	public void SnapTo(Transform obj, bool ignoreRotation = False) { }

	// RVA: 0x14530B8 Offset: 0x14530B8 VA: 0x14530B8
	public void SetEnabled(bool enabled) { }

	// RVA: 0x1451498 Offset: 0x1451498 VA: 0x1451498
	private void AssignCamera() { }

	// RVA: 0x145246C Offset: 0x145246C VA: 0x145246C
	private void UpdateFollowAndZoomCamera(bool useSmoothing) { }

	// RVA: 0x1453160 Offset: 0x1453160 VA: 0x1453160
	public void .ctor() { }
}

// Namespace: 
[Serializable]
