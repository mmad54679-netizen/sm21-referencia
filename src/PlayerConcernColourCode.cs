public class PlayerConcernColourCode : PlayerConcern
{
	private enum ConcernLevel
	{
		GoodFitWithClub = -1,
		OkFitWithClub,
		BadFitWithClub
	}

	private static readonly (int, int) MinMax;

	private static readonly (int, int) MoraleMultiplier;

	public void Process(int playerID)
	{
		throw null;
	}

	private PlayerConcernSummary GetColourCodeHappiness(int playerID)
	{
		throw null;
	}

	private PlayerConcernSummary GetHappinessFromColour(int playerID)
	{
		throw null;
	}

	public override ConcernType GetConcernType()
	{
		throw null;
	}

	public override string GetReasonTextID(int playerID)
	{
		throw null;
	}

	protected override PlayerConcernChangeDebug CreateDebugObject(int playerID, sbyte change = 0, sbyte concern = 0)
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

	private void Debug(int playerID)
	{
		throw null;
	}

	public PlayerConcernColourCode()
	{
		throw null;
	}

	static PlayerConcernColourCode()
	{
		throw null;
	}
}
