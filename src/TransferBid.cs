using System;

public class TransferBid
{
	private const float NEGOTIATION_PERCENTAGE = 0.3f;

	public const short LOAN_AMOUNT = -1;

	public const short LOAN_RETURN_AMOUNT = -2;

	public const short RESPAWN_AMOUNT = -3;

	public const short RETIRED_AMOUNT = -4;

	public const short NEW_CONTRACT_AMOUNT = -5;

	public const short FREE_AGENT_AMOUNT = -6;

	private short _003CclubIdFrom_003Ek__BackingField;

	private short _003CclubIdTo_003Ek__BackingField;

	private int _003CplayerId_003Ek__BackingField;

	private DateTime _003Cdate_003Ek__BackingField;

	private int _003Camount_003Ek__BackingField;

	private short _003CsellonPercentage_003Ek__BackingField;

	private eBidStatus _003Cprocessed_003Ek__BackingField;

	private short _003CnegotiationCount_003Ek__BackingField;

	private ContractInfo _003Ccontract_003Ek__BackingField;

	private int _003CsuggestedAmount_003Ek__BackingField;

	private int _003CpreviousOffer_003Ek__BackingField;

	public short clubIdFrom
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

	public short clubIdTo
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

	public int playerId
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

	public DateTime date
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

	public int amount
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

	public short sellonPercentage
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

	public eBidStatus processed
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

	public short negotiationCount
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

	public ContractInfo contract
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

	public int suggestedAmount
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

	public int previousOffer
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

	public bool PlayerRejected()
	{
		throw null;
	}

	public void TryWithdrawContract()
	{
		throw null;
	}

	public void rejectTransferBid(eBidStatus reason, float requiredBid = 0f)
	{
		throw null;
	}

	public void accept(bool chairmanAccepts = false)
	{
		throw null;
	}

	public bool Process(bool isLastDay)
	{
		throw null;
	}

	public void StorePreviousOffer(int Amount)
	{
		throw null;
	}

	public bool isUnprocessedBidForPlayerFromClub(int playerId, short ClubId)
	{
		throw null;
	}

	public bool isUnprocessedBidForPlayer(int playerIdx)
	{
		throw null;
	}

	public static float getRequiredTransferBidAmount(int playerId, short clubFromId, float value, bool fixSeed = true)
	{
		throw null;
	}

	public void acceptContractOffer()
	{
		throw null;
	}

	public void rejectContractOffer(eContractRejectReason reason, int demandedWages = 0, short preferredClub = 0)
	{
		throw null;
	}

	public bool managedClubBalanceSufficient()
	{
		throw null;
	}

	public TransferBid()
	{
		throw null;
	}
}
