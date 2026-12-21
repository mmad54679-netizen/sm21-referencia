using System;

public class CompetitionChallenge : MainChallenge
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Action<OptionalChallenge> _003C_003E9__8_0;

		public static Action<OptionalChallenge> _003C_003E9__11_0;

		public static Predicate<ChosenLeague> _003C_003E9__16_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CSetUniqueProperties_003Eb__8_0(OptionalChallenge i)
		{
			throw null;
		}

		internal void _003CCompleteChallenge_003Eb__11_0(OptionalChallenge i)
		{
			throw null;
		}

		internal bool _003CCheckPromotionChallenge_003Eb__16_1(ChosenLeague i)
		{
			throw null;
		}
	}

	public int Requirement;

	public int CompetitionID;

	public CompetitionChallenge()
	{
		throw null;
	}

	public int GetCompID()
	{
		throw null;
	}

	public override string GetTitleString()
	{
		throw null;
	}

	public override string GetDescriptionString()
	{
		throw null;
	}

	public override string GetProgressString(int season)
	{
		throw null;
	}

	private string GetContiHistoryString(int season)
	{
		throw null;
	}

	public override void SetUniqueProperties()
	{
		throw null;
	}

	public override int GetRequirement()
	{
		throw null;
	}

	public override void CheckChallengeProgress()
	{
		throw null;
	}

	public override void CompleteChallenge()
	{
		throw null;
	}

	public override void FailedChallenge()
	{
		throw null;
	}

	private void CheckWonLeagueChallenge()
	{
		throw null;
	}

	private void CheckWonContiChallenge()
	{
		throw null;
	}

	private void CheckTrophyWins()
	{
		throw null;
	}

	private void CheckPromotionChallenge()
	{
		throw null;
	}

	private void CheckAvoidRelegationChallenge()
	{
		throw null;
	}

	public override T GetField<T>(string name)
	{
		throw null;
	}

	private bool _003CCheckPromotionChallenge_003Eb__16_0(PromotionLog i)
	{
		throw null;
	}

	private bool _003CCheckPromotionChallenge_003Eb__16_2(ChosenLeague i)
	{
		throw null;
	}

	private bool _003CCheckAvoidRelegationChallenge_003Eb__17_0(PromotionLog i)
	{
		throw null;
	}
}
