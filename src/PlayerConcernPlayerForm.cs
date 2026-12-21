public class PlayerConcernPlayerForm : PlayerConcern
{
	private static readonly (int, int) MinMax;

	private static readonly (int, int) MoraleMultiplier;

	protected const int MinAppearances = 2;

	public void Process(int playerID)
	{
		throw null;
	}

	protected void SetConcern(int playerID, PlayerConcernSummary concern)
	{
		throw null;
	}

	private PlayerConcernSummary GetHappinessFromPlayerStats(int playerID)
	{
		throw null;
	}

	protected PlayerConcernSummary GetHappinessFromAveragePerformance(int playerID, float averagePerformance)
	{
		throw null;
	}

	private float GetAveragePerformanceFromPlayerStats(int playerID)
	{
		throw null;
	}

	private bool IsHappyWithPerformance(float averagePerformance)
	{
		throw null;
	}

	private bool IsUnhappyWithPerformance(int playerID, float averagePerformance)
	{
		throw null;
	}

	protected virtual bool WasRecentHappinessLevelIncrease()
	{
		throw null;
	}

	protected virtual bool WasRecentConcernLevelIncrease()
	{
		throw null;
	}

	protected virtual void UpdateLastLevelChange()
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

	public override int GetMaxValue()
	{
		throw null;
	}

	public override int GetMinValue()
	{
		throw null;
	}

	public override ConcernType GetConcernType()
	{
		throw null;
	}

	protected void Debug(int playerID)
	{
		throw null;
	}

	protected override PlayerConcernChangeDebug CreateDebugObject(int playerID, sbyte change = 0, sbyte concern = 0)
	{
		throw null;
	}

	public PlayerConcernPlayerForm()
	{
		throw null;
	}

	static PlayerConcernPlayerForm()
	{
		throw null;
	}
}
