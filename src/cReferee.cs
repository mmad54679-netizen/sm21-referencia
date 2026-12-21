using System.Collections.Generic;
using UnityEngine;

public class cReferee : cPerson
{
	private List<cStoppage>[] stoppages;

	public cSoccerEngine soccerEngine;

	public SeController.PlayerVisuals currentVisual;

	public float acceleration;

	public int refState;

	public float lastRot;

	public Vector3 velocityThisFrame;

	public Vector3 velocityLastFrame;

	public v3d currentPitchPos;

	private Vector3 posLastFrame;

	private Vector3 posThisFrame;

	private Vector3 playerVelocityVector;

	public float speed;

	public float velocity;

	public float rotationThisFrame;

	public float rotation;

	public float rotationChange;

	private Vector3 localRot;

	private float rotationToBallThisFrame;

	private bool lookingAtPlayer;

	public cReferee(cSoccerEngine soccerEngine)
	{
		throw null;
	}

	public void initState()
	{
		throw null;
	}

	public cRefState saveState(cRefState oldState = null)
	{
		throw null;
	}

	public void loadState(cRefState state)
	{
		throw null;
	}

	public override void update(float liveTime, cPersonEvent ev)
	{
		throw null;
	}

	public override void alert(alerts type, float liveTime)
	{
		throw null;
	}

	public float refRunState()
	{
		throw null;
	}

	public v3d getDiagPos(cTeam teamInPlay, v3d ballPos)
	{
		throw null;
	}

	public float followPlay()
	{
		throw null;
	}

	public float runToFreeKickPos()
	{
		throw null;
	}

	public void resetStoppage()
	{
		throw null;
	}

	public void recordStoppage(float t, float len, int period = 0)
	{
		throw null;
	}

	public float getStoppageTime(float t, int period = 0)
	{
		throw null;
	}

	public float getStoppageMinutes(float t, int period = 0)
	{
		throw null;
	}

	public void setRefState(int state)
	{
		throw null;
	}

	public v3d getPlayerApproachPos(v3d vPlayerPos)
	{
		throw null;
	}

	public static cFoulResult checkForFoul(cSoccerEngine soccerEngine, tackleTypes tackleType, cPlayer tackledPlayer, cPlayer interceptPlayer, float time, List<float> tacklerYCs)
	{
		throw null;
	}

	public float setRotation(float time)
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
