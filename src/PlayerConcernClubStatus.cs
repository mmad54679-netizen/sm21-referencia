public class PlayerConcernClubStatus : PlayerConcern
{
	public enum ConcernLevel
	{
		VeryHappyWithClubStatus = -2,
		HappyWithClubStatus,
		IndifferentWithClubStatus,
		UnhappyWithClubStatus,
		VeryUnhappyWithClubStatus
	}

	private static readonly (int, int) MinMax;

	private static readonly (int, int) MoraleMultiplier;

	public void Process(int playerID, ClubStatusConcernData concernData)
	{
		throw null;
	}

	private PlayerConcernSummary GetHappinessWithClubStatus(int playerID, ClubStatusConcernData concernData)
	{
		throw null;
	}

	private PlayerConcernSummary LowerIfRelegated(int playerID, ClubStatusConcernData concernData, PlayerConcernSummary isHappy)
	{
		throw null;
	}

	private PlayerConcernSummary IncreaseIfTransferBanned(int playerID, PlayerConcernSummary isHappy)
	{
		throw null;
	}

	private PlayerConcernSummary LowerForLoyalty(int playerID, PlayerConcernSummary isHappy)
	{
		throw null;
	}

	private PlayerConcernSummary LowerForColourCode(int playerID, PlayerConcernSummary isHappy)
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

	protected PlayerConcernChangeDebug CreateDebugObject(int playerID, ClubStatusConcernData concernData, sbyte change = 0, sbyte concern = 0)
	{
		throw null;
	}

	private void Debug(int playerID, ClubStatusConcernData concernData)
	{
		throw null;
	}

	public PlayerConcernClubStatus()
	{
		throw null;
	}

	static PlayerConcernClubStatus()
	{
		throw null;
	}
}
