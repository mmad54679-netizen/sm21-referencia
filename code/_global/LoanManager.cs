// namespace: (global)
// kind: class
// source: dump.cs lines 503754-503852

public class LoanManager // TypeDefIndex: 9772
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE45B08 Offset: 0xE45B08 VA: 0xE45B08
	private List<LoanBid> <loanBids>k__BackingField; // 0x10

	// Properties
	public List<LoanBid> loanBids { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE5A254 Offset: 0xE5A254 VA: 0xE5A254
	// RVA: 0x153BA88 Offset: 0x153BA88 VA: 0x153BA88
	public List<LoanBid> get_loanBids() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A264 Offset: 0xE5A264 VA: 0xE5A264
	// RVA: 0x153BA90 Offset: 0x153BA90 VA: 0x153BA90
	public void set_loanBids(List<LoanBid> value) { }

	// RVA: 0x153BA98 Offset: 0x153BA98 VA: 0x153BA98
	public void bidForUnmanagedClubListedPlayers() { }

	// RVA: 0x153C250 Offset: 0x153C250 VA: 0x153C250
	public bool HasMadeLoanBid(int playerID, int clubID) { }

	// RVA: 0x153C31C Offset: 0x153C31C VA: 0x153C31C
	public int GetNumberActiveLoanInBids(int clubId) { }

	// RVA: 0x153C3E4 Offset: 0x153C3E4 VA: 0x153C3E4
	public int getWaitingLoanBidCountFromClub(int clubId) { }

	// RVA: 0x153C4A0 Offset: 0x153C4A0 VA: 0x153C4A0
	public LoanBid GetLoanBid(int clubID, int playerID) { }

	// RVA: 0x153C5BC Offset: 0x153C5BC VA: 0x153C5BC
	public void processLoanBids(bool isLastDay = False, eLastDayPhase lastDayPhase = 0) { }

	// RVA: 0x153CBE4 Offset: 0x153CBE4 VA: 0x153CBE4
	public void RejectAllLoanBidsForPlayer(int playerId) { }

	// RVA: 0x153CEF4 Offset: 0x153CEF4 VA: 0x153CEF4
	public bool unmanagedClubMakeLoanApproach(int playerId, short currentClubId, short approachingClubId) { }

	// RVA: 0x153BD7C Offset: 0x153BD7C VA: 0x153BD7C
	public bool placeLoanBid(short clubIdFrom, int playerId, int monthlyFee, short duration, ContractInfo contract) { }

	// RVA: 0x153D1B4 Offset: 0x153D1B4 VA: 0x153D1B4
	public void SetupPreGameLoans() { }

	// RVA: 0x153D5C8 Offset: 0x153D5C8 VA: 0x153D5C8
	public bool RecallPlayerFromLoan(int playerID) { }

	// RVA: 0x153D7C8 Offset: 0x153D7C8 VA: 0x153D7C8
	public int getPlayersLoanIndex(int playerID) { }

	// RVA: 0x153D950 Offset: 0x153D950 VA: 0x153D950
	public short GetLoanPlayerParentClubID(int playerid) { }

	// RVA: 0x153DA94 Offset: 0x153DA94 VA: 0x153DA94
	public bool TerminatePlayerLoan(int playerID) { }

	// RVA: 0x153D380 Offset: 0x153D380 VA: 0x153D380
	public void SetupLoanReturnTransfer(Transfer transfer) { }

	// RVA: 0x153DE88 Offset: 0x153DE88 VA: 0x153DE88
	public int getUnprocessedLoanBidCountForPlayer(int playerId) { }

	// RVA: 0x153CC3C Offset: 0x153CC3C VA: 0x153CC3C
	public LoanBid UnprocessedLoanBid(int playerId, int clubIdFrom = -1) { }

	// RVA: 0x153CD80 Offset: 0x153CD80 VA: 0x153CD80
	public void rejectLoanBid(LoanBid bid) { }

	// RVA: 0x153DFA0 Offset: 0x153DFA0 VA: 0x153DFA0
	public Dictionary<short, List<int>> GetAllPlayersOnLoanByClub() { }

	// RVA: 0x153E284 Offset: 0x153E284 VA: 0x153E284
	public void loanedOutForClubContractRenewals(PlayerContractHelper helper) { }

	// RVA: 0x153E688 Offset: 0x153E688 VA: 0x153E688
	public void acceptLoanBid(LoanBid bid) { }

	// RVA: 0x153CB38 Offset: 0x153CB38 VA: 0x153CB38
	public void withdrawLoanBid(int playerID, short clubFromID, int msgType) { }

	// RVA: 0x153E828 Offset: 0x153E828 VA: 0x153E828
	public void rejectLoanBidForPlayerFromClub(int clubId, int playerId) { }

	// RVA: 0x153E850 Offset: 0x153E850 VA: 0x153E850
	public void DeleteExpiredBids() { }

	// RVA: 0x153E9AC Offset: 0x153E9AC VA: 0x153E9AC
	public void MakeLoanBidsForClub(short clubId, List<short> partnerAssocs) { }

	// RVA: 0x153F12C Offset: 0x153F12C VA: 0x153F12C
	public void .ctor() { }
}

// Namespace: 
