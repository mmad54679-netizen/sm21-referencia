using System.Collections.Generic;

public class PlayerSquadStatus
{
	public enum Mode
	{
		OwnPlayer,
		TransferBid,
		LoanBid
	}

	private static readonly Dictionary<ePlayerSquadStatus, int> playerStatusValue;

	public static string GetStatusString(ePlayerSquadStatus status)
	{
		throw null;
	}

	public static List<ePlayerSquadStatus> GetAvailableSquadStatuses(PlayerData playerData, Mode mode)
	{
		throw null;
	}

	public static int Compare(ePlayerSquadStatus status1, ePlayerSquadStatus status2)
	{
		throw null;
	}

	public static ePlayerSquadStatus GetNextBestSquadStatus(ePlayerSquadStatus currentSquadStatus)
	{
		throw null;
	}

	public static ePlayerSquadStatus GetNextWorstSquadStatus(ePlayerSquadStatus currentSquadStatus)
	{
		throw null;
	}

	public PlayerSquadStatus()
	{
		throw null;
	}

	static PlayerSquadStatus()
	{
		throw null;
	}
}
