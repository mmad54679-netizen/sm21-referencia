using System.Collections.Generic;

public class PlayerSquad
{
	public static SquadStatusManager SquadStatusManager;

	private List<int> _003Cplayers_003Ek__BackingField;

	private List<int> _003Cloanedoutplayers_003Ek__BackingField;

	private readonly SortableClubPlayerList _003C_sortableplayerlist_003Ek__BackingField;

	public List<int> players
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

	public List<int> loanedoutplayers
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

	private SortableClubPlayerList _sortableplayerlist
	{
		get
		{
			throw null;
		}
	}

	public int Count
	{
		get
		{
			throw null;
		}
	}

	public int Item
	{
		get
		{
			throw null;
		}
	}

	public byte matchdayratings(int which)
	{
		throw null;
	}

	public static List<int> AllPlayers(short clubID)
	{
		throw null;
	}

	public int IndexOf(int playerId)
	{
		throw null;
	}

	public static PlayerSquad GetPlayers(short clubid)
	{
		throw null;
	}

	public SortableClubPlayerList GetPlayersAsSortableListStatic()
	{
		throw null;
	}

	public static List<int> GetLoanedOutPlayers(short clubid)
	{
		throw null;
	}

	public static void AddPlayer(short clubid, int playerid)
	{
		throw null;
	}

	public static void RemovePlayer(short clubid, int playerid)
	{
		throw null;
	}

	public static void AddLoanedOutPlayer(short parentClubId, int playerId)
	{
		throw null;
	}

	public static void RemoveLoanedOutPlayer(short parentClubId, int playerId)
	{
		throw null;
	}

	public static void Debug(short clubID)
	{
		throw null;
	}

	public static void Refresh()
	{
		throw null;
	}

	public static void AddTrainingPlayers(short ClubId)
	{
		throw null;
	}

	public static int GetClubNumberOfLoanedInPlayers(short clubId)
	{
		throw null;
	}

	public static bool HasEnoughPlayers(short ClubID, int playerID)
	{
		throw null;
	}

	public int CountPlayersInPosition(int position)
	{
		throw null;
	}

	public void PlayerRetired(int playerID, short clubID)
	{
		throw null;
	}

	public PlayerSquad()
	{
		throw null;
	}

	static PlayerSquad()
	{
		throw null;
	}
}
