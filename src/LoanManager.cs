using System.Collections.Generic;

public class LoanManager
{
	private List<LoanBid> _003CloanBids_003Ek__BackingField;

	public List<LoanBid> loanBids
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

	public void bidForUnmanagedClubListedPlayers()
	{
		throw null;
	}

	public bool HasMadeLoanBid(int playerID, int clubID)
	{
		throw null;
	}

	public int GetNumberActiveLoanInBids(int clubId)
	{
		throw null;
	}

	public int getWaitingLoanBidCountFromClub(int clubId)
	{
		throw null;
	}

	public LoanBid GetLoanBid(int clubID, int playerID)
	{
		throw null;
	}

	public void processLoanBids(bool isLastDay = false, eLastDayPhase lastDayPhase = eLastDayPhase.None)
	{
		throw null;
	}

	public void RejectAllLoanBidsForPlayer(int playerId)
	{
		throw null;
	}

	public bool unmanagedClubMakeLoanApproach(int playerId, short currentClubId, short approachingClubId)
	{
		throw null;
	}

	public bool placeLoanBid(short clubIdFrom, int playerId, int monthlyFee, short duration, ContractInfo contract = null)
	{
		throw null;
	}

	public void SetupPreGameLoans()
	{
		throw null;
	}

	public bool RecallPlayerFromLoan(int playerID)
	{
		throw null;
	}

	public int getPlayersLoanIndex(int playerID)
	{
		throw null;
	}

	public short GetLoanPlayerParentClubID(int playerid)
	{
		throw null;
	}

	public bool TerminatePlayerLoan(int playerID)
	{
		throw null;
	}

	public void SetupLoanReturnTransfer(Transfer transfer)
	{
		throw null;
	}

	public int getUnprocessedLoanBidCountForPlayer(int playerId)
	{
		throw null;
	}

	public LoanBid UnprocessedLoanBid(int playerId, int clubIdFrom = -1)
	{
		throw null;
	}

	public void rejectLoanBid(LoanBid bid)
	{
		throw null;
	}

	public Dictionary<short, List<int>> GetAllPlayersOnLoanByClub()
	{
		throw null;
	}

	public void loanedOutForClubContractRenewals(PlayerContractHelper helper)
	{
		throw null;
	}

	public void acceptLoanBid(LoanBid bid)
	{
		throw null;
	}

	public void withdrawLoanBid(int playerID, short clubFromID, int msgType)
	{
		throw null;
	}

	public void rejectLoanBidForPlayerFromClub(int clubId, int playerId)
	{
		throw null;
	}

	public void DeleteExpiredBids()
	{
		throw null;
	}

	public void MakeLoanBidsForClub(short clubId, List<short> partnerAssocs)
	{
		throw null;
	}

	public LoanManager()
	{
		throw null;
	}
}
