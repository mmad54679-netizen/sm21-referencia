// namespace: (global)
// kind: class
// source: dump.cs lines 506130-506432

public class Transfers // TypeDefIndex: 9815
{
	// Fields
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
	[CompilerGeneratedAttribute] // RVA: 0xE46158 Offset: 0xE46158 VA: 0xE46158
	private static Transfers <instance>k__BackingField; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE46168 Offset: 0xE46168 VA: 0xE46168
	private readonly TransferWindowHandler <transferWindowHandler>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE46178 Offset: 0xE46178 VA: 0xE46178
	private readonly TransferTierList <transferTierList>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE46188 Offset: 0xE46188 VA: 0xE46188
	private readonly TransferBidManager <bidManager>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE46198 Offset: 0xE46198 VA: 0xE46198
	private DateTime <lastDateTransfersProcessed>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE461A8 Offset: 0xE461A8 VA: 0xE461A8
	private readonly Dictionary<int, ListInt> <playerDataClubsInterested>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE461B8 Offset: 0xE461B8 VA: 0xE461B8
	private readonly bool <g_transfersEnabled>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE461C8 Offset: 0xE461C8 VA: 0xE461C8
	private PendingTransferList <pendingTransfers>k__BackingField; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xE461D8 Offset: 0xE461D8 VA: 0xE461D8
	private List<int> <transfersInProgress>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE461E8 Offset: 0xE461E8 VA: 0xE461E8
	private readonly BigPlayers <bigPlayers>k__BackingField; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xE461F8 Offset: 0xE461F8 VA: 0xE461F8
	private DateTime <sixWeeksAgo>k__BackingField; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xE46208 Offset: 0xE46208 VA: 0xE46208
	private DateTime <oneWeekAgo>k__BackingField; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xE46218 Offset: 0xE46218 VA: 0xE46218
	private readonly List<short> <clubsToRefresh>k__BackingField; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xE46228 Offset: 0xE46228 VA: 0xE46228
	private readonly TransferHistoryManager <historyManager>k__BackingField; // 0x70
	[CompilerGeneratedAttribute] // RVA: 0xE46238 Offset: 0xE46238 VA: 0xE46238
	private readonly TransferListManager <transferListManager>k__BackingField; // 0x78
	[CompilerGeneratedAttribute] // RVA: 0xE46248 Offset: 0xE46248 VA: 0xE46248
	private readonly TransferTransactions <transferTransactions>k__BackingField; // 0x80
	private const int RGYBChance = 30;
	[CompilerGeneratedAttribute] // RVA: 0xE46258 Offset: 0xE46258 VA: 0xE46258
	private readonly bool[] <ActiveClubList>k__BackingField; // 0x88
	[CompilerGeneratedAttribute] // RVA: 0xE46268 Offset: 0xE46268 VA: 0xE46268
	private readonly UnattachedPlayerManager <unattachedPlayerManager>k__BackingField; // 0x90
	[CompilerGeneratedAttribute] // RVA: 0xE46278 Offset: 0xE46278 VA: 0xE46278
	private readonly TransfersDebug <transfersDebug>k__BackingField; // 0x98

	// Properties
	public static Transfers instance { get; set; }
	public TransferWindowHandler transferWindowHandler { get; }
	public TransferTierList transferTierList { get; }
	public TransferBidManager bidManager { get; }
	private DateTime lastDateTransfersProcessed { get; set; }
	public Dictionary<int, ListInt> playerDataClubsInterested { get; }
	private bool g_transfersEnabled { get; }
	public PendingTransferList pendingTransfers { get; set; }
	private List<int> transfersInProgress { get; set; }
	public BigPlayers bigPlayers { get; }
	private DateTime sixWeeksAgo { get; set; }
	private DateTime oneWeekAgo { get; set; }
	public List<short> clubsToRefresh { get; }
	public TransferHistoryManager historyManager { get; }
	public TransferListManager transferListManager { get; }
	public TransferTransactions transferTransactions { get; }
	public bool[] ActiveClubList { get; }
	internal UnattachedPlayerManager unattachedPlayerManager { get; }
	internal TransfersDebug transfersDebug { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE5ADE4 Offset: 0xE5ADE4 VA: 0xE5ADE4
	// RVA: 0x13BDE00 Offset: 0x13BDE00 VA: 0x13BDE00
	public static Transfers get_instance() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5ADF4 Offset: 0xE5ADF4 VA: 0xE5ADF4
	// RVA: 0x13BDE50 Offset: 0x13BDE50 VA: 0x13BDE50
	public static void set_instance(Transfers value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AE04 Offset: 0xE5AE04 VA: 0xE5AE04
	// RVA: 0x13BDEA4 Offset: 0x13BDEA4 VA: 0x13BDEA4
	public TransferWindowHandler get_transferWindowHandler() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AE14 Offset: 0xE5AE14 VA: 0xE5AE14
	// RVA: 0x13BDEAC Offset: 0x13BDEAC VA: 0x13BDEAC
	public TransferTierList get_transferTierList() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AE24 Offset: 0xE5AE24 VA: 0xE5AE24
	// RVA: 0x13BDEB4 Offset: 0x13BDEB4 VA: 0x13BDEB4
	public TransferBidManager get_bidManager() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AE34 Offset: 0xE5AE34 VA: 0xE5AE34
	// RVA: 0x13BDEBC Offset: 0x13BDEBC VA: 0x13BDEBC
	private DateTime get_lastDateTransfersProcessed() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AE44 Offset: 0xE5AE44 VA: 0xE5AE44
	// RVA: 0x13BDEC4 Offset: 0x13BDEC4 VA: 0x13BDEC4
	private void set_lastDateTransfersProcessed(DateTime value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AE54 Offset: 0xE5AE54 VA: 0xE5AE54
	// RVA: 0x13BDECC Offset: 0x13BDECC VA: 0x13BDECC
	public Dictionary<int, ListInt> get_playerDataClubsInterested() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AE64 Offset: 0xE5AE64 VA: 0xE5AE64
	// RVA: 0x13BDED4 Offset: 0x13BDED4 VA: 0x13BDED4
	private bool get_g_transfersEnabled() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AE74 Offset: 0xE5AE74 VA: 0xE5AE74
	// RVA: 0x13BDEDC Offset: 0x13BDEDC VA: 0x13BDEDC
	public PendingTransferList get_pendingTransfers() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AE84 Offset: 0xE5AE84 VA: 0xE5AE84
	// RVA: 0x13BDEE4 Offset: 0x13BDEE4 VA: 0x13BDEE4
	public void set_pendingTransfers(PendingTransferList value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AE94 Offset: 0xE5AE94 VA: 0xE5AE94
	// RVA: 0x13BDEEC Offset: 0x13BDEEC VA: 0x13BDEEC
	private List<int> get_transfersInProgress() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AEA4 Offset: 0xE5AEA4 VA: 0xE5AEA4
	// RVA: 0x13BDEF4 Offset: 0x13BDEF4 VA: 0x13BDEF4
	private void set_transfersInProgress(List<int> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AEB4 Offset: 0xE5AEB4 VA: 0xE5AEB4
	// RVA: 0x13BDEFC Offset: 0x13BDEFC VA: 0x13BDEFC
	public BigPlayers get_bigPlayers() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AEC4 Offset: 0xE5AEC4 VA: 0xE5AEC4
	// RVA: 0x13BDF04 Offset: 0x13BDF04 VA: 0x13BDF04
	private DateTime get_sixWeeksAgo() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AED4 Offset: 0xE5AED4 VA: 0xE5AED4
	// RVA: 0x13BDF0C Offset: 0x13BDF0C VA: 0x13BDF0C
	private void set_sixWeeksAgo(DateTime value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AEE4 Offset: 0xE5AEE4 VA: 0xE5AEE4
	// RVA: 0x13BDF14 Offset: 0x13BDF14 VA: 0x13BDF14
	private DateTime get_oneWeekAgo() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AEF4 Offset: 0xE5AEF4 VA: 0xE5AEF4
	// RVA: 0x13BDF1C Offset: 0x13BDF1C VA: 0x13BDF1C
	private void set_oneWeekAgo(DateTime value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AF04 Offset: 0xE5AF04 VA: 0xE5AF04
	// RVA: 0x13BDF24 Offset: 0x13BDF24 VA: 0x13BDF24
	public List<short> get_clubsToRefresh() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AF14 Offset: 0xE5AF14 VA: 0xE5AF14
	// RVA: 0x13BDF2C Offset: 0x13BDF2C VA: 0x13BDF2C
	public TransferHistoryManager get_historyManager() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AF24 Offset: 0xE5AF24 VA: 0xE5AF24
	// RVA: 0x13BDF34 Offset: 0x13BDF34 VA: 0x13BDF34
	public TransferListManager get_transferListManager() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AF34 Offset: 0xE5AF34 VA: 0xE5AF34
	// RVA: 0x13BDF3C Offset: 0x13BDF3C VA: 0x13BDF3C
	public TransferTransactions get_transferTransactions() { }

	// RVA: 0x13BDF44 Offset: 0x13BDF44 VA: 0x13BDF44
	public static Transfers GetInstance() { }

	// RVA: 0x13BE270 Offset: 0x13BE270 VA: 0x13BE270
	public void SendMessages(int leagueCountry) { }

	// RVA: 0x13BE294 Offset: 0x13BE294 VA: 0x13BE294
	public void initialise(DateTime currentDate, bool isLoadGame = False) { }

	// RVA: 0x13BE4C4 Offset: 0x13BE4C4 VA: 0x13BE4C4
	private void InitProfileLists(bool createOriginalProfile = False) { }

	// RVA: 0x13BEE94 Offset: 0x13BEE94 VA: 0x13BEE94
	public bool Process() { }

	// RVA: 0x13BF4CC Offset: 0x13BF4CC VA: 0x13BF4CC
	private float RoundedBidAmount(float bidAmount) { }

	// RVA: 0x13BF59C Offset: 0x13BF59C VA: 0x13BF59C
	private void DeleteExpiredBids() { }

	// RVA: 0x13BF5B8 Offset: 0x13BF5B8 VA: 0x13BF5B8
	public short CompareClubTo(Club club, Club compareClub) { }

	// RVA: 0x13BF5F4 Offset: 0x13BF5F4 VA: 0x13BF5F4
	public void acceptContractOffer(LoanBid bid) { }

	// RVA: 0x13BFC54 Offset: 0x13BFC54 VA: 0x13BFC54
	internal void removeClubFromPlayerInterestedList(int playerId, int clubId) { }

	// RVA: 0x13BF868 Offset: 0x13BF868 VA: 0x13BF868
	public void createPendingTransfer(int playerId, short clubIdFrom, short clubIdTo, int amount, DateTime date, ContractInfo contract) { }

	// RVA: 0x13BFD74 Offset: 0x13BFD74 VA: 0x13BFD74
	public List<short> PartnerClubs(short managedClubId) { }

	// RVA: 0x13C001C Offset: 0x13C001C VA: 0x13C001C
	public bool IsPlayerOnTransferList(int playerid, bool forUIPurposes = True) { }

	// RVA: 0x13C00A8 Offset: 0x13C00A8 VA: 0x13C00A8
	public bool IsPlayerOnTransferList(int playerid, short clubid, bool forUIPurposes = True) { }

	// RVA: 0x13BE500 Offset: 0x13BE500 VA: 0x13BE500
	public void setupPlayersWhoWantToMoveToBiggerClub() { }

	// RVA: 0x13C0254 Offset: 0x13C0254 VA: 0x13C0254
	private void processPendingTransfers() { }

	// RVA: 0x13C03E4 Offset: 0x13C03E4 VA: 0x13C03E4
	public void AddToRefreshList(short clubId) { }

	// RVA: 0x13BFB94 Offset: 0x13BFB94 VA: 0x13BFB94
	public void removePlayerFromInProgressList(int playerId) { }

	// RVA: 0x13C0484 Offset: 0x13C0484 VA: 0x13C0484
	public void addPlayerToInProgressList(int playerId) { }

	// RVA: 0x13C051C Offset: 0x13C051C VA: 0x13C051C
	public bool playerOnBlackList(int playerId) { }

	// RVA: 0x13C058C Offset: 0x13C058C VA: 0x13C058C
	public bool isPlayerAvailable(int playerId, short clubId) { }

	// RVA: 0x13BFF54 Offset: 0x13BFF54 VA: 0x13BFF54
	public bool willBuyFromAssociation(short assocId, short partnerAssocId) { }

	// RVA: 0x13C06B0 Offset: 0x13C06B0 VA: 0x13C06B0
	public List<int> getPlayersForClub(short clubId, List<short> clubList, RatingBandingGroup requiredBands, int maxPlayers) { }

	// RVA: 0x13C1224 Offset: 0x13C1224 VA: 0x13C1224
	public bool isPlayerOnInProgressList(int playerId) { }

	// RVA: 0x13C12C8 Offset: 0x13C12C8 VA: 0x13C12C8
	public DateTime getLastBidDate(int playerId) { }

	// RVA: 0x13C13F4 Offset: 0x13C13F4 VA: 0x13C13F4
	public PendingTransfer getPendingTransfer(int playerId) { }

	// RVA: 0x13C1410 Offset: 0x13C1410 VA: 0x13C1410
	public void addClubToPlayerInterestedList(int playerId, int clubId) { }

	// RVA: 0x13C1630 Offset: 0x13C1630 VA: 0x13C1630
	public bool managedClubCanReceiveBid() { }

	// RVA: 0x13C16E0 Offset: 0x13C16E0 VA: 0x13C16E0
	public bool clubSquadCapReached(short clubId) { }

	// RVA: 0x13C1738 Offset: 0x13C1738 VA: 0x13C1738
	public bool pendingTransferExists(int playerId) { }

	// RVA: 0x13C17D0 Offset: 0x13C17D0 VA: 0x13C17D0
	public void confirmContractOffer(int playerID, ePlayerSquadStatus squadStatus, int wagespw, int signingfee, int contractLength, DateTime contractExpiry, int goalBonus, int appearanceBonus) { }

	// RVA: 0x13C19EC Offset: 0x13C19EC VA: 0x13C19EC
	public bool CanReleasePlayer(int playerID) { }

	// RVA: 0x13C1CEC Offset: 0x13C1CEC VA: 0x13C1CEC
	public bool CanClubLetPlayerGo(int playerID) { }

	// RVA: 0x13C1CF4 Offset: 0x13C1CF4 VA: 0x13C1CF4
	public bool CheckEnoughHomeGrownPlayers(short clubID) { }

	// RVA: 0x13C1F04 Offset: 0x13C1F04 VA: 0x13C1F04
	public void TakeJobOffer(short managedClubDataId) { }

	// RVA: 0x13C113C Offset: 0x13C113C VA: 0x13C113C
	internal List<int> TransferListForClub(short clubId) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AF44 Offset: 0xE5AF44 VA: 0xE5AF44
	// RVA: 0x13C20FC Offset: 0x13C20FC VA: 0x13C20FC
	public bool[] get_ActiveClubList() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AF54 Offset: 0xE5AF54 VA: 0xE5AF54
	// RVA: 0x13C2104 Offset: 0x13C2104 VA: 0x13C2104
	internal UnattachedPlayerManager get_unattachedPlayerManager() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5AF64 Offset: 0xE5AF64 VA: 0xE5AF64
	// RVA: 0x13C210C Offset: 0x13C210C VA: 0x13C210C
	internal TransfersDebug get_transfersDebug() { }

	// RVA: 0x13BF120 Offset: 0x13BF120 VA: 0x13BF120
	public void processAll(bool isLastDay = False, eLastDayPhase lastDayPhase = 0) { }

	// RVA: 0x13C2114 Offset: 0x13C2114 VA: 0x13C2114
	private void AssociationProcessTransfers(short assocId, bool isLastDay) { }

	// RVA: 0x13BE02C Offset: 0x13BE02C VA: 0x13BE02C
	public void .ctor() { }
}

// Namespace: 
