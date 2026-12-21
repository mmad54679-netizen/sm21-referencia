// namespace: (global)
// kind: class
// source: dump.cs lines 482872-483393

public class ManagedClubProfile // TypeDefIndex: 9399
{
	// Fields
	public string CurrentSeasonID; // 0x10
	public short CurrentClubID; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE41000 Offset: 0xE41000 VA: 0xE41000
	private ClubConfidence <CurrentClubConfidence>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE41010 Offset: 0xE41010 VA: 0xE41010
	private Dictionary<short, CareerEntry> <CareerHistory>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE41020 Offset: 0xE41020 VA: 0xE41020
	private Dictionary<short, TrophyList> <ClubWonTrophies>k__BackingField; // 0x30
	public Dictionary<int, CustomFormation> CustomFormations; // 0x38
	public OverallObjective SeasonObjective; // 0x40
	public ClubObjectivesList ObjectivesList; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE41030 Offset: 0xE41030 VA: 0xE41030
	private int <RecordSigningAmount>k__BackingField; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xE41040 Offset: 0xE41040 VA: 0xE41040
	private int <RecordSigningPlayerID>k__BackingField; // 0x54
	[CompilerGeneratedAttribute] // RVA: 0xE41050 Offset: 0xE41050 VA: 0xE41050
	private int <RecordSigningReceivedAmount>k__BackingField; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xE41060 Offset: 0xE41060 VA: 0xE41060
	private int <RecordSigningReceivedPlayerID>k__BackingField; // 0x5C
	[CompilerGeneratedAttribute] // RVA: 0xE41070 Offset: 0xE41070 VA: 0xE41070
	private int <RecordAttendance>k__BackingField; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xE41080 Offset: 0xE41080 VA: 0xE41080
	private int <RecordAttendanceClubID>k__BackingField; // 0x64
	[CompilerGeneratedAttribute] // RVA: 0xE41090 Offset: 0xE41090 VA: 0xE41090
	private short <RecordWinOppClub>k__BackingField; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xE410A0 Offset: 0xE410A0 VA: 0xE410A0
	private int[] <RecordWinScore>k__BackingField; // 0x70
	[CompilerGeneratedAttribute] // RVA: 0xE410B0 Offset: 0xE410B0 VA: 0xE410B0
	private short <RecordLossOppClub>k__BackingField; // 0x78
	[CompilerGeneratedAttribute] // RVA: 0xE410C0 Offset: 0xE410C0 VA: 0xE410C0
	private int[] <RecordLossScore>k__BackingField; // 0x80
	[CompilerGeneratedAttribute] // RVA: 0xE410D0 Offset: 0xE410D0 VA: 0xE410D0
	private int <CurrentUnbeatenStreak>k__BackingField; // 0x88
	[CompilerGeneratedAttribute] // RVA: 0xE410E0 Offset: 0xE410E0 VA: 0xE410E0
	private int <HighestUnbeatenStreak>k__BackingField; // 0x8C
	[CompilerGeneratedAttribute] // RVA: 0xE410F0 Offset: 0xE410F0 VA: 0xE410F0
	private int <CurrentWinStreak>k__BackingField; // 0x90
	[CompilerGeneratedAttribute] // RVA: 0xE41100 Offset: 0xE41100 VA: 0xE41100
	private int <HighestWinStreak>k__BackingField; // 0x94
	[CompilerGeneratedAttribute] // RVA: 0xE41110 Offset: 0xE41110 VA: 0xE41110
	private short <GoalsScoredSeason>k__BackingField; // 0x98
	[CompilerGeneratedAttribute] // RVA: 0xE41120 Offset: 0xE41120 VA: 0xE41120
	private short <GoalsConcededSeason>k__BackingField; // 0x9A
	[CompilerGeneratedAttribute] // RVA: 0xE41130 Offset: 0xE41130 VA: 0xE41130
	private short <CleanSheetsSeason>k__BackingField; // 0x9C
	[CompilerGeneratedAttribute] // RVA: 0xE41140 Offset: 0xE41140 VA: 0xE41140
	private short <AverageAttendanceSeason>k__BackingField; // 0x9E
	[CompilerGeneratedAttribute] // RVA: 0xE41150 Offset: 0xE41150 VA: 0xE41150
	private short <HomeMatchesSeason>k__BackingField; // 0xA0

	// Properties
	public ClubConfidence CurrentClubConfidence { get; set; }
	public Dictionary<short, CareerEntry> CareerHistory { get; set; }
	public Dictionary<short, TrophyList> ClubWonTrophies { get; set; }
	public int RecordSigningAmount { get; set; }
	public int RecordSigningPlayerID { get; set; }
	public int RecordSigningReceivedAmount { get; set; }
	public int RecordSigningReceivedPlayerID { get; set; }
	public int RecordAttendance { get; set; }
	public int RecordAttendanceClubID { get; set; }
	public short RecordWinOppClub { get; set; }
	public int[] RecordWinScore { get; set; }
	public short RecordLossOppClub { get; set; }
	public int[] RecordLossScore { get; set; }
	public int CurrentUnbeatenStreak { get; set; }
	public int HighestUnbeatenStreak { get; set; }
	public int CurrentWinStreak { get; set; }
	public int HighestWinStreak { get; set; }
	public short GoalsScoredSeason { get; set; }
	public short GoalsConcededSeason { get; set; }
	public short CleanSheetsSeason { get; set; }
	public short AverageAttendanceSeason { get; set; }
	public short HomeMatchesSeason { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE5269C Offset: 0xE5269C VA: 0xE5269C
	// RVA: 0x137455C Offset: 0x137455C VA: 0x137455C
	public ClubConfidence get_CurrentClubConfidence() { }

	[CompilerGeneratedAttribute] // RVA: 0xE526AC Offset: 0xE526AC VA: 0xE526AC
	// RVA: 0x1374564 Offset: 0x1374564 VA: 0x1374564
	public void set_CurrentClubConfidence(ClubConfidence value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE526BC Offset: 0xE526BC VA: 0xE526BC
	// RVA: 0x137456C Offset: 0x137456C VA: 0x137456C
	public Dictionary<short, CareerEntry> get_CareerHistory() { }

	[CompilerGeneratedAttribute] // RVA: 0xE526CC Offset: 0xE526CC VA: 0xE526CC
	// RVA: 0x1374574 Offset: 0x1374574 VA: 0x1374574
	public void set_CareerHistory(Dictionary<short, CareerEntry> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE526DC Offset: 0xE526DC VA: 0xE526DC
	// RVA: 0x137457C Offset: 0x137457C VA: 0x137457C
	public Dictionary<short, TrophyList> get_ClubWonTrophies() { }

	[CompilerGeneratedAttribute] // RVA: 0xE526EC Offset: 0xE526EC VA: 0xE526EC
	// RVA: 0x1374584 Offset: 0x1374584 VA: 0x1374584
	public void set_ClubWonTrophies(Dictionary<short, TrophyList> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE526FC Offset: 0xE526FC VA: 0xE526FC
	// RVA: 0x137458C Offset: 0x137458C VA: 0x137458C
	public int get_RecordSigningAmount() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5270C Offset: 0xE5270C VA: 0xE5270C
	// RVA: 0x1374594 Offset: 0x1374594 VA: 0x1374594
	public void set_RecordSigningAmount(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5271C Offset: 0xE5271C VA: 0xE5271C
	// RVA: 0x137459C Offset: 0x137459C VA: 0x137459C
	public int get_RecordSigningPlayerID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5272C Offset: 0xE5272C VA: 0xE5272C
	// RVA: 0x13745A4 Offset: 0x13745A4 VA: 0x13745A4
	public void set_RecordSigningPlayerID(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5273C Offset: 0xE5273C VA: 0xE5273C
	// RVA: 0x13745AC Offset: 0x13745AC VA: 0x13745AC
	public int get_RecordSigningReceivedAmount() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5274C Offset: 0xE5274C VA: 0xE5274C
	// RVA: 0x13745B4 Offset: 0x13745B4 VA: 0x13745B4
	public void set_RecordSigningReceivedAmount(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5275C Offset: 0xE5275C VA: 0xE5275C
	// RVA: 0x13745BC Offset: 0x13745BC VA: 0x13745BC
	public int get_RecordSigningReceivedPlayerID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5276C Offset: 0xE5276C VA: 0xE5276C
	// RVA: 0x13745C4 Offset: 0x13745C4 VA: 0x13745C4
	public void set_RecordSigningReceivedPlayerID(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5277C Offset: 0xE5277C VA: 0xE5277C
	// RVA: 0x13745CC Offset: 0x13745CC VA: 0x13745CC
	public int get_RecordAttendance() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5278C Offset: 0xE5278C VA: 0xE5278C
	// RVA: 0x13745D4 Offset: 0x13745D4 VA: 0x13745D4
	public void set_RecordAttendance(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5279C Offset: 0xE5279C VA: 0xE5279C
	// RVA: 0x13745DC Offset: 0x13745DC VA: 0x13745DC
	public int get_RecordAttendanceClubID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE527AC Offset: 0xE527AC VA: 0xE527AC
	// RVA: 0x13745E4 Offset: 0x13745E4 VA: 0x13745E4
	public void set_RecordAttendanceClubID(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE527BC Offset: 0xE527BC VA: 0xE527BC
	// RVA: 0x13745EC Offset: 0x13745EC VA: 0x13745EC
	public short get_RecordWinOppClub() { }

	[CompilerGeneratedAttribute] // RVA: 0xE527CC Offset: 0xE527CC VA: 0xE527CC
	// RVA: 0x13745F4 Offset: 0x13745F4 VA: 0x13745F4
	public void set_RecordWinOppClub(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE527DC Offset: 0xE527DC VA: 0xE527DC
	// RVA: 0x13745FC Offset: 0x13745FC VA: 0x13745FC
	public int[] get_RecordWinScore() { }

	[CompilerGeneratedAttribute] // RVA: 0xE527EC Offset: 0xE527EC VA: 0xE527EC
	// RVA: 0x1374604 Offset: 0x1374604 VA: 0x1374604
	public void set_RecordWinScore(int[] value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE527FC Offset: 0xE527FC VA: 0xE527FC
	// RVA: 0x137460C Offset: 0x137460C VA: 0x137460C
	public short get_RecordLossOppClub() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5280C Offset: 0xE5280C VA: 0xE5280C
	// RVA: 0x1374614 Offset: 0x1374614 VA: 0x1374614
	public void set_RecordLossOppClub(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5281C Offset: 0xE5281C VA: 0xE5281C
	// RVA: 0x137461C Offset: 0x137461C VA: 0x137461C
	public int[] get_RecordLossScore() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5282C Offset: 0xE5282C VA: 0xE5282C
	// RVA: 0x1374624 Offset: 0x1374624 VA: 0x1374624
	public void set_RecordLossScore(int[] value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5283C Offset: 0xE5283C VA: 0xE5283C
	// RVA: 0x137462C Offset: 0x137462C VA: 0x137462C
	public int get_CurrentUnbeatenStreak() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5284C Offset: 0xE5284C VA: 0xE5284C
	// RVA: 0x1374634 Offset: 0x1374634 VA: 0x1374634
	public void set_CurrentUnbeatenStreak(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5285C Offset: 0xE5285C VA: 0xE5285C
	// RVA: 0x137463C Offset: 0x137463C VA: 0x137463C
	public int get_HighestUnbeatenStreak() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5286C Offset: 0xE5286C VA: 0xE5286C
	// RVA: 0x1374644 Offset: 0x1374644 VA: 0x1374644
	public void set_HighestUnbeatenStreak(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5287C Offset: 0xE5287C VA: 0xE5287C
	// RVA: 0x137464C Offset: 0x137464C VA: 0x137464C
	public int get_CurrentWinStreak() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5288C Offset: 0xE5288C VA: 0xE5288C
	// RVA: 0x1374654 Offset: 0x1374654 VA: 0x1374654
	public void set_CurrentWinStreak(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5289C Offset: 0xE5289C VA: 0xE5289C
	// RVA: 0x137465C Offset: 0x137465C VA: 0x137465C
	public int get_HighestWinStreak() { }

	[CompilerGeneratedAttribute] // RVA: 0xE528AC Offset: 0xE528AC VA: 0xE528AC
	// RVA: 0x1374664 Offset: 0x1374664 VA: 0x1374664
	public void set_HighestWinStreak(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE528BC Offset: 0xE528BC VA: 0xE528BC
	// RVA: 0x137466C Offset: 0x137466C VA: 0x137466C
	public short get_GoalsScoredSeason() { }

	[CompilerGeneratedAttribute] // RVA: 0xE528CC Offset: 0xE528CC VA: 0xE528CC
	// RVA: 0x1374674 Offset: 0x1374674 VA: 0x1374674
	public void set_GoalsScoredSeason(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE528DC Offset: 0xE528DC VA: 0xE528DC
	// RVA: 0x137467C Offset: 0x137467C VA: 0x137467C
	public short get_GoalsConcededSeason() { }

	[CompilerGeneratedAttribute] // RVA: 0xE528EC Offset: 0xE528EC VA: 0xE528EC
	// RVA: 0x1374684 Offset: 0x1374684 VA: 0x1374684
	public void set_GoalsConcededSeason(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE528FC Offset: 0xE528FC VA: 0xE528FC
	// RVA: 0x137468C Offset: 0x137468C VA: 0x137468C
	public short get_CleanSheetsSeason() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5290C Offset: 0xE5290C VA: 0xE5290C
	// RVA: 0x1374694 Offset: 0x1374694 VA: 0x1374694
	public void set_CleanSheetsSeason(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5291C Offset: 0xE5291C VA: 0xE5291C
	// RVA: 0x137469C Offset: 0x137469C VA: 0x137469C
	public short get_AverageAttendanceSeason() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5292C Offset: 0xE5292C VA: 0xE5292C
	// RVA: 0x13746A4 Offset: 0x13746A4 VA: 0x13746A4
	public void set_AverageAttendanceSeason(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5293C Offset: 0xE5293C VA: 0xE5293C
	// RVA: 0x13746AC Offset: 0x13746AC VA: 0x13746AC
	public short get_HomeMatchesSeason() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5294C Offset: 0xE5294C VA: 0xE5294C
	// RVA: 0x13746B4 Offset: 0x13746B4 VA: 0x13746B4
	public void set_HomeMatchesSeason(short value) { }

	// RVA: 0x13746BC Offset: 0x13746BC VA: 0x13746BC
	public void .ctor() { }

	// RVA: 0x13747E4 Offset: 0x13747E4 VA: 0x13747E4
	public void .ctor(string seasonID, short clubID) { }

	// RVA: 0x1374AF4 Offset: 0x1374AF4 VA: 0x1374AF4
	public void SetNewClubID(short clubID) { }

	// RVA: 0x1374AFC Offset: 0x1374AFC VA: 0x1374AFC
	public void SetNewSeasonID(string seasonID) { }

	// RVA: 0x1374B04 Offset: 0x1374B04 VA: 0x1374B04
	public void SetBoardConfidenceDate(DateTime date) { }

	// RVA: 0x1374B40 Offset: 0x1374B40 VA: 0x1374B40
	public void TakeJobOffer(short newClubID) { }

	// RVA: 0x1374E00 Offset: 0x1374E00 VA: 0x1374E00
	public void InitNewSeason() { }

	// RVA: 0x1374D84 Offset: 0x1374D84 VA: 0x1374D84
	private void ResetRecords() { }

	// RVA: 0x1374FF4 Offset: 0x1374FF4 VA: 0x1374FF4
	private void ResetSeasonRecords() { }

	// RVA: 0x1374A1C Offset: 0x1374A1C VA: 0x1374A1C
	public void AddNewCareerEntry() { }

	// RVA: 0x1374EF4 Offset: 0x1374EF4 VA: 0x1374EF4
	public void AddNewSeasonHistory(string nextSeasonID) { }

	// RVA: 0x1375408 Offset: 0x1375408 VA: 0x1375408
	public void AddLeagueTrophy(int leagueID) { }

	// RVA: 0x137590C Offset: 0x137590C VA: 0x137590C
	public void AddCupTrophy(CupData cupData) { }

	// RVA: 0x1375A5C Offset: 0x1375A5C VA: 0x1375A5C
	public void AddContinentalTrophy(int compID) { }

	// RVA: 0x1375620 Offset: 0x1375620 VA: 0x1375620
	private void AddOrUpdateTrophy(Trophy trophy) { }

	// RVA: 0x1375BA8 Offset: 0x1375BA8 VA: 0x1375BA8
	public int GetClubSeasonTrophyCount(short clubID, string seasonID) { }

	// RVA: 0x1375CD8 Offset: 0x1375CD8 VA: 0x1375CD8
	public int GetTotalTrophiesEarned(short clubID) { }

	// RVA: 0x1375E28 Offset: 0x1375E28 VA: 0x1375E28
	public int GetTimesTrophyWonByClub(short clubID, string trophyID) { }

	// RVA: 0x1375FB4 Offset: 0x1375FB4 VA: 0x1375FB4
	public string GetYearsTrophyWonByClub(short clubID, string trophyID) { }

	// RVA: 0x1376130 Offset: 0x1376130 VA: 0x1376130
	public int GetAmountOfClubsManaged() { }

	// RVA: 0x1376188 Offset: 0x1376188 VA: 0x1376188
	public bool ManagedInMultipleCountries() { }

	// RVA: 0x137634C Offset: 0x137634C VA: 0x137634C
	public CareerEntry GetCurrentCareerEntry() { }

	// RVA: 0x13763A8 Offset: 0x13763A8 VA: 0x13763A8
	public SeasonHistory GetCurrentSeasonHistory() { }

	// RVA: 0x1376424 Offset: 0x1376424 VA: 0x1376424
	public List<SeasonHistory> GetAllCurrentClubSeasonHistory() { }

	// RVA: 0x13764AC Offset: 0x13764AC VA: 0x13764AC
	public List<CareerEntry> GetAllCareerHistory() { }

	// RVA: 0x1376514 Offset: 0x1376514 VA: 0x1376514
	public byte GetGamesPlayedCurrentClub() { }

	// RVA: 0x1376630 Offset: 0x1376630 VA: 0x1376630
	public byte GetGamesPlayedSeason(string seasonID) { }

	// RVA: 0x13767D0 Offset: 0x13767D0 VA: 0x13767D0
	public byte GetGamesWonSeason(string seasonID) { }

	// RVA: 0x1376970 Offset: 0x1376970 VA: 0x1376970
	public void SetRecordSigning(int amount, int playerID) { }

	// RVA: 0x1376978 Offset: 0x1376978 VA: 0x1376978
	public int GetRecordSigningAmount() { }

	// RVA: 0x1376980 Offset: 0x1376980 VA: 0x1376980
	public int GetRecordSigningPlayerID() { }

	// RVA: 0x1376988 Offset: 0x1376988 VA: 0x1376988
	public void SetRecordSigningReceived(int amount, int playerID) { }

	// RVA: 0x1376990 Offset: 0x1376990 VA: 0x1376990
	public int GetRecordSigningReceivedAmount() { }

	// RVA: 0x1376998 Offset: 0x1376998 VA: 0x1376998
	public int GetRecordSigningReceivedPlayerID() { }

	// RVA: 0x13769A0 Offset: 0x13769A0 VA: 0x13769A0
	public void SetRecordAttendance(int attendance, int clubID) { }

	// RVA: 0x13769A8 Offset: 0x13769A8 VA: 0x13769A8
	public int GetRecordAttendance() { }

	// RVA: 0x13769B0 Offset: 0x13769B0 VA: 0x13769B0
	public int GetRecordAttendanceClubID() { }

	// RVA: 0x13769B8 Offset: 0x13769B8 VA: 0x13769B8
	public void IncreaseHomeMatches() { }

	// RVA: 0x13769C8 Offset: 0x13769C8 VA: 0x13769C8
	public short GetHomeMatches() { }

	// RVA: 0x13769D0 Offset: 0x13769D0 VA: 0x13769D0
	public void SetRecordWin(int[] score, short oppClub) { }

	// RVA: 0x13769DC Offset: 0x13769DC VA: 0x13769DC
	public int[] GetRecordWinScore() { }

	// RVA: 0x13769E4 Offset: 0x13769E4 VA: 0x13769E4
	public short GetRecordWinOppClub() { }

	// RVA: 0x13769EC Offset: 0x13769EC VA: 0x13769EC
	public void SetRecordLoss(int[] score, short oppClub) { }

	// RVA: 0x13769F8 Offset: 0x13769F8 VA: 0x13769F8
	public int[] GetRecordLossScore() { }

	// RVA: 0x1376A00 Offset: 0x1376A00 VA: 0x1376A00
	public short GetRecordLossOppClub() { }

	// RVA: 0x1376A08 Offset: 0x1376A08 VA: 0x1376A08
	public void ResetUnbeatenStreak() { }

	// RVA: 0x1376A10 Offset: 0x1376A10 VA: 0x1376A10
	public void IncreaseUnbeatenStreak() { }

	// RVA: 0x1376A20 Offset: 0x1376A20 VA: 0x1376A20
	public int GetCurrentUnbeatenStreak() { }

	// RVA: 0x1376A28 Offset: 0x1376A28 VA: 0x1376A28
	public void SetHighestUnbeatenStreak(int streak) { }

	// RVA: 0x1376A30 Offset: 0x1376A30 VA: 0x1376A30
	public int GetHighestUnbeatenStreak() { }

	// RVA: 0x1376A38 Offset: 0x1376A38 VA: 0x1376A38
	public void ResetCurrentWinStreak() { }

	// RVA: 0x1376A40 Offset: 0x1376A40 VA: 0x1376A40
	public void IncreaseCurrentWinStreak() { }

	// RVA: 0x1376A50 Offset: 0x1376A50 VA: 0x1376A50
	public int GetCurrentWinStreak() { }

	// RVA: 0x1376A58 Offset: 0x1376A58 VA: 0x1376A58
	public void SetHighestWinStreak(int winStreak) { }

	// RVA: 0x1376A60 Offset: 0x1376A60 VA: 0x1376A60
	public int GetHighestWinStreak() { }

	// RVA: 0x1376A68 Offset: 0x1376A68 VA: 0x1376A68
	public byte GetCurrentClubWins() { }

	// RVA: 0x1376B84 Offset: 0x1376B84 VA: 0x1376B84
	public int GetCurrentLeaguePoints() { }

	// RVA: 0x1376C1C Offset: 0x1376C1C VA: 0x1376C1C
	public short GetGoalsScored() { }

	// RVA: 0x1376C24 Offset: 0x1376C24 VA: 0x1376C24
	public void SetGoalsScored(short goals) { }

	// RVA: 0x1376C34 Offset: 0x1376C34 VA: 0x1376C34
	public short GetGoalsConceded() { }

	// RVA: 0x1376C3C Offset: 0x1376C3C VA: 0x1376C3C
	public void SetGoalsConceded(short goals) { }

	// RVA: 0x1376C4C Offset: 0x1376C4C VA: 0x1376C4C
	public short GetCleanSheets() { }

	// RVA: 0x1376C54 Offset: 0x1376C54 VA: 0x1376C54
	public void IncreaseCleanSheets() { }

	// RVA: 0x1376C64 Offset: 0x1376C64 VA: 0x1376C64
	public void AddAttendance(short attendance) { }

	// RVA: 0x1376C74 Offset: 0x1376C74 VA: 0x1376C74
	public int GetAverageAttendance() { }

	// RVA: 0x1376C8C Offset: 0x1376C8C VA: 0x1376C8C
	public byte GetCurrentClubLoses() { }

	// RVA: 0x1376DA8 Offset: 0x1376DA8 VA: 0x1376DA8
	public byte GetCurrentClubDraws() { }

	// RVA: 0x1376EC4 Offset: 0x1376EC4 VA: 0x1376EC4
	internal void PostMatch(Matchday.MatchResult result, short userClubID, short oppClubID, bool canLevelUp = False) { }

	// RVA: 0x1377988 Offset: 0x1377988 VA: 0x1377988
	private void SetPostMatchRecords() { }

	// RVA: 0x13779AC Offset: 0x13779AC VA: 0x13779AC
	private void SetSeasonResult() { }

	// RVA: 0x1377BCC Offset: 0x1377BCC VA: 0x1377BCC
	public void SaveCustomFormation(int formationID) { }

	// RVA: 0x1378154 Offset: 0x1378154 VA: 0x1378154
	public void UpdateContiProgress(ContinentalComp comp) { }

	// RVA: 0x1378644 Offset: 0x1378644 VA: 0x1378644
	public void UpdateCurrentObjectiveProgress() { }

	// RVA: 0x1375000 Offset: 0x1375000 VA: 0x1375000
	public void ResetObjectives() { }

	// RVA: 0x13786F4 Offset: 0x13786F4 VA: 0x13786F4
	public void CheckAllObjectives() { }

	// RVA: 0x1378798 Offset: 0x1378798 VA: 0x1378798
	public void CheckFinancialSeasonEndObjectives() { }

	// RVA: 0x13788C8 Offset: 0x13788C8 VA: 0x13788C8
	public bool HasLongTermCompObjective() { }

	// RVA: 0x13789C4 Offset: 0x13789C4 VA: 0x13789C4
	public bool HasLongTermFinanceObjective() { }

	// RVA: 0x1378AC0 Offset: 0x1378AC0 VA: 0x1378AC0
	public bool HasLongTermGrowthObjective() { }

	// RVA: 0x1378BBC Offset: 0x1378BBC VA: 0x1378BBC
	public bool ClubHasObjective(ClubObjectiveSubType subType) { }

	// RVA: 0x13787D0 Offset: 0x13787D0 VA: 0x13787D0
	public void CheckObjectiveProgress(ClubObjectiveSubType subtype) { }

	// RVA: 0x1378CB8 Offset: 0x1378CB8 VA: 0x1378CB8
	public void CheckSignPlayersObjective(ClubObjectiveSubType subType) { }

	// RVA: 0x1378DFC Offset: 0x1378DFC VA: 0x1378DFC
	public void CheckPlayerRatingObjective(ClubObjectiveSubType subType, int increase) { }

	// RVA: 0x1378F44 Offset: 0x1378F44 VA: 0x1378F44
	public void CheckClubZoneObjectives() { }

	// RVA: 0x1378F7C Offset: 0x1378F7C VA: 0x1378F7C
	public void CheckFacilityObjectives(ClubObjectiveSubType subType) { }

	// RVA: 0x13790C0 Offset: 0x13790C0 VA: 0x13790C0
	public int GetBoardConfidence() { }

	// RVA: 0x13790DC Offset: 0x13790DC VA: 0x13790DC
	public int GetFanConfidence() { }

	// RVA: 0x13790F8 Offset: 0x13790F8 VA: 0x13790F8
	public double GetManagerRating() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE39E88 Offset: 0xE39E88 VA: 0xE39E88
