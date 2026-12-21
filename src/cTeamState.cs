using System.Collections.Generic;

public class cTeamState
{
	public List<cPlayerState> players;

	public int goalDirection;

	public int charge;

	public float lastFreshnessUpdate;

	public float prevFromX;

	public float prevToX;

	public float fromX;

	public float toX;

	public float ballX;

	public float prevBallX;

	public float patience;

	public bool hasRunMaker;

	public cPlayer runMaker;

	public float runEndTime;

	public void equals(cTeam team)
	{
		throw null;
	}

	public cTeamState()
	{
		throw null;
	}
}
