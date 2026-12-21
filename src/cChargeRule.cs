using System.Collections.Generic;

public class cChargeRule
{
	public const int RAND = 0;

	public const int POB = 1;

	public const int BALL_IN_CIRCLE = 2;

	public const int FORMATION = 3;

	public const int BALL_IN_BOX = 4;

	public const int THIS_TEAM = 0;

	public const int OTHER_TEAM = 1;

	public const bool USE_TEAM_POS = true;

	public const bool USE_PLAYER_NUM = false;

	public const int TRAVEL_TO = 0;

	public const bool REL_COORDS = false;

	public const bool ABS_COORDS = true;

	public List<List<object>> filters;

	public List<List<object>> actions;

	public cChargeRule(List<List<object>> filters, List<List<object>> actions)
	{
		throw null;
	}
}
