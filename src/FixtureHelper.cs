public abstract class FixtureHelper
{
	protected readonly Fixture fixture;

	public short homeClubId
	{
		get
		{
			throw null;
		}
	}

	public short awayClubId
	{
		get
		{
			throw null;
		}
	}

	public sbyte homePenalties
	{
		get
		{
			throw null;
		}
	}

	public sbyte awayPenalties
	{
		get
		{
			throw null;
		}
	}

	public byte homeScore
	{
		get
		{
			throw null;
		}
	}

	public byte awayScore
	{
		get
		{
			throw null;
		}
	}

	public FixtureHelper(Fixture fixture)
	{
		throw null;
	}

	public bool IsTieBreakerRequired()
	{
		throw null;
	}

	public abstract bool IsRound2Legs();

	public bool IsSecondLeg()
	{
		throw null;
	}

	public abstract bool IsCupTie();

	public abstract int GetLegOneHomeScore();

	public abstract int GetLegOneAwayScore();

	protected abstract bool ShouldGoToExtraTimeIfTieBreaker();

	public bool GoesToExtraTimeIfTied()
	{
		throw null;
	}

	public bool GoesToPenaltiesIfTied()
	{
		throw null;
	}

	public bool WentToPenalties()
	{
		throw null;
	}

	public string ownClubName()
	{
		throw null;
	}

	public string oppClubName()
	{
		throw null;
	}
}
