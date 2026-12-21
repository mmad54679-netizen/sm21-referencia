public class PlayerConcernClubResults : PlayerConcern
{
	public const float GoodPtsPerGame = 2.25f;

	private static readonly (int, int) MinMax;

	private const int MinGamesPlayed = 10;

	private const int MinDaysBetweenLevelChange = 30;

	private static readonly (int, int) MoraleMultiplier;

	private GameDaysElapsedShort _003CLastLevelChange_003Ek__BackingField;

	public GameDaysElapsedShort LastLevelChange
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

	public void Process(int playerID, ClubResultsConcernData leagueData)
	{
		throw null;
	}

	private bool WasRecentHappinessLevelIncrease()
	{
		throw null;
	}

	private bool WasRecentConcernLevelIncrease()
	{
		throw null;
	}

	private void UpdateLastLevelChange()
	{
		throw null;
	}

	private bool IsAcceptableLeaguePosition(int playerID, ClubResultsConcernData leagueData)
	{
		throw null;
	}

	private int GetAcceptableLeaguePositionDifference(int playerID)
	{
		throw null;
	}

	private int GetAcceptableDiffForAmbition(PlayerHiddenAttributes hiddenAttributes)
	{
		throw null;
	}

	private int GetAcceptableDiffForHandlingPressure(PlayerHiddenAttributes hiddenAttributes)
	{
		throw null;
	}

	private int GetAcceptableDiffForColourCode(int playerID)
	{
		throw null;
	}

	private bool IsGreatLeaguePosition(int playerID, ClubResultsConcernData leagueData)
	{
		throw null;
	}

	private int GetGreatLeaguePositionDifference(int playerID)
	{
		throw null;
	}

	private int GreatLeaguePositionDiffForAmbition(int playerID)
	{
		throw null;
	}

	private int GreatLeaguePositionDiffForColourCode(int playerID)
	{
		throw null;
	}

	public override string GetReasonTextID(int playerID)
	{
		throw null;
	}

	protected override int GetMoraleEffectMultiplier(int playerID, bool isConcerned)
	{
		throw null;
	}

	public override int GetMinValue()
	{
		throw null;
	}

	public override int GetMaxValue()
	{
		throw null;
	}

	public override ConcernType GetConcernType()
	{
		throw null;
	}

	protected override PlayerConcernChangeDebug CreateDebugObject(int playerID, sbyte change = 0, sbyte concern = 0)
	{
		throw null;
	}

	protected PlayerConcernChangeDebug CreateDebugObject(int playerID, ClubResultsConcernData leagueData, sbyte change = 0, sbyte concern = 0)
	{
		throw null;
	}

	protected void Debug(int playerID, ClubResultsConcernData leagueData)
	{
		throw null;
	}

	public PlayerConcernClubResults()
	{
		throw null;
	}

	static PlayerConcernClubResults()
	{
		throw null;
	}
}
