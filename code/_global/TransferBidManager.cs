// namespace: (global)
// kind: class
// source: dump.cs lines 504772-504926

public class TransferBidManager // TypeDefIndex: 9787
{
	// Fields
	public const int BID_RESPONSE_DEADLINE_SECS = 1209600;
	public const int BID_CONTRACT_COMPLETION_DEADLINE_SECS = 1814400;
	public const int BID_OLD_TRANSFER_BIDS = 7776000;
	private const byte MAX_UNPROCESSED_BIDS_PER_PLAYER = 3;
	[CompilerGeneratedAttribute] // RVA: 0xE45DD8 Offset: 0xE45DD8 VA: 0xE45DD8
	private List<TransferBid> <transferBids>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE45DE8 Offset: 0xE45DE8 VA: 0xE45DE8
	private readonly LoanManager <loanManager>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE45DF8 Offset: 0xE45DF8 VA: 0xE45DF8
	private short <bidsForManagedPlayersThisTurn>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE45E08 Offset: 0xE45E08 VA: 0xE45E08
	private readonly List<int> <transferBlackList>k__BackingField; // 0x28

	// Properties
	public List<TransferBid> transferBids { get; set; }
	public LoanManager loanManager { get; }
	public short bidsForManagedPlayersThisTurn { get; set; }
	public List<int> transferBlackList { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE5A754 Offset: 0xE5A754 VA: 0xE5A754
	// RVA: 0x17AD7A8 Offset: 0x17AD7A8 VA: 0x17AD7A8
	public List<TransferBid> get_transferBids() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A764 Offset: 0xE5A764 VA: 0xE5A764
	// RVA: 0x17AD7B0 Offset: 0x17AD7B0 VA: 0x17AD7B0
	public void set_transferBids(List<TransferBid> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A774 Offset: 0xE5A774 VA: 0xE5A774
	// RVA: 0x17AD7B8 Offset: 0x17AD7B8 VA: 0x17AD7B8
	public LoanManager get_loanManager() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A784 Offset: 0xE5A784 VA: 0xE5A784
	// RVA: 0x17AD7C0 Offset: 0x17AD7C0 VA: 0x17AD7C0
	public short get_bidsForManagedPlayersThisTurn() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A794 Offset: 0xE5A794 VA: 0xE5A794
	// RVA: 0x17AD7C8 Offset: 0x17AD7C8 VA: 0x17AD7C8
	public void set_bidsForManagedPlayersThisTurn(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A7A4 Offset: 0xE5A7A4 VA: 0xE5A7A4
	// RVA: 0x17AD7D0 Offset: 0x17AD7D0 VA: 0x17AD7D0
	public List<int> get_transferBlackList() { }

	// RVA: 0x17AD7D8 Offset: 0x17AD7D8 VA: 0x17AD7D8
	internal void MakeLoanBidsForClub(short clubId, List<short> partnerAssocs) { }

	// RVA: 0x17AD7F4 Offset: 0x17AD7F4 VA: 0x17AD7F4
	public short GetLoanPlayerParentClubID(int playerid) { }

	// RVA: 0x17AD810 Offset: 0x17AD810 VA: 0x17AD810
	public LoanBid UnprocessedLoanBid(int playerId, short clubIdFrom = -1) { }

	// RVA: 0x17AD830 Offset: 0x17AD830 VA: 0x17AD830
	public LoanBid GetLoanBid(int clubID, int playerID) { }

	// RVA: 0x17AD84C Offset: 0x17AD84C VA: 0x17AD84C
	public void Reset() { }

	// RVA: 0x17AD8A8 Offset: 0x17AD8A8 VA: 0x17AD8A8
	internal void process(bool isLastDay, eLastDayPhase lastDayPhase) { }

	// RVA: 0x17AE93C Offset: 0x17AE93C VA: 0x17AE93C
	internal void rejectAllBidsForPLayer(short clubToID, int playerID, int value) { }

	// RVA: 0x17AEAA0 Offset: 0x17AEAA0 VA: 0x17AEAA0
	public void DeleteExpiredBids() { }

	// RVA: 0x17AEBF8 Offset: 0x17AEBF8 VA: 0x17AEBF8
	public void removeAllBidsForPlayer(int playerId) { }

	// RVA: 0x17AEFB4 Offset: 0x17AEFB4 VA: 0x17AEFB4
	public int getUnprocessedBidCountFromClub(int clubId) { }

	// RVA: 0x17AF0CC Offset: 0x17AF0CC VA: 0x17AF0CC
	public int getWaitingBidCountFromClub(int clubId) { }

	// RVA: 0x17AF1E4 Offset: 0x17AF1E4 VA: 0x17AF1E4
	public int getWaitingContractsCountFromClub(int clubId) { }

	// RVA: 0x17AF324 Offset: 0x17AF324 VA: 0x17AF324
	public bool tryBidForPlayer(int playerId, short fromClubId) { }

	// RVA: 0x17AF520 Offset: 0x17AF520 VA: 0x17AF520
	public bool clubHasFailedBidForPlayer(int playerId, int clubId) { }

	// RVA: 0x17ABEB0 Offset: 0x17ABEB0 VA: 0x17ABEB0
	public bool placeTransferBid(short clubIdFrom, int playerId, float amount) { }

	// RVA: 0x17AF64C Offset: 0x17AF64C VA: 0x17AF64C
	public int getUnprocessedBidCountForPlayer(int playerid) { }

	// RVA: 0x17AF760 Offset: 0x17AF760 VA: 0x17AF760
	public List<TransferBid> getUnprocessedBidForPlayer(int playerid) { }

	// RVA: 0x17ABBDC Offset: 0x17ABBDC VA: 0x17ABBDC
	public bool canMakeBidForPlayer(int playerId) { }

	// RVA: 0x17AED44 Offset: 0x17AED44 VA: 0x17AED44
	public TransferBid UnprocessedBid(int playerId, short clubIdFrom = -1) { }

	// RVA: 0x17AEEA0 Offset: 0x17AEEA0 VA: 0x17AEEA0
	public bool HasUnprocessedBid(int playerId) { }

	// RVA: 0x17AF3F8 Offset: 0x17AF3F8 VA: 0x17AF3F8
	public bool HasUnprocessedBidFromClub(int playerId, short ClubId) { }

	// RVA: 0x17ABBF8 Offset: 0x17ABBF8 VA: 0x17ABBF8
	public bool clubsHaveHadRivalBids(int club1Id, int club2Id, int maxDays = 14) { }

	// RVA: 0x17AA3EC Offset: 0x17AA3EC VA: 0x17AA3EC
	public void removeUnprocessedTransferBids(int playerID, int clubID = 0) { }

	// RVA: 0x17AD8FC Offset: 0x17AD8FC VA: 0x17AD8FC
	public void processTransferBids(bool isLastDay = False, eLastDayPhase lastDayPhase = 0) { }

	// RVA: 0x17ADD78 Offset: 0x17ADD78 VA: 0x17ADD78
	public void processContractOffers() { }

	// RVA: 0x17AF960 Offset: 0x17AF960 VA: 0x17AF960
	public int getManagedClubUnprocessedBids() { }

	// RVA: 0x17AFAB8 Offset: 0x17AFAB8 VA: 0x17AFAB8
	public bool unprocessedBidsForPlayer(int playerId) { }

	// RVA: 0x17AFAD8 Offset: 0x17AFAD8 VA: 0x17AFAD8
	public eBidStatus bidStatusForPlayer(int playerId) { }

	// RVA: 0x17AFAFC Offset: 0x17AFAFC VA: 0x17AFAFC
	public bool hasImminentTransferBid(int playerID) { }

	// RVA: 0x17AE984 Offset: 0x17AE984 VA: 0x17AE984
	public TransferBid GetTransferBid(int clubID, int playerID) { }

	// RVA: 0x17AFC1C Offset: 0x17AFC1C VA: 0x17AFC1C
	public void rejectAllBidsForPLayer(int playerId, eBidStatus reason) { }

	// RVA: 0x17AECB4 Offset: 0x17AECB4 VA: 0x17AECB4
	public void removeBidFromClub(short clubId, int playerId) { }

	// RVA: 0x17AFC88 Offset: 0x17AFC88 VA: 0x17AFC88
	public void withdrawTransferBid(int playerID, int msgType) { }

	// RVA: 0x17AFE50 Offset: 0x17AFE50 VA: 0x17AFE50
	public void FindClubToBidForPlay(int playerId, List<short> clubsInterested, int MaxBids = 1) { }

	// RVA: 0x17B000C Offset: 0x17B000C VA: 0x17B000C
	public void .ctor() { }
}

// Namespace: 
