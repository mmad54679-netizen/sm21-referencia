using System.Collections.Generic;

public class TransferBidManager
{
	public const int BID_RESPONSE_DEADLINE_SECS = 1209600;

	public const int BID_CONTRACT_COMPLETION_DEADLINE_SECS = 1814400;

	public const int BID_OLD_TRANSFER_BIDS = 7776000;

	private const byte MAX_UNPROCESSED_BIDS_PER_PLAYER = 3;

	private List<TransferBid> _003CtransferBids_003Ek__BackingField;

	private readonly LoanManager _003CloanManager_003Ek__BackingField;

	private short _003CbidsForManagedPlayersThisTurn_003Ek__BackingField;

	private readonly List<int> _003CtransferBlackList_003Ek__BackingField;

	public List<TransferBid> transferBids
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

	public LoanManager loanManager
	{
		get
		{
			throw null;
		}
	}

	public short bidsForManagedPlayersThisTurn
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

	public List<int> transferBlackList
	{
		get
		{
			throw null;
		}
	}

	internal void MakeLoanBidsForClub(short clubId, List<short> partnerAssocs)
	{
		throw null;
	}

	public short GetLoanPlayerParentClubID(int playerid)
	{
		throw null;
	}

	public LoanBid UnprocessedLoanBid(int playerId, short clubIdFrom = -1)
	{
		throw null;
	}

	public LoanBid GetLoanBid(int clubID, int playerID)
	{
		throw null;
	}

	public void Reset()
	{
		throw null;
	}

	internal void process(bool isLastDay, eLastDayPhase lastDayPhase)
	{
		throw null;
	}

	internal void rejectAllBidsForPLayer(short clubToID, int playerID, int value)
	{
		throw null;
	}

	public void DeleteExpiredBids()
	{
		throw null;
	}

	public void removeAllBidsForPlayer(int playerId)
	{
		throw null;
	}

	public int getUnprocessedBidCountFromClub(int clubId)
	{
		throw null;
	}

	public int getWaitingBidCountFromClub(int clubId)
	{
		throw null;
	}

	public int getWaitingContractsCountFromClub(int clubId)
	{
		throw null;
	}

	public bool tryBidForPlayer(int playerId, short fromClubId)
	{
		throw null;
	}

	public bool clubHasFailedBidForPlayer(int playerId, int clubId)
	{
		throw null;
	}

	public bool placeTransferBid(short clubIdFrom, int playerId, float amount)
	{
		throw null;
	}

	public int getUnprocessedBidCountForPlayer(int playerid)
	{
		throw null;
	}

	public List<TransferBid> getUnprocessedBidForPlayer(int playerid)
	{
		throw null;
	}

	public bool canMakeBidForPlayer(int playerId)
	{
		throw null;
	}

	public TransferBid UnprocessedBid(int playerId, short clubIdFrom = -1)
	{
		throw null;
	}

	public bool HasUnprocessedBid(int playerId)
	{
		throw null;
	}

	public bool HasUnprocessedBidFromClub(int playerId, short ClubId)
	{
		throw null;
	}

	public bool clubsHaveHadRivalBids(int club1Id, int club2Id, int maxDays = 14)
	{
		throw null;
	}

	public void removeUnprocessedTransferBids(int playerID, int clubID = 0)
	{
		throw null;
	}

	public void processTransferBids(bool isLastDay = false, eLastDayPhase lastDayPhase = eLastDayPhase.None)
	{
		throw null;
	}

	public void processContractOffers()
	{
		throw null;
	}

	public int getManagedClubUnprocessedBids()
	{
		throw null;
	}

	public bool unprocessedBidsForPlayer(int playerId)
	{
		throw null;
	}

	public eBidStatus bidStatusForPlayer(int playerId)
	{
		throw null;
	}

	public bool hasImminentTransferBid(int playerID)
	{
		throw null;
	}

	public TransferBid GetTransferBid(int clubID, int playerID)
	{
		throw null;
	}

	public void rejectAllBidsForPLayer(int playerId, eBidStatus reason)
	{
		throw null;
	}

	public void removeBidFromClub(short clubId, int playerId)
	{
		throw null;
	}

	public void withdrawTransferBid(int playerID, int msgType)
	{
		throw null;
	}

	public void FindClubToBidForPlay(int playerId, List<short> clubsInterested, int MaxBids = 1)
	{
		throw null;
	}

	public TransferBidManager()
	{
		throw null;
	}
}
