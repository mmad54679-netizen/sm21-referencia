using System;
using System.Collections.Generic;

public class Transfers
{
	public const byte TRANSFERS_MAX_DOMESTIC_PER_CLUB = 1;

	public const byte RELEASE_FREE_MAX_RATING = 80;

	public const byte PLAYER_LOAN_CONSIDERATION_AGE = 33;

	public const byte PLAYER_RATING_TRIGGER_COMPETING_BIDS = 80;

	public const byte PLAYER_POTENTIAL_TRIGGER_COMPETING_BIDS = 87;

	public const byte MANAGED_CLUB_MAX_BIDS_RECEIEVED = 4;

	public const byte MAX_CLUBS_INTERESTED_IN_PLAYER = 5;

	public const byte UNMANAGED_BID_RATING_THRESHOLD = 90;

	public const byte TRANSFER_LIST_MAX_RATING = 87;

	public const byte TRANSFER_LIST_MAX_RATING_FOR_YOUNG_PLAYERS = 81;

	public const byte BANDINGS_PLAYER_YOUNG_AGE = 23;

	public const byte PLAYER_TALK_TO_CLUB_REQUIRED_SCORE = 45;

	public const byte PLAYER_ACCEPT_LOAN_BID_SCORE = 40;

	public const byte MANAGED_CLUB_PLAYER_BID_BUFFER_DAYS_MIN = 21;

	public const byte MANAGED_CLUB_PLAYER_BID_BUFFER_DAYS_MAX = 35;

	public const byte CLUB_NUM_TOP_PLAYERS = 5;

	public const byte INJURY_MAX_LENGTH = 7;

	public const int MIN_TRANSFER_TIER_OVERSEAS_BID = 5;

	private static Transfers _003Cinstance_003Ek__BackingField;

	private readonly TransferWindowHandler _003CtransferWindowHandler_003Ek__BackingField;

	private readonly TransferTierList _003CtransferTierList_003Ek__BackingField;

	private readonly TransferBidManager _003CbidManager_003Ek__BackingField;

	private DateTime _003ClastDateTransfersProcessed_003Ek__BackingField;

	private readonly Dictionary<int, ListInt> _003CplayerDataClubsInterested_003Ek__BackingField;

	private readonly bool _003Cg_transfersEnabled_003Ek__BackingField;

	private PendingTransferList _003CpendingTransfers_003Ek__BackingField;

	private List<int> _003CtransfersInProgress_003Ek__BackingField;

	private readonly BigPlayers _003CbigPlayers_003Ek__BackingField;

	private DateTime _003CsixWeeksAgo_003Ek__BackingField;

	private DateTime _003ConeWeekAgo_003Ek__BackingField;

	private readonly List<short> _003CclubsToRefresh_003Ek__BackingField;

	private readonly TransferHistoryManager _003ChistoryManager_003Ek__BackingField;

	private readonly TransferListManager _003CtransferListManager_003Ek__BackingField;

	private readonly TransferTransactions _003CtransferTransactions_003Ek__BackingField;

	private const int RGYBChance = 30;

	private readonly bool[] _003CActiveClubList_003Ek__BackingField;

	private readonly UnattachedPlayerManager _003CunattachedPlayerManager_003Ek__BackingField;

	private readonly TransfersDebug _003CtransfersDebug_003Ek__BackingField;

	public static Transfers instance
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

	public TransferWindowHandler transferWindowHandler
	{
		get
		{
			throw null;
		}
	}

	public TransferTierList transferTierList
	{
		get
		{
			throw null;
		}
	}

	public TransferBidManager bidManager
	{
		get
		{
			throw null;
		}
	}

	private DateTime lastDateTransfersProcessed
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

	public Dictionary<int, ListInt> playerDataClubsInterested
	{
		get
		{
			throw null;
		}
	}

	private bool g_transfersEnabled
	{
		get
		{
			throw null;
		}
	}

	public PendingTransferList pendingTransfers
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

	private List<int> transfersInProgress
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

	public BigPlayers bigPlayers
	{
		get
		{
			throw null;
		}
	}

	private DateTime sixWeeksAgo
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

	private DateTime oneWeekAgo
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

	public List<short> clubsToRefresh
	{
		get
		{
			throw null;
		}
	}

	public TransferHistoryManager historyManager
	{
		get
		{
			throw null;
		}
	}

	public TransferListManager transferListManager
	{
		get
		{
			throw null;
		}
	}

	public TransferTransactions transferTransactions
	{
		get
		{
			throw null;
		}
	}

	public bool[] ActiveClubList
	{
		get
		{
			throw null;
		}
	}

	internal UnattachedPlayerManager unattachedPlayerManager
	{
		get
		{
			throw null;
		}
	}

	internal TransfersDebug transfersDebug
	{
		get
		{
			throw null;
		}
	}

	public static Transfers GetInstance()
	{
		throw null;
	}

	public void SendMessages(int leagueCountry)
	{
		throw null;
	}

	public void initialise(DateTime currentDate, bool isLoadGame = false)
	{
		throw null;
	}

	private void InitProfileLists(bool createOriginalProfile = false)
	{
		throw null;
	}

	public bool Process()
	{
		throw null;
	}

	private float RoundedBidAmount(float bidAmount)
	{
		throw null;
	}

	private void DeleteExpiredBids()
	{
		throw null;
	}

	public short CompareClubTo(Club club, Club compareClub)
	{
		throw null;
	}

	public void acceptContractOffer(LoanBid bid)
	{
		throw null;
	}

	internal void removeClubFromPlayerInterestedList(int playerId, int clubId)
	{
		throw null;
	}

	public void createPendingTransfer(int playerId, short clubIdFrom, short clubIdTo, int amount, DateTime date, ContractInfo contract = null)
	{
		throw null;
	}

	public List<short> PartnerClubs(short managedClubId)
	{
		throw null;
	}

	public bool IsPlayerOnTransferList(int playerid, bool forUIPurposes = true)
	{
		throw null;
	}

	public bool IsPlayerOnTransferList(int playerid, short clubid, bool forUIPurposes = true)
	{
		throw null;
	}

	public void setupPlayersWhoWantToMoveToBiggerClub()
	{
		throw null;
	}

	private void processPendingTransfers()
	{
		throw null;
	}

	public void AddToRefreshList(short clubId)
	{
		throw null;
	}

	public void removePlayerFromInProgressList(int playerId)
	{
		throw null;
	}

	public void addPlayerToInProgressList(int playerId)
	{
		throw null;
	}

	public bool playerOnBlackList(int playerId)
	{
		throw null;
	}

	public bool isPlayerAvailable(int playerId, short clubId)
	{
		throw null;
	}

	public bool willBuyFromAssociation(short assocId, short partnerAssocId)
	{
		throw null;
	}

	public List<int> getPlayersForClub(short clubId, List<short> clubList, RatingBandingGroup requiredBands, int maxPlayers)
	{
		throw null;
	}

	public bool isPlayerOnInProgressList(int playerId)
	{
		throw null;
	}

	public DateTime getLastBidDate(int playerId)
	{
		throw null;
	}

	public PendingTransfer getPendingTransfer(int playerId)
	{
		throw null;
	}

	public void addClubToPlayerInterestedList(int playerId, int clubId)
	{
		throw null;
	}

	public bool managedClubCanReceiveBid()
	{
		throw null;
	}

	public bool clubSquadCapReached(short clubId)
	{
		throw null;
	}

	public bool pendingTransferExists(int playerId)
	{
		throw null;
	}

	public void confirmContractOffer(int playerID, ePlayerSquadStatus squadStatus, int wagespw, int signingfee, int contractLength, DateTime contractExpiry, int goalBonus, int appearanceBonus)
	{
		throw null;
	}

	public bool CanReleasePlayer(int playerID)
	{
		throw null;
	}

	public bool CanClubLetPlayerGo(int playerID)
	{
		throw null;
	}

	public bool CheckEnoughHomeGrownPlayers(short clubID)
	{
		throw null;
	}

	public void TakeJobOffer(short managedClubDataId)
	{
		throw null;
	}

	internal List<int> TransferListForClub(short clubId)
	{
		throw null;
	}

	public void processAll(bool isLastDay = false, eLastDayPhase lastDayPhase = eLastDayPhase.None)
	{
		throw null;
	}

	private void AssociationProcessTransfers(short assocId, bool isLastDay)
	{
		throw null;
	}

	public Transfers()
	{
		throw null;
	}
}
