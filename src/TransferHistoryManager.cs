using System;
using System.Collections.Generic;

public class TransferHistoryManager
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<Transfer, bool> _003C_003E9__7_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003CHistoryForPlayer_003Eb__7_0(Transfer r)
		{
			throw null;
		}
	}

	private readonly List<Transfer> _003CtransferHistory_003Ek__BackingField;

	public List<Transfer> transferHistory
	{
		get
		{
			throw null;
		}
	}

	public void PersistTransferHistory()
	{
		throw null;
	}

	public void RemoveDuplicateClubForPlayerEntries(int playerId, short clubId)
	{
		throw null;
	}

	public List<Transfer> Top5RecentTransfers()
	{
		throw null;
	}

	public List<Transfer> History()
	{
		throw null;
	}

	public List<Transfer> HistoryForPlayer(int PlayerId)
	{
		throw null;
	}

	public List<Transfer> SeasonHistory()
	{
		throw null;
	}

	public int FutureClubAssociationId(int _PlayerId, short _ClubId, DateTime _Date)
	{
		throw null;
	}

	public List<Transfer> getClubTransfersCompleted(short clubID, bool currentSeason = false)
	{
		throw null;
	}

	public Transfer AddTransfer(int playerID, short clubIdTo, short clubIdFrom, int amount, DateTime theDate)
	{
		throw null;
	}

	public bool IsOnLoanList(int playerID)
	{
		throw null;
	}

	public List<Transfer> LoanedOutByClub(int clubID)
	{
		throw null;
	}

	public TransferHistoryManager()
	{
		throw null;
	}
}
