public class PlayerConcernContractWage : PlayerConcern
{
	private static readonly (int, int) MinMax;

	private static readonly (int, int) MoraleMultiplier;

	private const sbyte DelightedWithWage = -1;

	private const sbyte IndifferentWithWage = 0;

	private const float MaxWageShortfall = 0.2f;

	private const float AboveExpectedWage = 1.1f;

	public void Process(int playerID)
	{
		throw null;
	}

	private bool HasRecentlySignedContract(int playerId)
	{
		throw null;
	}

	private PlayerConcernSummary GetHappinessWithWage(int playerID)
	{
		throw null;
	}

	public int GetExpectedWage(int playerID, int contractLength = -1)
	{
		throw null;
	}

	private float GetMinAcceptableWage(int playerID, int expectedWage)
	{
		throw null;
	}

	private float GetAboveExpectedWage(int expectedWage)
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

	private void Debug(int playerID)
	{
		throw null;
	}

	public PlayerConcernContractWage()
	{
		throw null;
	}

	static PlayerConcernContractWage()
	{
		throw null;
	}
}
