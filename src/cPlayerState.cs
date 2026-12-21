public class cPlayerState
{
	public int playerNum;

	public int teamPos;

	public cPersonState personState;

	public float freshness;

	public float startTime;

	public float workDone;

	public float energy;

	public int blockerNum;

	public bool standingOff;

	public cPlayerDecisions playerDecisions;

	public cPlayerActions playerActions;

	public float formationReactionTime;

	public cPlayer.RotationData currRotationData;

	public cPlayer.RotationData prevRotationData;

	public v3d formationPositionTemp;

	public v3d lastFormationFromBallPos;

	public bool independentRun;

	public indyTypes indyType;

	public v2d formationNoise;

	public v2d prevFormationNoise;

	public Tactics.TacticalPos tacticalPos;

	public Tactics.PlayerRoles tacticalRole;

	public void equals(cPlayer p)
	{
		throw null;
	}

	public cPlayerState()
	{
		throw null;
	}
}
