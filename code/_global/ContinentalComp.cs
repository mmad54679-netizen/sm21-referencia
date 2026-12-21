// namespace: (global)
// kind: class
// source: dump.cs lines 475286-475513

public class ContinentalComp // TypeDefIndex: 9256
{
	// Fields
	private const int HostCountryID = 186;
	private const int WeekNumToScheduleSemiForEurope = 18;
	private const int WeekNumToScheduleSemiForAmericas = 44;
	private const int WeekNumToScheduleSemiForAsia = 36;
	private const int DaysBetweenClubWorldCupSemiAndFinal = 2;
	private static List<short> topEuropeTeams; // 0x0
	private static List<short> topAsianTeams; // 0x8
	private static List<short> topSouthAmericanTeams; // 0x10
	private static List<short> topNorthAmericanTeams; // 0x18
	private static bool topTeamsInitialised; // 0x20
	public ContinentalCompStatus Status; // 0x10
	public int CurrentCupTurnID; // 0x14
	public string SeasonID; // 0x18
	public int competitionid; // 0x20
	public string name; // 0x28
	public List<int> continents; // 0x30
	public int numclubs; // 0x38
	public List<short> clubs; // 0x40
	public List<int> stadiums; // 0x48
	public int startmonth; // 0x50
	public List<ContinentalCompAssocInfo> associations; // 0x58
	public List<CupGroup> groups; // 0x60
	public int numgroups; // 0x68
	public Cup cup; // 0x70
	public Cup qualifiers; // 0x78
	public List<short> playoffAutoQualifyClubs; // 0x80
	public Dictionary<int, int> matchban; // 0x88
	public ContinentalWinnersQualifyStatus WinnerQualifyStatus; // 0x90
	public int CurrentQualiferTurnID; // 0x94
	public Dictionary<short, short> Honours; // 0x98
	public List<ContinentalRound> qualifiersConfig; // 0xA0
	public List<ContinentalRound> groupStageConfig; // 0xA8
	public List<ContinentalRound> knockoutConfig; // 0xB0
	public string LogoFilename; // 0xB8

	// Methods

	// RVA: 0x120260C Offset: 0x120260C VA: 0x120260C
	private void CreateClubWorldCup(string seasonId) { }

	// RVA: 0x1203200 Offset: 0x1203200 VA: 0x1203200
	private static void PostWorldSemiStage(ContinentalComp comp, Fixture fixture) { }

	// RVA: 0x1203118 Offset: 0x1203118 VA: 0x1203118
	private DateTime GetSemiFinalDateForClubWorldCup() { }

	// RVA: 0x1202E44 Offset: 0x1202E44 VA: 0x1202E44
	private short GetWinnerFromSeason(ContinentalCompetitionID competition, string seasonID) { }

	// RVA: 0x1203544 Offset: 0x1203544 VA: 0x1203544
	private static void LoadTopFutureClubs() { }

	// RVA: 0x12038E0 Offset: 0x12038E0 VA: 0x12038E0
	public static bool IsClubLikelyInvolvedInClubWorldCup(short clubId) { }

	// RVA: 0x1203A8C Offset: 0x1203A8C VA: 0x1203A8C
	public void LoadNamePack(string nameString, string logoFileUrl) { }

	// RVA: 0x1203A98 Offset: 0x1203A98 VA: 0x1203A98
	public void LoadCupHonors(List<short> honours, int competitionID) { }

	// RVA: 0x1203C98 Offset: 0x1203C98 VA: 0x1203C98
	public void Reset() { }

	// RVA: 0x1203D70 Offset: 0x1203D70 VA: 0x1203D70
	public List<int> BuildAllPlayersList() { }

	// RVA: 0x1203FF8 Offset: 0x1203FF8 VA: 0x1203FF8
	public void CreateCompetition(string seasonid) { }

	// RVA: 0x1206110 Offset: 0x1206110 VA: 0x1206110
	public void ReadContinentalStructure() { }

	// RVA: 0x1206490 Offset: 0x1206490 VA: 0x1206490
	public static void CreateGroups(ContinentalComp comp, string seasonid, int previousWinnerID) { }

	// RVA: 0x1204C88 Offset: 0x1204C88 VA: 0x1204C88
	public void CreateEuropaLeagueQualifiers(string seasonid) { }

	// RVA: 0x12040B8 Offset: 0x12040B8 VA: 0x12040B8
	public void CreateChampionsLeagueQualifiers(string seasonid) { }

	// RVA: 0x12057E8 Offset: 0x12057E8 VA: 0x12057E8
	public void CreateCopaLibGroupStage(string seasonid) { }

	// RVA: 0x12059CC Offset: 0x12059CC VA: 0x12059CC
	public void CreateCopaSubAmericaStage(string seasonid) { }

	// RVA: 0x1206008 Offset: 0x1206008 VA: 0x1206008
	public void CreateNorthAmericanChampionshipGroupStages(string seasonid) { }

	// RVA: 0x12058C4 Offset: 0x12058C4 VA: 0x12058C4
	public void CreateAsianChampionshipGroupStages(string seasonid) { }

	// RVA: 0x1205A6C Offset: 0x1205A6C VA: 0x1205A6C
	private void CreateEuropeanSuperCup(string seasonId) { }

	// RVA: 0x12091C4 Offset: 0x12091C4 VA: 0x12091C4
	private short GetClubFromLeaguePosition(int countryID, int position) { }

	// RVA: 0x1208694 Offset: 0x1208694 VA: 0x1208694
	private short GetNextBestLeagueClub(int countryID, int position) { }

	// RVA: 0x12097F0 Offset: 0x12097F0 VA: 0x12097F0
	public bool IsClubAlreadyIncluded(short clubId) { }

	// RVA: 0x120B5DC Offset: 0x120B5DC VA: 0x120B5DC
	private short GetNextBestClub(int countryID, List<short> orderedClubs, int nextPos = 0) { }

	// RVA: 0x1207AF4 Offset: 0x1207AF4 VA: 0x1207AF4
	private short GetBackupClub() { }

	// RVA: 0x120B150 Offset: 0x120B150 VA: 0x120B150
	private short GetCupWinnerClub(int countryID, int position) { }

	// RVA: 0x1208A50 Offset: 0x1208A50 VA: 0x1208A50
	public void PopulateCLGroupStageAutomaticClubs(string seasonid) { }

	// RVA: 0x120AC30 Offset: 0x120AC30 VA: 0x120AC30
	public void PopulateGroupStageTeams(string seasonid, Dictionary<string, byte> countries) { }

	// RVA: 0x1209A2C Offset: 0x1209A2C VA: 0x1209A2C
	public void PopulateCopaLibGroupClubs(string seasonid) { }

	// RVA: 0x1209F84 Offset: 0x1209F84 VA: 0x1209F84
	public void PopulateCopaSubClubs(string seasonid) { }

	// RVA: 0x1207F7C Offset: 0x1207F7C VA: 0x1207F7C
	public void PopulateELGroupStageAutomaticClubs(string seasonid) { }

	// RVA: 0x120A464 Offset: 0x120A464 VA: 0x120A464
	public static void CreateCopaSubAmericaKnockoutCup(ContinentalComp comp, string seasonid) { }

	// RVA: 0x120B674 Offset: 0x120B674 VA: 0x120B674
	public static List<List<short>> CreatePots(List<short> clubids) { }

	// RVA: 0x1207C38 Offset: 0x1207C38 VA: 0x1207C38
	public static List<List<short>> CreatePots(List<short> clubids, int numPots, int seededTeam) { }

	// RVA: 0x120B680 Offset: 0x120B680 VA: 0x120B680
	public static int FindClubInTurn(Turn turn, int clubid) { }

	// RVA: 0x120B7A4 Offset: 0x120B7A4 VA: 0x120B7A4
	public static void DrawNextRoundIfDueDayArrived() { }

	// RVA: 0x120CB44 Offset: 0x120CB44 VA: 0x120CB44
	public static void ProgressCompetitionIfRequired() { }

	// RVA: 0x120CE7C Offset: 0x120CE7C VA: 0x120CE7C
	public static void DrawCupFromGroups(int compid) { }

	// RVA: 0x121046C Offset: 0x121046C VA: 0x121046C
	public static bool GroupGamesFinished(int compid) { }

	// RVA: 0x1210658 Offset: 0x1210658 VA: 0x1210658
	public static void PostFixture(Fixture fix, DateTime fixturetime) { }

	// RVA: 0x120DD78 Offset: 0x120DD78 VA: 0x120DD78
	public static void DrawNextRound(int compid, string seasonid, int currentturnid) { }

	// RVA: 0x120BBE4 Offset: 0x120BBE4 VA: 0x120BBE4
	public void DrawPlayoffRound(string seasonid) { }

	// RVA: 0x1213394 Offset: 0x1213394 VA: 0x1213394
	private void AddAutoPlayoffClubs() { }

	// RVA: 0x11F32E4 Offset: 0x11F32E4 VA: 0x11F32E4
	public static List<int> GetCompList(int continentId) { }

	// RVA: 0x11F3738 Offset: 0x11F3738 VA: 0x11F3738
	public static string GetName(int compid) { }

	// RVA: 0x12134A4 Offset: 0x12134A4 VA: 0x12134A4
	public static int GetCompetitionForClub(short clubid) { }

	// RVA: 0x120FC54 Offset: 0x120FC54 VA: 0x120FC54
	public static void UpdateGroupLeagueTables(int compid) { }

	// RVA: 0x1213698 Offset: 0x1213698 VA: 0x1213698
	public static void RefreshScheduleAfterGameLoad() { }

	// RVA: 0x120BBC4 Offset: 0x120BBC4 VA: 0x120BBC4
	public static bool IsCompetitionEuropean(ContinentalComp comp) { }

	// RVA: 0x1213F58 Offset: 0x1213F58 VA: 0x1213F58
	public static ContinentalSecondLegDetails IsContinentalSecondLeg(Fixture fixture) { }

	// RVA: 0x1214478 Offset: 0x1214478 VA: 0x1214478
	public List<Turn> GetAllPlayedTurns() { }

	// RVA: 0x1214924 Offset: 0x1214924 VA: 0x1214924
	public ContinentalCompStatus GetFixtureCompStage(Fixture fixture) { }

	// RVA: 0x1214AA8 Offset: 0x1214AA8 VA: 0x1214AA8
	public bool IsFixtureFinal(Fixture fixture) { }

	// RVA: 0x1214988 Offset: 0x1214988 VA: 0x1214988
	private bool IsFixtureInTurnList(Fixture fixture, List<Turn> turnList) { }

	// RVA: 0x1214B5C Offset: 0x1214B5C VA: 0x1214B5C
	public string GetRoundName() { }

	// RVA: 0x1214D40 Offset: 0x1214D40 VA: 0x1214D40
	internal void AddTeamOfTheYear(BestTeamDictionary bestTeam) { }

	// RVA: 0x1214DEC Offset: 0x1214DEC VA: 0x1214DEC
	public static PlayerForBestTeamList GetTeamOfTheYearAwards(string SeasonId, int competitionId) { }

	// RVA: 0x1214E8C Offset: 0x1214E8C VA: 0x1214E8C
	public static string GetLastWinnerClubName(int compID) { }

	// RVA: 0x1214F3C Offset: 0x1214F3C VA: 0x1214F3C
	public static short GetLastWinnerClubID(int compID) { }

	// RVA: 0x1214FE8 Offset: 0x1214FE8 VA: 0x1214FE8
	public static string GetContinentName(int compID) { }

	// RVA: 0x121504C Offset: 0x121504C VA: 0x121504C
	public static void RemoveInvalidCompetitions() { }

	// RVA: 0x1215440 Offset: 0x1215440 VA: 0x1215440
	public void .ctor() { }
}

// Namespace: 
