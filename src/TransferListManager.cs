using System;
using System.Collections.Generic;

public class TransferListManager
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<int, float> _003C_003E9__17_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal float _003CloanListByValue_003Eb__17_0(int id)
		{
			throw null;
		}
	}

	internal const int MANAGED_CLUB_MAX_BIDS_PER_RUN = 6;

	internal const int MANAGED_CLUB_CHANCE_BIDS_PER_RUN = 6;

	private List<int> _003CtransferList_003Ek__BackingField;

	private List<int> _003CloanList_003Ek__BackingField;

	public List<int> transferList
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

	public List<int> loanList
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

	public int Count
	{
		get
		{
			throw null;
		}
	}

	public void RemoveFromLists(int playerID)
	{
		throw null;
	}

	public bool AddToTransferList(int playerID)
	{
		throw null;
	}

	public void RemovePlayerFromTransferList(int playerId)
	{
		throw null;
	}

	public bool IsOnTransferList(int playerID)
	{
		throw null;
	}

	public bool IsOnLoanList(int playerID)
	{
		throw null;
	}

	public List<int> loanListByValue(bool includeUserClub = false)
	{
		throw null;
	}

	public void processManagedClubTransferListedPlayers()
	{
		throw null;
	}

	internal void MakeBidForUnmanagedClubNonListedPlayer()
	{
		throw null;
	}

	public bool isPlayerOnLoanList(int playerId)
	{
		throw null;
	}

	public bool AddToLoanList(int playerID)
	{
		throw null;
	}

	public bool RemoveFromLoanList(int playerID)
	{
		throw null;
	}

	public void RemovePlayerFromLoanList(int playerId)
	{
		throw null;
	}

	public TransferListManager()
	{
		throw null;
	}
}
