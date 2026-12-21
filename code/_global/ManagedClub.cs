// namespace: (global)
// kind: class
// source: dump.cs lines 474438-474603

public class ManagedClub // TypeDefIndex: 9238
{
	// Fields
	private const int PROFIT_TAX_RATE = 10;
	private const double INCOME_TAX_CAP = 1500000;
	private const int INCOME_TAX_RATE = 10;
	public short ClubID; // 0x10
	public short AssociationID; // 0x12
	public double StartBalance; // 0x18
	public double Balance; // 0x20
	public Dictionary<int, double> BalanceLog; // 0x28
	public double WageBudget; // 0x30
	public double TransferBudget; // 0x38
	public List<BalanceSheet> BalanceSheet; // 0x40
	public int CurrentBalanceSheet; // 0x48
	public int TicketPrice; // 0x4C
	public int TvMoney; // 0x50
	public int SponsorMoney; // 0x54
	public int Attendance; // 0x58
	public int StartWages; // 0x5C
	public float StartRating; // 0x60
	public float StartPotential; // 0x64
	public byte expectedLeaguePos; // 0x68
	public byte expectedCupFinal; // 0x69
	public LeagueEconomy LeagueEconomy; // 0x70
	public List<Sponsor> AvailableSponsors; // 0x78
	public Sponsor CurrentSponsor; // 0x80
	public DateTime DateSponsorTaken; // 0x88
	public DateTime NextSponsorPayment; // 0x90
	public Dictionary<int, int> ContinentalCupPrizeMoney; // 0x98
	public Dictionary<int, int> DomesticCupPrizeMoney; // 0xA0
	public bool sacked; // 0xA8
	public bool ScoutKeepersWarned; // 0xA9
	public bool ScoutDefendersWarned; // 0xAA
	public bool ScoutMidfieldersWarned; // 0xAB
	public bool ScoutForwardsWarned; // 0xAC
	public int LatestCupRoundDrawn; // 0xB0
	public DateTime LatestFirstFixtureDate; // 0xB8
	public DateTime LatestSeasonStartDate; // 0xC0
	public DateTime LatestFixturePlayedDate; // 0xC8
	public cTactics currentTactics; // 0xD0
	public Dictionary<int, PlayerStatusInfo> PlayerStatus; // 0xD8
	public int TacticsSquadView; // 0xE0
	public Dictionary<int, int> TrainingSession; // 0xE8
	public Dictionary<int, PlayerShortlist> PlayerShortlist; // 0xF0
	public int MatchdayType; // 0xF8
	public bool AssociationUpToDate; // 0xFC
	public int FacilityScore; // 0x100
	public int MessageCounter; // 0x104
	public List<Message> messages; // 0x108
	public List<Message> newsMessages; // 0x110
	public int SponsorSeasonID; // 0x118

	// Methods

	// RVA: 0x136FEA4 Offset: 0x136FEA4 VA: 0x136FEA4
	public static void Init(ManagedClub managedClub, short clubID, PlayerSquad playerSquad, Team tm, bool takeover = False) { }

	// RVA: 0x1370E2C Offset: 0x1370E2C VA: 0x1370E2C
	public static void NewSeason(ManagedClub managedClub) { }

	// RVA: 0x1370AF8 Offset: 0x1370AF8 VA: 0x1370AF8
	private static byte AssignValidFormation(byte formationID) { }

	// RVA: 0x1371654 Offset: 0x1371654 VA: 0x1371654
	internal void WeeklyBalanceSheetUpdate() { }

	// RVA: 0x1371C90 Offset: 0x1371C90 VA: 0x1371C90
	internal void UpdateContCupBalanceSheet(int prizeMoney, int compid) { }

	// RVA: 0x1371D64 Offset: 0x1371D64 VA: 0x1371D64
	internal void UpdateDomCupBalanceSheet(int prizeMoney, int compid) { }

	// RVA: 0x1371B9C Offset: 0x1371B9C VA: 0x1371B9C
	internal void CheckSponsorContract() { }

	// RVA: 0x1371E38 Offset: 0x1371E38 VA: 0x1371E38
	internal bool ShouldPaySponsorMoney() { }

	// RVA: 0x1371F00 Offset: 0x1371F00 VA: 0x1371F00
	public void PaySponsorMoney() { }

	// RVA: 0x13721B4 Offset: 0x13721B4 VA: 0x13721B4
	public int GetAnnualSponsorMoney() { }

	// RVA: 0x13721D0 Offset: 0x13721D0 VA: 0x13721D0
	public int GetMonthlySponsorMoney() { }

	// RVA: 0x137220C Offset: 0x137220C VA: 0x137220C
	public int GetWeeklySponsorMoney() { }

	// RVA: 0x1372248 Offset: 0x1372248 VA: 0x1372248
	private BalanceSheet currentBalanceSheet() { }

	// RVA: 0x13722D8 Offset: 0x13722D8 VA: 0x13722D8
	public void PayPlayerSigninFee(int signingFee) { }

	// RVA: 0x1372320 Offset: 0x1372320 VA: 0x1372320
	public void PayPlayerTransferFee(int Fee) { }

	// RVA: 0x1372358 Offset: 0x1372358 VA: 0x1372358
	public void ReceivedPlayerTransferFee(int amount, int signingFee) { }

	// RVA: 0x13723DC Offset: 0x13723DC VA: 0x13723DC
	public void UpdateBalanceLog() { }

	// RVA: 0x13725A0 Offset: 0x13725A0 VA: 0x13725A0
	public List<double> GetMonthlyIncomeForSeason() { }

	// RVA: 0x137293C Offset: 0x137293C VA: 0x137293C
	public List<double> GetMonthlyOutgoingsForSeason() { }

	// RVA: 0x1372C98 Offset: 0x1372C98 VA: 0x1372C98
	public void AddTransferInAmount(int amount) { }

	// RVA: 0x1372D34 Offset: 0x1372D34 VA: 0x1372D34
	public void DeductSigningFeeAmount(int amount) { }

	// RVA: 0x1372DD0 Offset: 0x1372DD0 VA: 0x1372DD0
	public void SoldPlayer(int playerId, int amount) { }

	// RVA: 0x1372EA8 Offset: 0x1372EA8 VA: 0x1372EA8
	public void BoughtPlayer(int playerId, int amount, int signingFee) { }

	// RVA: 0x1372F98 Offset: 0x1372F98 VA: 0x1372F98
	public static void AddPlayer(int playerID, bool isTransfer) { }

	// RVA: 0x1373108 Offset: 0x1373108 VA: 0x1373108
	public void CheckPositionWarningFlags(int pos) { }

	// RVA: 0x1371B0C Offset: 0x1371B0C VA: 0x1371B0C
	internal void UpdateRevenueAmounts() { }

	// RVA: 0x1373158 Offset: 0x1373158 VA: 0x1373158
	public void ScoutsWarned(int playerId, bool warn) { }

	// RVA: 0x1373214 Offset: 0x1373214 VA: 0x1373214
	public void SwapDepartingPlayerFromLineup(int playerID, bool createMsg = True, int GK = 0) { }

	// RVA: 0x1370B58 Offset: 0x1370B58 VA: 0x1370B58
	public static bool CreatePlayerContractWarnings() { }

	// RVA: 0x137342C Offset: 0x137342C VA: 0x137342C
	public static List<int> GetUnderPerformingPlayer() { }

	// RVA: 0x13736D4 Offset: 0x13736D4 VA: 0x13736D4
	public static int GetKeyPlayer() { }

	// RVA: 0x13737F8 Offset: 0x13737F8 VA: 0x13737F8
	public static void SendPlayerRetirementWarningMessages() { }

	// RVA: 0x1373AB8 Offset: 0x1373AB8 VA: 0x1373AB8
	public static List<int> GetRandomBasedOnLowMorale() { }

	// RVA: 0x1373D68 Offset: 0x1373D68 VA: 0x1373D68
	public static List<int> GetRandomBasedOnHighMorale() { }

	// RVA: 0x1374018 Offset: 0x1374018 VA: 0x1374018
	private static void respawnPlayer(int playerId) { }

	// RVA: 0x1374198 Offset: 0x1374198 VA: 0x1374198
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE39C58 Offset: 0xE39C58 VA: 0xE39C58
