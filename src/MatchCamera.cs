using System;
using Cinemachine;
using UnityEngine;

public class MatchCamera : MonoBehaviour
{
	[Serializable]
	public class RotationLimits
	{
		public float minHorizontalTilt;

		public float maxHorizontalTilt;

		public float defaultVerticalTilt;

		public float minVerticalTilt;

		public float maxVerticalTilt;

		public RotationLimits()
		{
			throw null;
		}
	}

	public CameraBehaviour behaviour;

	private const float SMOOTHING = 18f;

	private const float FOV_SMOOTHING = 50f;

	private const float ROTATION_SMOOTHING = 30f;

	private const float MIN_ROTATION_SMOOTHING = 10f;

	private const float MAX_ROTATION_SMOOTHING = 30f;

	private const float SHOT_SMOOTHING = 5f;

	private const float CUTSCENE_ROTATION_SMOOTHING = 30f;

	private const float CUTSCENE_FOV_SMOOTHING = 20f;

	private const float PANORAMIC_SMOOTHING = 70f;

	private const int FOLLOW_NOWT = 0;

	private const int FOLLOW_BALL = 1;

	private const int FOLLOW_TAGGED = 2;

	private const float EASE_IN_TIME = 2f;

	public Transform target;

	public Transform target2;

	public Transform gimbal;

	public Camera camera;

	public CinemachineVirtualCamera vcamera;

	private float defaultFOV;

	private float targetFOV;

	private Vector3 smoothingVector;

	private float smoothingFloat;

	private float lastSmoothingMagnitude;

	private Vector3 smoothingVectorRot;

	private Vector3 smoothingVectorZoom;

	private Vector3 smoothingVectorLocal;

	private Vector3 defaultCameraPos;

	private Quaternion defaultRotation;

	private Quaternion defaultCameraRotation;

	private Transform gimbalCameraTarget;

	private Vector3 viewportPoint;

	private float easeInTime;

	private float easeInAmount;

	private int debugFollowBall;

	private float debugBallDist;

	private Vector3 lastFrameMousePos;

	public float cameraMaxSpeed;

	public float editorFOV;

	public float editorZoom;

	public float editorTilt;

	public float editorRotation;

	private float editorFOVChange;

	private float editorZoomChange;

	private float editorTiltChange;

	public float closeVerticalTilt;

	public float farVerticalTilt;

	public float closeZoomFOV;

	public float farZoomFOV;

	public float closeObjectDistance;

	public float farObjectDistance;

	private float distanceToTarget;

	private float closenessFactor;

	private Vector3 targetPos;

	private Quaternion targetDir;

	private float previousTilt;

	private float tiltSmoothing;

	public RotationLimits limits;

	public bool preventRotationDuringGoal;

	public float FOV
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public float NearClipPlane
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public float Aspect
	{
		get
		{
			throw null;
		}
	}

	public void SetupCamera()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	public void SetGimbal(Transform gimbalObject)
	{
		throw null;
	}

	public void SetBehaviour(Transform camTarget, CameraBehaviour camBahaviour, bool snapTo = false)
	{
		throw null;
	}

	public void SnapTo(Transform obj, bool ignoreRotation = false)
	{
		throw null;
	}

	public void SetEnabled(bool enabled)
	{
		throw null;
	}

	private void AssignCamera()
	{
		throw null;
	}

	private void UpdateFollowAndZoomCamera(bool useSmoothing)
	{
		throw null;
	}

	public MatchCamera()
	{
		throw null;
	}
}
