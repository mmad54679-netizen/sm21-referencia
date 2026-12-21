using System.Collections.Generic;
using UnityEngine;

public class cLinesman : cPerson
{
	public enum PatrolArea
	{
		TOP_LEFT,
		TOP_RIGHT,
		BOTTOM_LEFT,
		BOTTOM_RIGHT
	}

	private List<cStoppage>[] stoppages;

	public SeController.PlayerVisuals currentVisual;

	public float acceleration;

	public bool isOnLeftOfPitch;

	public int lineState;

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

	private float rotationFromVelThisFrame;

	private float rotationToBallThisFrame;

	private PatrolArea currentPatrol;

	private cTeam patrolTeam;

	private int endSpeed;

	public int statsCount;

	public bool dumped;

	public cLinesman(cSoccerEngine soccerEngine)
	{
		throw null;
	}

	public void initState()
	{
		throw null;
	}

	public v3d getKickoffPosition()
	{
		throw null;
	}

	public cLinesmanState saveState(cLinesmanState oldState = null)
	{
		throw null;
	}

	public void loadState(cLinesmanState state)
	{
		throw null;
	}

	public override void update(float liveTime, cPersonEvent ev)
	{
		throw null;
	}

	public float testMovex()
	{
		throw null;
	}

	public override void alert(alerts type, float liveTime)
	{
		throw null;
	}

	public float linesmanRunState()
	{
		throw null;
	}

	public void debugDumpStats(string idx = "")
	{
		throw null;
	}

	private bool CheckIfNeededForThrow()
	{
		throw null;
	}

	public v3d getLastManPos(cTeam followingTeam, float interval)
	{
		throw null;
	}

	public float followPlay()
	{
		throw null;
	}

	public float MoveToThrowInLocation()
	{
		throw null;
	}

	public float runToLinePos(v3d foulPos, float dist = 0f)
	{
		throw null;
	}

	public void setRefState(int state)
	{
		throw null;
	}

	public float GetLinesmanYPosition()
	{
		throw null;
	}

	public cTeam GetTeamToFollow()
	{
		throw null;
	}

	public bool isLeftPatrol()
	{
		throw null;
	}

	public bool isTopPatrol()
	{
		throw null;
	}

	public v3d getPlayerApproachPos(v3d vPlayerPos)
	{
		throw null;
	}

	public float oldGetRotation(float time)
	{
		throw null;
	}

	public float getRotationToFacePitch(float time)
	{
		throw null;
	}

	public void UpdateSpeedAndRotation(float liveTime, float interval)
	{
		throw null;
	}
}
