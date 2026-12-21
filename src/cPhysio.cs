using UnityEngine;

public class cPhysio : cPerson
{
	public int physioState;

	public SeController.PlayerVisuals currentVisual;

	public Vector3 velocityThisFrame;

	public Vector3 velocityLastFrame;

	public float lastRot;

	public float speedThisFrame;

	public v3d currentPitchPos;

	private Vector3 posLastFrame;

	private Vector3 posThisFrame;

	private Vector3 playerVelocityVector;

	public float speed;

	public float velocity;

	public float rotationThisFrame;

	public float rotation;

	public float rotationChange;

	public float strafeValue;

	public float turnVelocity;

	private Vector3 localRot;

	private float rotationFromVelThisFrame;

	private float rotationToBallThisFrame;

	private float turnAmountNormalised;

	private bool turnRight;

	public cPhysio(cSoccerEngine soccerEngine)
	{
		throw null;
	}

	public void initState()
	{
		throw null;
	}

	public cPhysioState saveState(cPhysioState oldState = null)
	{
		throw null;
	}

	public void loadState(cPhysioState state)
	{
		throw null;
	}

	public override void update(float liveTime, cPersonEvent ev)
	{
		throw null;
	}

	public bool physioInPlay()
	{
		throw null;
	}

	public void setPhysioState(int physioState)
	{
		throw null;
	}

	public float physioRunState()
	{
		throw null;
	}

	public float runToFoulPos(v3d foulPos)
	{
		throw null;
	}

	public float oldGetRotation(float time)
	{
		throw null;
	}

	public void UpdateSpeedAndRotation(float liveTime, float interval)
	{
		throw null;
	}
}
