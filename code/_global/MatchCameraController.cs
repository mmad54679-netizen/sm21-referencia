// namespace: (global)
// kind: class
// source: dump.cs lines 446372-446494

public class MatchCameraController : MonoBehaviour // TypeDefIndex: 8531
{
	// Fields
	private string[] cameraNames; // 0x18
	public MatchCamera CUSTOM_CAM; // 0x20
	public MatchCamera TV_CAM; // 0x28
	public MatchCamera OVERVIEW; // 0x30
	public MatchCamera MODE_2D; // 0x38
	public MatchCamera MATCH_EDITOR; // 0x40
	public MatchCamera PENALTY_LEFT; // 0x48
	public MatchCamera PENALTY_RIGHT; // 0x50
	public MatchCamera PENALTY_LEFT_STAND; // 0x58
	public MatchCamera PENALTY_RIGHT_STAND; // 0x60
	public MatchCamera GOAL_CUTSCENE; // 0x68
	public MatchCamera REPLAY_FOLLOW_BALL; // 0x70
	public MatchCamera REPLAY_CROWD; // 0x78
	public MatchCamera REPLAY_CROWD_BEHIND; // 0x80
	public MatchCamera REPLAY_BEHIND_GOAL; // 0x88
	public MatchCamera REPLAY_OPPOSITE_END; // 0x90
	public MatchCamera REPLAY_GOAL_LINE; // 0x98
	public MatchCamera REPLAY_ABOVE_GOAL; // 0xA0
	public MatchCamera QUICK_MATCH; // 0xA8
	public MatchCamera PANORAMIC_CAM; // 0xB0
	public MatchCamera STAND_CAM; // 0xB8
	public MatchCamera FAST_FORWARD; // 0xC0
	[SpaceAttribute] // RVA: 0xE3E250 Offset: 0xE3E250 VA: 0xE3E250
	private MatchCamera[] cameras; // 0xC8
	public static MatchCameraController instance; // 0x0
	public MatchCamera currentCam; // 0xD0
	public Camera overlayCamera; // 0xD8
	public MatchCamera debugCam; // 0xE0
	public CameraTypes currentCamType; // 0xE8
	public CameraTypes debugCamType; // 0xEC
	public bool isInDebugCamMode; // 0xF0
	private int currentDebugCam; // 0xF4
	public MatchCameraController.cornerDir corner; // 0xF8
	public MatchCameraController.goalDir goal; // 0xFC
	public v3d debugCamPosition; // 0x100
	public float debugCamRotation; // 0x108
	public bool inEditorMode; // 0x10C
	public Camera UI3DCamera; // 0x110
	private CameraBehaviour lastBehaviour; // 0x118
	private CameraTypes lastCamView; // 0x11C

	// Properties
	public Camera ActiveCamera { get; }

	// Methods

	// RVA: 0x1453238 Offset: 0x1453238 VA: 0x1453238
	public Camera get_ActiveCamera() { }

	// RVA: 0x1453254 Offset: 0x1453254 VA: 0x1453254
	public void AwakenCameras(SeController.CameraMode camMode) { }

	// RVA: 0x1453880 Offset: 0x1453880 VA: 0x1453880
	public MatchCamera GetCameraFromType(CameraTypes camType) { }

	// RVA: 0x1453A8C Offset: 0x1453A8C VA: 0x1453A8C
	public void SwitchToCamera(CameraTypes camView, bool isDebugCam = False) { }

	// RVA: 0x1453BD0 Offset: 0x1453BD0 VA: 0x1453BD0
	public void SetTVCameraBehaviour(CameraBehaviour behaviour, Transform newTarget, bool snapTo = False) { }

	// RVA: 0x1453BE8 Offset: 0x1453BE8 VA: 0x1453BE8
	public void SetCameraBehaviour(CameraTypes camView, CameraBehaviour behaviour, Transform newTarget, bool snapTo = False) { }

	// RVA: 0x1453CE8 Offset: 0x1453CE8 VA: 0x1453CE8
	public void NextDebugCamera() { }

	// RVA: 0x1453D24 Offset: 0x1453D24 VA: 0x1453D24
	public Camera getDebugCam() { }

	// RVA: 0x1453D54 Offset: 0x1453D54 VA: 0x1453D54
	public Transform WorkOutCornerCam(v3d pitchPos) { }

	// RVA: 0x1453DB8 Offset: 0x1453DB8 VA: 0x1453DB8
	public Transform GetCornerCamTransform(MatchCameraController.cornerDir cornerCam) { }

	// RVA: 0x1453E84 Offset: 0x1453E84 VA: 0x1453E84
	public Transform WorkOutPenCam(v3d pitchPos, bool yourTeamTaking) { }

	// RVA: 0x1453EB4 Offset: 0x1453EB4 VA: 0x1453EB4
	public Transform GetPenCamTransform(MatchCameraController.goalDir goalCam, bool yourTeamTaking) { }

	// RVA: 0x1453FB0 Offset: 0x1453FB0 VA: 0x1453FB0
	public Transform WorkOutGKCam(v3d pitchPos, bool yourTeamTaking) { }

	// RVA: 0x1454034 Offset: 0x1454034 VA: 0x1454034
	public Transform GetGKTakerTransform(MatchCameraController.cornerDir cornerCam) { }

	// RVA: 0x1454100 Offset: 0x1454100 VA: 0x1454100
	public Transform GetGKWatcherTransform(MatchCameraController.goalDir goalCam) { }

	// RVA: 0x14541CC Offset: 0x14541CC VA: 0x14541CC
	public Transform SetupFKCamPosition(Transform fkPosition, Transform fkTarget, bool yourTeamTaking) { }

	// RVA: 0x14543EC Offset: 0x14543EC VA: 0x14543EC
	public Transform GetShotCamGimbal(v3d goalPos) { }

	// RVA: 0x1454418 Offset: 0x1454418 VA: 0x1454418
	public Transform GetShotTransform(MatchCameraController.goalDir goalCam) { }

	// RVA: 0x14544E4 Offset: 0x14544E4 VA: 0x14544E4
	public Transform SetupThrowCamPosition(v3d throwPosition) { }

	// RVA: 0x145464C Offset: 0x145464C VA: 0x145464C
	public void SetCameraGimbal(Transform gimbalObject) { }

	// RVA: 0x1454664 Offset: 0x1454664 VA: 0x1454664
	public void EnableCurrentCam(bool enable) { }

	// RVA: 0x14539F0 Offset: 0x14539F0 VA: 0x14539F0
	public static float GetVertivalFOV(float HorizontalFOV, float aspectRatio) { }

	// RVA: 0x1453954 Offset: 0x1453954 VA: 0x1453954
	public static float GetHorizontalFOV(float verticalFOV, float aspectRatio) { }

	// RVA: 0x1454708 Offset: 0x1454708 VA: 0x1454708
	public void .ctor() { }
}

// Namespace: 
