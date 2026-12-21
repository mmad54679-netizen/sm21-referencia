// namespace: (global)
// kind: class
// source: dump.cs lines 501820-501979

public class Season // TypeDefIndex: 9726
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE458F8 Offset: 0xE458F8 VA: 0xE458F8
	private string <SeasonID>k__BackingField; // 0x10
	public List<ChosenLeague> Leagues; // 0x18
	public List<Cup> Cups; // 0x20
	public bool Finished; // 0x28
	public Schedule Schedule; // 0x30
	public List<int> CountriesBetweenSeasons; // 0x38
	public List<int> CountriesLeaguesComplete; // 0x40
	internal SeasonIDStringManager seasonIdStringManager; // 0x48

	// Properties
	public string SeasonID { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE59DD4 Offset: 0xE59DD4 VA: 0xE59DD4
	// RVA: 0x15649F4 Offset: 0x15649F4 VA: 0x15649F4
	public string get_SeasonID() { }

	[CompilerGeneratedAttribute] // RVA: 0xE59DE4 Offset: 0xE59DE4 VA: 0xE59DE4
	// RVA: 0x15649FC Offset: 0x15649FC VA: 0x15649FC
	public void set_SeasonID(string value) { }

	// RVA: 0x1564A04 Offset: 0x1564A04 VA: 0x1564A04
	public Cup GetCupFromID(int compid) { }

	// RVA: 0x1564B18 Offset: 0x1564B18 VA: 0x1564B18
	public Cup GetCupFromOrderIx(int countryid, int orderIx) { }

	// RVA: 0x1564C3C Offset: 0x1564C3C VA: 0x1564C3C
	internal int FindCurrentSeasonID() { }

	// RVA: 0x1564C60 Offset: 0x1564C60 VA: 0x1564C60
	internal int FindSeasonID(string _seasonID) { }

	// RVA: 0x1564C7C Offset: 0x1564C7C VA: 0x1564C7C
	private void CreateSeasonID(string _seasonId) { }

	// RVA: 0x1564CA0 Offset: 0x1564CA0 VA: 0x1564CA0
	public static bool IsFirstSeason(string seasonId = "", int assocId = -1) { }

	// RVA: 0x1564D9C Offset: 0x1564D9C VA: 0x1564D9C
	public static string GetNextSeasonID(string seasonid) { }

	// RVA: 0x1564FE0 Offset: 0x1564FE0 VA: 0x1564FE0
	public static string GetCurrentSeasonID() { }

	// RVA: 0x156508C Offset: 0x156508C VA: 0x156508C
	public static FirstFixtureDetails GetFirstFixtureDetails(Season season, int clubID) { }

	// RVA: 0x1565290 Offset: 0x1565290 VA: 0x1565290
	public static void processNewSeasonManagedClub(string seasonID, Season season, int assocID, Nullable<DateTime> date) { }

	// RVA: 0x1565D14 Offset: 0x1565D14 VA: 0x1565D14
	private static string GetImportantFixtureMessageDetails(List<FirstFixtureDetails> importantFixtures) { }

	// RVA: 0x1565B90 Offset: 0x1565B90 VA: 0x1565B90
	public void GetImportantFixtureMessageData(List<FirstFixtureDetails> importantFixtures, short[] oppositionIds, DateTime[] fixtureDates, string[] venueNames) { }

	// RVA: 0x1565FDC Offset: 0x1565FDC VA: 0x1565FDC
	public static string GetFirstFixtureMessageDetails(FirstFixtureDetails fixtureInfo) { }

	// RVA: 0x1566190 Offset: 0x1566190 VA: 0x1566190
	public static FixtureSet CreateFixtureSetForDate(FixtureSetList schedule, DateTime thedate) { }

	// RVA: 0x1566384 Offset: 0x1566384 VA: 0x1566384
	public static bool IsFirstDayOfNewSeason() { }

	// RVA: 0x1566468 Offset: 0x1566468 VA: 0x1566468
	public static void NewSeasonProcess() { }

	// RVA: 0x156653C Offset: 0x156653C VA: 0x156653C
	public static void NewSeason(string seasonID, Season season, int assocID, DateTime startDate, bool useInitialClubIDs) { }

	// RVA: 0x1566ADC Offset: 0x1566ADC VA: 0x1566ADC
	public static FixtureSet FindFixturesForDate(FixtureSetList schedule, DateTime thedate) { }

	// RVA: 0x1566C0C Offset: 0x1566C0C VA: 0x1566C0C
	public static void ProcessEndOfSeason(int countryID) { }

	// RVA: 0x1568638 Offset: 0x1568638 VA: 0x1568638
	public static void ProcessLeaguePlayoffs(int countryID, bool getPastFixtures = False) { }

	// RVA: 0x1568CB8 Offset: 0x1568CB8 VA: 0x1568CB8
	public static void ProcessSeasonLog(int countryID, SeasonLog seasonLog) { }

	// RVA: 0x1569748 Offset: 0x1569748 VA: 0x1569748
	private static bool IsSeasonLogValid(int countryID, SeasonLog seasonLog) { }

	// RVA: 0x15697D4 Offset: 0x15697D4 VA: 0x15697D4
	private static bool IsSeasonLogCupsValid(int countryID, SeasonLog seasonLog) { }

	// RVA: 0x15699E4 Offset: 0x15699E4 VA: 0x15699E4
	private static bool IsSeasonLogLeaguesValid(int countryID, SeasonLog seasonLog) { }

	// RVA: 0x1569B30 Offset: 0x1569B30 VA: 0x1569B30
	public static void ProcessContinentalSeasonLog() { }

	// RVA: 0x1569B98 Offset: 0x1569B98 VA: 0x1569B98
	private static bool IsContinentalSeasonLogValid() { }

	// RVA: 0x1569E1C Offset: 0x1569E1C VA: 0x1569E1C
	private static bool IsContinentalSeasonLogValid(int continentalCompId) { }

	// RVA: 0x1569F34 Offset: 0x1569F34 VA: 0x1569F34
	private static bool ContinentalSeasonLogExists(int continentalCompId) { }

	// RVA: 0x1569780 Offset: 0x1569780 VA: 0x1569780
	private static void FixBrokenSeasonLog(int countryID, SeasonLog seasonLog) { }

	// RVA: 0x156A21C Offset: 0x156A21C VA: 0x156A21C
	private static void FixBrokenSeasonLogCups(int countryID, SeasonLog seasonLog) { }

	// RVA: 0x156A418 Offset: 0x156A418 VA: 0x156A418
	private static void FixBrokenSeasonLogLeagues(int countryID, SeasonLog seasonLog) { }

	// RVA: 0x1569CE0 Offset: 0x1569CE0 VA: 0x1569CE0
	private static void FixBrokenContinentalSeasonLog() { }

	// RVA: 0x156A694 Offset: 0x156A694 VA: 0x156A694
	private static void FixBrokenContinentalSeasonLog(int continentalCompId) { }

	// RVA: 0x156A910 Offset: 0x156A910 VA: 0x156A910
	private static List<short> GetSeasonLogContinentalWinnersInSeason(string seasonId) { }

	// RVA: 0x1568434 Offset: 0x1568434 VA: 0x1568434
	public static SeasonLog CreateOrGetSeasonLog(int associd, string seasonid) { }

	// RVA: 0x156AB48 Offset: 0x156AB48 VA: 0x156AB48
	public static bool SeasonLogExists(int associd, string seasonid) { }

	// RVA: 0x156ACCC Offset: 0x156ACCC VA: 0x156ACCC
	public static SeasonLog GetSeasonLog(int associd, string seasonid) { }

	// RVA: 0x156AE7C Offset: 0x156AE7C VA: 0x156AE7C
	public static int GetStartYear(string seasonid) { }

	// RVA: 0x156AF14 Offset: 0x156AF14 VA: 0x156AF14
	public static int GetEndYear(string seasonid) { }

	// RVA: 0x1569FD8 Offset: 0x1569FD8 VA: 0x1569FD8
	public static string GetPreviousSeasonID(string seasonid) { }

	// RVA: 0x156AFA8 Offset: 0x156AFA8 VA: 0x156AFA8
	public static DateTime GetNextUnplayedFixtureDate() { }

	// RVA: 0x156B180 Offset: 0x156B180 VA: 0x156B180
	public static bool HasRemainingFixturesThisSeason() { }

	// RVA: 0x156B2F8 Offset: 0x156B2F8 VA: 0x156B2F8
	public static List<Season.SeasonHonours> GetPastLeagueWinners(int associd, int division) { }

	// RVA: 0x156B510 Offset: 0x156B510 VA: 0x156B510
	public void .ctor() { }
}

// Namespace: 
