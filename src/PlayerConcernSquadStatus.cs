public class PlayerConcernSquadStatus : PlayerConcern
{
	private static readonly (int, int) MinMax;

	private static readonly (int, int) NotNeededMoraleMultiplier;

	private static readonly (int, int) TooLowMoraleMultiplier;

	public virtual void Process(int playerID)
	{
		throw null;
	}

	private bool HasSquadStatusConcern(int playerID)
	{
		throw null;
	}

	protected bool IsPlayerHappyWithSquadStatusForStageOfCareer(int playerID)
	{
		throw null;
	}

	protected bool IsPlayerNotNeeded(int playerID)
	{
		throw null;
	}

	protected bool IsATopSquadStatus(ePlayerSquadStatus squadStatus)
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

	protected int GetNotNeededMoraleEffect(bool isConcerned)
	{
		throw null;
	}

	protected int GetTooLowMoraleEffect(bool isConcerned)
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

	protected virtual void Debug(int playerID)
	{
		throw null;
	}

	protected override PlayerConcernChangeDebug CreateDebugObject(int playerID, sbyte change = 0, sbyte concern = 0)
	{
		throw null;
	}

	public PlayerConcernSquadStatus()
	{
		throw null;
	}

	static PlayerConcernSquadStatus()
	{
		throw null;
	}
}
