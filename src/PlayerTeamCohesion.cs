using System.Collections.Generic;

public class PlayerTeamCohesion
{
	private sealed class _003C_003Ec__DisplayClass22_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass22_0()
		{
			throw null;
		}

		internal float _003CAlterMatchCohesion_003Eb__0(ClubScheduleInfo i)
		{
			throw null;
		}
	}

	public static readonly (int, int, int) PercentageDistribution;

	public static readonly Dictionary<RGYBCompatibility, int> RGYBCompatibilityBaseValue;

	public static readonly Dictionary<ePlayerSquadStatus, int> InitBaseValue;

	public static readonly Dictionary<RGYBCompatibility, int> InitBaseValueRGYBCompatibilityPenalty;

	private const float MatchWeeklyIncreaseFullMatch = 4f;

	private const float MatchWeeklyDecreaseNoMatch = -1f;

	private float _003CRGYBAmount_003Ek__BackingField;

	private float _003CMatchAmount_003Ek__BackingField;

	private float _003CTrainingAmount_003Ek__BackingField;

	public int Total
	{
		get
		{
			throw null;
		}
	}

	public float RGYBAmount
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

	public float MatchAmount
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

	public float TrainingAmount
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

	public void AlterTrainingCohesion(float amount)
	{
		throw null;
	}

	public void AlterTacticsCohesion(float amount)
	{
		throw null;
	}

	public void AlterMatchCohesion(int playerID, List<ClubScheduleInfo> gamesInLastWeek)
	{
		throw null;
	}

	public void SetStartingCohesion(int playerID)
	{
		throw null;
	}

	public void SetTransferCohesion(int playerID)
	{
		throw null;
	}

	public PlayerTeamCohesion()
	{
		throw null;
	}

	static PlayerTeamCohesion()
	{
		throw null;
	}
}
