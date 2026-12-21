using System.Collections.Generic;

public class cTeamStats
{
	public byte score;

	public float poss;

	public float realPoss;

	public byte pass;

	public byte cpass;

	public byte shot;

	public byte shotot;

	public byte shotBlocked;

	public byte touch;

	public List<int> scorerIDs;

	public List<cScorerInfo>[] scorerInfo;

	public byte corner;

	public byte yc;

	public byte rc;

	public List<int> ycIDs;

	public List<float>[] ycInfo;

	public List<int> rcIDs;

	public float[] rcInfo;

	public List<int> injIDs;

	public List<cInjInfo>[] injInfo;

	public List<cSubStats> sub;

	public byte shootout;

	public cPlayerStats[] playerStats;

	public int expectedGoals;

	public float distanceRun;

	public int offsides;

	public int aerialDuelSuccess;

	public int[] areasOfPlay;

	public int fouls;

	public List<v3d> shotPositions;

	public int[] areasOfAttack;

	public cTeamStats()
	{
		throw null;
	}
}
