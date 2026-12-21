using System.Collections.Generic;

public class SquadProfile
{
	public const byte NUMBER_OF_TOP_PLAYERS = 18;

	private readonly SquadProfilePosition _003CKeepers_003Ek__BackingField;

	private readonly SquadProfilePosition _003CDefenders_003Ek__BackingField;

	private readonly SquadProfilePosition _003CMidfielders_003Ek__BackingField;

	private readonly SquadProfilePosition _003CForwards_003Ek__BackingField;

	private short _003CtopPlayersRatingAverage_003Ek__BackingField;

	private static readonly Dictionary<int, short> _003CprofilePositionCount_003Ek__BackingField;

	private int _003CneedsPositionType_003Ek__BackingField;

	public SquadProfilePosition Keepers
	{
		get
		{
			throw null;
		}
	}

	public SquadProfilePosition Defenders
	{
		get
		{
			throw null;
		}
	}

	public SquadProfilePosition Midfielders
	{
		get
		{
			throw null;
		}
	}

	public SquadProfilePosition Forwards
	{
		get
		{
			throw null;
		}
	}

	public short topPlayersRatingAverage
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

	private static Dictionary<int, short> profilePositionCount
	{
		get
		{
			throw null;
		}
	}

	public int needsPositionType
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

	public bool keepersrequired
	{
		get
		{
			throw null;
		}
	}

	public short topKeeperRatingAverage
	{
		get
		{
			throw null;
		}
	}

	public bool defendersRequired
	{
		get
		{
			throw null;
		}
	}

	public short topDefenderRatingAverage
	{
		get
		{
			throw null;
		}
	}

	public bool midfieldersRequired
	{
		get
		{
			throw null;
		}
	}

	public short topMidfielderRatingAverage
	{
		get
		{
			throw null;
		}
	}

	public bool forwardsRequired
	{
		get
		{
			throw null;
		}
	}

	public short topForwardRatingAverage
	{
		get
		{
			throw null;
		}
	}

	public bool AnyPlayersRequired
	{
		get
		{
			throw null;
		}
	}

	public void Reset()
	{
		throw null;
	}

	public void RefreshClubTopPlayers(short clubid)
	{
		throw null;
	}

	public void Update()
	{
		throw null;
	}

	public bool tryGetRequiredPosition(RatingBandingGroup ratingBandings)
	{
		throw null;
	}

	internal bool ShouldMakeBid(PlayerData playerData)
	{
		throw null;
	}

	public SquadProfile()
	{
		throw null;
	}

	static SquadProfile()
	{
		throw null;
	}
}
