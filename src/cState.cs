using System.Collections.Generic;

public class cState
{
	public int stateCount;

	public float time;

	public int currentPeriod;

	public int engineState;

	public float nextStateTime;

	public int nextEngineState;

	public string teamInPlay;

	public string nextTeamInPlay;

	public int seed;

	public int playerOnBall;

	public int nextPlayerOnBall;

	public cPlayer playerWithBall;

	public Dictionary<string, object> engineStateInfo;

	public Dictionary<string, object> nextEngineStateInfo;

	public int action;

	public int prevPlayerOnBall;

	public string prevTeamInPlay;

	public int prevAction;

	public float prevStateTime;

	public int prevEngineState;

	public Dictionary<string, object> prevEngineStateInfo;

	public Dictionary<string, object> actionInfo;

	public cPlan plan;

	public cPlan planNext;

	public v3d lastHoldPos;

	public Dictionary<string, cTeamState> teams;

	public cRefState referee;

	public cLinesmanState linesman1;

	public cLinesmanState linesman2;

	public cPhysioState physio;

	public cMedicState medics;

	public bool halfStart;

	public v3d prevBallPos;

	public bool liveUpdated;

	public int[] shootoutGoals;

	public cState()
	{
		throw null;
	}
}
