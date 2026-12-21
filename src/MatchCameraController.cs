using UnityEngine;

public class MatchCameraController : MonoBehaviour
{
	public enum cornerDir
	{
		NE,
		SE,
		SW,
		NW
	}

	public enum goalDir
	{
		E,
		W
	}

	private string[] cameraNames;

	public MatchCamera CUSTOM_CAM;

	public MatchCamera TV_CAM;

	public MatchCamera OVERVIEW;

	public MatchCamera MODE_2D;

	public MatchCamera MATCH_EDITOR;

	public MatchCamera PENALTY_LEFT;

	public MatchCamera PENALTY_RIGHT;

	public MatchCamera PENALTY_LEFT_STAND;

	public MatchCamera PENALTY_RIGHT_STAND;

	public MatchCamera GOAL_CUTSCENE;

	public MatchCamera REPLAY_FOLLOW_BALL;

	public MatchCamera REPLAY_CROWD;

	public MatchCamera REPLAY_CROWD_BEHIND;

	public MatchCamera REPLAY_BEHIND_GOAL;

	public MatchCamera REPLAY_OPPOSITE_END;

	public MatchCamera REPLAY_GOAL_LINE;

	public MatchCamera REPLAY_ABOVE_GOAL;

	public MatchCamera QUICK_MATCH;

	public MatchCamera PANORAMIC_CAM;

	public MatchCamera STAND_CAM;

	public MatchCamera FAST_FORWARD;

	private MatchCamera[] cameras;

	public static MatchCameraController instance;

	public MatchCamera currentCam;

	public Camera overlayCamera;

	public MatchCamera debugCam;

	public CameraTypes currentCamType;

	public CameraTypes debugCamType;

	public bool isInDebugCamMode;

	private int currentDebugCam;

	public cornerDir corner;

	public goalDir goal;

	public v3d debugCamPosition;

	public float debugCamRotation;

	public bool inEditorMode;

	public Camera UI3DCamera;

	private CameraBehaviour lastBehaviour;

	private CameraTypes lastCamView;

	public Camera ActiveCamera
	{
		get
		{
			throw null;
		}
	}

	public void AwakenCameras(SeController.CameraMode camMode)
	{
		throw null;
	}

	public MatchCamera GetCameraFromType(CameraTypes camType)
	{
		throw null;
	}

	public void SwitchToCamera(CameraTypes camView, bool isDebugCam = false)
	{
		throw null;
	}

	public void SetTVCameraBehaviour(CameraBehaviour behaviour, Transform newTarget, bool snapTo = false)
	{
		throw null;
	}

	public void SetCameraBehaviour(CameraTypes camView, CameraBehaviour behaviour, Transform newTarget, bool snapTo = false)
	{
		throw null;
	}

	public void NextDebugCamera()
	{
		throw null;
	}

	public Camera getDebugCam()
	{
		throw null;
	}

	public Transform WorkOutCornerCam(v3d pitchPos)
	{
		throw null;
	}

	public Transform GetCornerCamTransform(cornerDir cornerCam)
	{
		throw null;
	}

	public Transform WorkOutPenCam(v3d pitchPos, bool yourTeamTaking)
	{
		throw null;
	}

	public Transform GetPenCamTransform(goalDir goalCam, bool yourTeamTaking)
	{
		throw null;
	}

	public Transform WorkOutGKCam(v3d pitchPos, bool yourTeamTaking)
	{
		throw null;
	}

	public Transform GetGKTakerTransform(cornerDir cornerCam)
	{
		throw null;
	}

	public Transform GetGKWatcherTransform(goalDir goalCam)
	{
		throw null;
	}

	public Transform SetupFKCamPosition(Transform fkPosition, Transform fkTarget, bool yourTeamTaking)
	{
		throw null;
	}

	public Transform GetShotCamGimbal(v3d goalPos)
	{
		throw null;
	}

	public Transform GetShotTransform(goalDir goalCam)
	{
		throw null;
	}

	public Transform SetupThrowCamPosition(v3d throwPosition)
	{
		throw null;
	}

	public void SetCameraGimbal(Transform gimbalObject)
	{
		throw null;
	}

	public void EnableCurrentCam(bool enable)
	{
		throw null;
	}

	public static float GetVertivalFOV(float HorizontalFOV, float aspectRatio)
	{
		throw null;
	}

	public static float GetHorizontalFOV(float verticalFOV, float aspectRatio)
	{
		throw null;
	}

	public MatchCameraController()
	{
		throw null;
	}
}
