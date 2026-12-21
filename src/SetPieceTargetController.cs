using UnityEngine;

public class SetPieceTargetController : MonoBehaviour
{
	public enum TargetMode
	{
		NO_CONSTRAINT,
		PITCH_ONLY,
		GOAL_ONLY
	}

	public static SetPieceTargetController instance;

	private v3d currentPosition;

	private v3d targetPosition;

	public Vector2 sensitivity;

	public Vector2 verticalSensitivity;

	public Vector2 currentJoystickDirection;

	private SeController seController;

	private float pitchEdge;

	private bool usingPitchTarget;

	private GameObject pitchTarget;

	private GameObject goalTarget;

	private bool vertical;

	public TargetMode currentTargetMode;

	public v3d SetPieceTargetPoint
	{
		get
		{
			throw null;
		}
	}

	private void Awake()
	{
		throw null;
	}

	private void Update()
	{
		throw null;
	}

	public void SetTargetPosition(v3d pos)
	{
		throw null;
	}

	public void MoveTarget(v3d pos)
	{
		throw null;
	}

	public void ShowTarget(v3d pos, TargetMode mode = TargetMode.NO_CONSTRAINT)
	{
		throw null;
	}

	public void HideTarget()
	{
		throw null;
	}

	public SetPieceTargetController()
	{
		throw null;
	}
}
