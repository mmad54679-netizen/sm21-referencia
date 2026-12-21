// namespace: (global)
// kind: class
// source: dump.cs lines 545821-546328

public class Helpers : MonoBehaviour // TypeDefIndex: 10793
{
	// Methods

	// RVA: 0x11DE9A0 Offset: 0x11DE9A0 VA: 0x11DE9A0
	public static void PopulateStatsView(Transform panel, Dictionary<int, StatContainer> statistics, StatsViews statView, int requiredRows) { }

	// RVA: 0x11DE9F4 Offset: 0x11DE9F4 VA: 0x11DE9F4
	public static void PopulateStatsPanel(Transform panel, Dictionary<int, StatContainer> statistics, StatType statType, int requiredRows) { }

	// RVA: 0x11DF1B8 Offset: 0x11DF1B8 VA: 0x11DF1B8
	private static void SetChildrenActive(bool active, Transform parent) { }

	// RVA: 0x11DF2A0 Offset: 0x11DF2A0 VA: 0x11DF2A0
	private static void PopulateStatItems(StatType statType, Transform itemsContainer, StatContainer stats) { }

	// RVA: 0x11DFB28 Offset: 0x11DFB28 VA: 0x11DFB28
	public static void DrawClubForm(Transform formContainer, short clubID) { }

	// RVA: 0x11DFFE0 Offset: 0x11DFFE0 VA: 0x11DFFE0
	public static void DrawForm(Transform formContainer, string fullForm) { }

	// RVA: 0x11DFF04 Offset: 0x11DFF04 VA: 0x11DFF04
	public static string GetLastSixFormData(short clubID, ChosenLeague leagueToShow) { }

	// RVA: 0x11E02E0 Offset: 0x11E02E0 VA: 0x11E02E0
	public static List<short[]> GetLeagueFormStats(ChosenLeague leagueToShow) { }

	// RVA: 0x11E0648 Offset: 0x11E0648 VA: 0x11E0648
	public static short GetOpponentId(Fixture fixture, short managedClubId) { }

	// RVA: 0x11E06C0 Offset: 0x11E06C0 VA: 0x11E06C0
	public static List<int> GetPlayersListForManagedLeague() { }

	// RVA: 0x11D7DE4 Offset: 0x11D7DE4 VA: 0x11D7DE4
	public static void LogConsole(string log) { }

	// RVA: 0x11E08EC Offset: 0x11E08EC VA: 0x11E08EC
	public static List<int> GetPlayersListForTopLoadedDivisions() { }

	// RVA: 0x11E09E8 Offset: 0x11E09E8 VA: 0x11E09E8
	public static List<int> GetPlayersListForTopLoadedEuropeanLeagues() { }

	// RVA: 0x11E0B6C Offset: 0x11E0B6C VA: 0x11E0B6C
	public static List<int> GetPlayersListForTopLoadedLeagueDivisions(List<int> omittedCountries) { }

	// RVA: 0x11E0D6C Offset: 0x11E0D6C VA: 0x11E0D6C
	public static DateTime GetStartOfMonth(DateTime date) { }

	// RVA: 0x11E0DD4 Offset: 0x11E0DD4 VA: 0x11E0DD4
	public static DateTime GetEndOfMonth(DateTime date) { }

	// RVA: 0x11E0E48 Offset: 0x11E0E48 VA: 0x11E0E48
	public static int GetDaysInMonth(DateTime date) { }

	// RVA: 0x11E0EE4 Offset: 0x11E0EE4 VA: 0x11E0EE4
	public static void LoadCompetitionImage(int competitionType, int competitionID, Image competitionImage) { }

	// RVA: 0x11E1108 Offset: 0x11E1108 VA: 0x11E1108
	public static string GetAndroidArchitecture() { }

	// RVA: 0x11E12B8 Offset: 0x11E12B8 VA: 0x11E12B8
	public static string MATCHDAY_debug_getFlowPosName(int flowPos) { }

	// RVA: 0x11E14A4 Offset: 0x11E14A4 VA: 0x11E14A4
	public static void CreateAndInitAssociation(int assocID) { }

	// RVA: 0x11E1568 Offset: 0x11E1568 VA: 0x11E1568
	public static void NotImplemented() { }

	// RVA: 0x11E156C Offset: 0x11E156C VA: 0x11E156C
	public static void NotFullyPorted() { }

	// RVA: 0x11E15A8 Offset: 0x11E15A8 VA: 0x11E15A8
	public static void NotFullyPorted(string explanation) { }

	// RVA: 0x11E15AC Offset: 0x11E15AC VA: 0x11E15AC
	public static void Deprecated() { }

	// RVA: 0x11E1620 Offset: 0x11E1620 VA: 0x11E1620
	public static string CompressString(string text) { }

	// RVA: 0x11E18AC Offset: 0x11E18AC VA: 0x11E18AC
	public static string DecompressString(string compressedText) { }

	// RVA: 0x11E1C20 Offset: 0x11E1C20 VA: 0x11E1C20
	public static double calculateClubStarRatingNumber(int clubRating) { }

	// RVA: 0x11E1D5C Offset: 0x11E1D5C VA: 0x11E1D5C
	public static void calculateStarRating(GameObject container, int clubID) { }

	// RVA: 0x11E1F90 Offset: 0x11E1F90 VA: 0x11E1F90
	public static void calculateFiananceStarRating(GameObject container, int clubID) { }

	// RVA: 0x11E23B4 Offset: 0x11E23B4 VA: 0x11E23B4
	public static bool CompareVersionNumbers(string passedInVersionNumber) { }

	// RVA: 0x11E2414 Offset: 0x11E2414 VA: 0x11E2414
	public static string TemplateReplace(string originalString, Dictionary<string, string> replacements) { }

	// RVA: 0x11E2564 Offset: 0x11E2564 VA: 0x11E2564
	public static void updateManagerPoints() { }

	// RVA: 0x11E266C Offset: 0x11E266C VA: 0x11E266C
	public static void updateManagerPointsCallback(UnityWebRequest response) { }

	// RVA: 0x11E2670 Offset: 0x11E2670 VA: 0x11E2670
	public static void calculateTableEntries() { }

	// RVA: 0x11E3078 Offset: 0x11E3078 VA: 0x11E3078
	public static bool WebRequestSuccessful(WWW webRequest) { }

	// RVA: 0x11E3138 Offset: 0x11E3138 VA: 0x11E3138
	public static bool HasInternetConnection() { }

	// RVA: 0x11E31C8 Offset: 0x11E31C8 VA: 0x11E31C8
	public static int GetClubValue(short clubID) { }

	// RVA: 0x11E34BC Offset: 0x11E34BC VA: 0x11E34BC
	public static int getClubPlayersRating(short clubID) { }

	// RVA: 0x11E350C Offset: 0x11E350C VA: 0x11E350C
	public static Dictionary<BalanceType, double> GetManagedClubIncome(List<BalanceSheet> balanceSheets, bool forAvg = False) { }

	// RVA: 0x11E3724 Offset: 0x11E3724 VA: 0x11E3724
	public static Dictionary<BalanceType, double> GetManagedClubOutgoings(List<BalanceSheet> balanceSheets, bool forAvg = False) { }

	// RVA: 0x11E393C Offset: 0x11E393C VA: 0x11E393C
	public static double GetManagedClubProfits() { }

	// RVA: 0x11E3AEC Offset: 0x11E3AEC VA: 0x11E3AEC
	public static double GetManagedClubPercentProfit() { }

	// RVA: 0x11E3C04 Offset: 0x11E3C04 VA: 0x11E3C04
	public static void SetCurrency(string country) { }

	// RVA: 0x11E4218 Offset: 0x11E4218 VA: 0x11E4218
	public static void SetCurrency(short SelectedCurrency) { }

	// RVA: 0x11CC438 Offset: 0x11CC438 VA: 0x11CC438
	public static string GetValueText(double value, bool userConversion = True) { }

	// RVA: 0x11E43F0 Offset: 0x11E43F0 VA: 0x11E43F0
	public static string GetValueTextPrecise(double value, bool userConversion = True) { }

	// RVA: 0x11E4C60 Offset: 0x11E4C60 VA: 0x11E4C60
	public static string GetLongValueText(double value, bool userConversion = True) { }

	// RVA: 0x11E4D54 Offset: 0x11E4D54 VA: 0x11E4D54
	public static double IncrementMonetaryValue(double value, bool round) { }

	// RVA: 0x11E4F60 Offset: 0x11E4F60 VA: 0x11E4F60
	public static double DecrementMonetaryValue(double value, bool round) { }

	// RVA: 0x11E519C Offset: 0x11E519C VA: 0x11E519C
	public static List<string> SearchForClub(string searchString) { }

	// RVA: 0x11E52C8 Offset: 0x11E52C8 VA: 0x11E52C8
	private static bool SearchString(string clubName, string searchString) { }

	// RVA: 0x11E52E0 Offset: 0x11E52E0 VA: 0x11E52E0
	public static int RoundMonetaryValue(double num) { }

	// RVA: 0x11CF1F0 Offset: 0x11CF1F0 VA: 0x11CF1F0
	public static int toNearest(double num, double nearest) { }

	// RVA: 0x11CDF4C Offset: 0x11CDF4C VA: 0x11CDF4C
	public static int toNearestUp(double num, double nearest) { }

	// RVA: 0x11E53D0 Offset: 0x11E53D0 VA: 0x11E53D0
	public static byte WeightedRand(byte[][] data) { }

	// RVA: 0x11E5564 Offset: 0x11E5564 VA: 0x11E5564
	public static short WeightedRand(short[][] data) { }

	// RVA: 0x11E56F8 Offset: 0x11E56F8 VA: 0x11E56F8
	public static int WeightedRand(int[,] data) { }

	// RVA: 0x11E588C Offset: 0x11E588C VA: 0x11E588C
	public static short WeightedRand(short[,] data) { }

	// RVA: 0x11E5A20 Offset: 0x11E5A20 VA: 0x11E5A20
	public static byte WeightedRand(byte[,] data) { }

	// RVA: 0x11E5BB0 Offset: 0x11E5BB0 VA: 0x11E5BB0
	public static int WeightedRand(List<int[]> data) { }

	// RVA: 0x11E5D50 Offset: 0x11E5D50 VA: 0x11E5D50
	public static List<int> CreateRangedList(int count) { }

	// RVA: 0x11E5DAC Offset: 0x11E5DAC VA: 0x11E5DAC
	public static List<short> CreateRangedList(short count) { }

	// RVA: 0x11E5E5C Offset: 0x11E5E5C VA: 0x11E5E5C
	public static List<byte> CreateRangedList(byte count) { }

	// RVA: 0x11E5F08 Offset: 0x11E5F08 VA: 0x11E5F08
	public static DateTime GetNthDayOfMonth(int index, DayOfWeek day, int month, int year) { }

	// RVA: 0x11E6100 Offset: 0x11E6100 VA: 0x11E6100
	public static string GetLocale() { }

	// RVA: 0x11E61C4 Offset: 0x11E61C4 VA: 0x11E61C4
	public static string FormatShortDateForVersion(DateTime date) { }

	// RVA: 0x11E632C Offset: 0x11E632C VA: 0x11E632C
	public static string FormatShortDateForFixture(DateTime date) { }

	// RVA: 0x11E6488 Offset: 0x11E6488 VA: 0x11E6488
	public static bool IsStringDateChinese(string date) { }

	// RVA: 0x11E64FC Offset: 0x11E64FC VA: 0x11E64FC
	public static string FormatDayAndTimeForVersion(DateTime date) { }

	// RVA: 0x11E65B8 Offset: 0x11E65B8 VA: 0x11E65B8
	public static string FormatShorterDateForVersion(DateTime date) { }

	// RVA: 0x11E6674 Offset: 0x11E6674 VA: 0x11E6674
	public static string FormatTimeOnly(DateTime date) { }

	// RVA: 0x11E6730 Offset: 0x11E6730 VA: 0x11E6730
	public static string FormatYearOnly(DateTime date) { }

	// RVA: 0x11E67EC Offset: 0x11E67EC VA: 0x11E67EC
	public static string FormatDayInNumberOnly(DateTime date) { }

	// RVA: 0x11E68A8 Offset: 0x11E68A8 VA: 0x11E68A8
	public static string FormatDay(DateTime date) { }

	// RVA: 0x11E6B60 Offset: 0x11E6B60 VA: 0x11E6B60
	public static string FormatMonthOnly(DateTime date) { }

	// RVA: 0x11E6CA0 Offset: 0x11E6CA0 VA: 0x11E6CA0
	public static string GetPreferredFootString(int foot) { }

	// RVA: 0x11E6D68 Offset: 0x11E6D68 VA: 0x11E6D68
	public static int GetPlayerBasicPosition(int position) { }

	// RVA: 0x11E6D94 Offset: 0x11E6D94 VA: 0x11E6D94
	public static string GetBasicPositionAnalyticString(int position) { }

	// RVA: 0x11E6E18 Offset: 0x11E6E18 VA: 0x11E6E18
	public static int GetPlayerBasicPositionMask(int position) { }

	// RVA: 0x11E6E48 Offset: 0x11E6E48 VA: 0x11E6E48
	public static string GetPlayerPositionString(int position) { }

	// RVA: 0x11E6E50 Offset: 0x11E6E50 VA: 0x11E6E50
	public static string GetPlayerPositionString(int position, bool acronym) { }

	// RVA: 0x11E7EB4 Offset: 0x11E7EB4 VA: 0x11E7EB4
	public static string GetPlayerDescriptionString(int desc) { }

	// RVA: 0x11E82CC Offset: 0x11E82CC VA: 0x11E82CC
	public static Constants.PlayerMainRole IsPlayerAttackingDefendingOrBoth(int desc) { }

	// RVA: 0x11E8328 Offset: 0x11E8328 VA: 0x11E8328
	public static string GetScoutForString(int scoutfor) { }

	// RVA: 0x11DFC6C Offset: 0x11DFC6C VA: 0x11DFC6C
	public static ChosenLeague FindCurrentLeague(int leagueID = 0) { }

	// RVA: 0x11CCBC0 Offset: 0x11CCBC0 VA: 0x11CCBC0
	public static string GetShortMonthName(int currMonth) { }

	// RVA: 0x11E6C74 Offset: 0x11E6C74 VA: 0x11E6C74
	public static string GetFullMonthName(DateTime thedate) { }

	// RVA: 0x11E83F0 Offset: 0x11E83F0 VA: 0x11E83F0
	public static string GetFullMonthName(int currMonth) { }

	// RVA: 0x11E69B0 Offset: 0x11E69B0 VA: 0x11E69B0
	public static string GetLongDayName(DayOfWeek day) { }

	// RVA: 0x11E867C Offset: 0x11E867C VA: 0x11E867C
	public static string GetShortDayName(DateTime date) { }

	// RVA: 0x11E8834 Offset: 0x11E8834 VA: 0x11E8834
	public static string GetShortDayNameByDay(int day) { }

	// RVA: 0x11E89E4 Offset: 0x11E89E4 VA: 0x11E89E4
	public static string GetCurrentDateString(DateTime date) { }

	// RVA: 0x11E8BB0 Offset: 0x11E8BB0 VA: 0x11E8BB0
	public static DateTime TruncateDate(DateTime thedate) { }

	// RVA: 0x11E8C2C Offset: 0x11E8C2C VA: 0x11E8C2C
	public static DateTime GetFirstOfMonthDate(DateTime thedate) { }

	// RVA: 0x11E8C94 Offset: 0x11E8C94 VA: 0x11E8C94
	public static byte[] GetPenScore(int rand0to100, bool awayWon) { }

	// RVA: 0x11E8F0C Offset: 0x11E8F0C VA: 0x11E8F0C
	public static Color GetProgressBarFillColour(float fillValue) { }

	// RVA: 0x11E8F9C Offset: 0x11E8F9C VA: 0x11E8F9C
	public static Color GetDonutFillColour(float fillValue) { }

	// RVA: 0x11E013C Offset: 0x11E013C VA: 0x11E013C
	public static Color HexToColour(string hex) { }

	// RVA: 0x11E902C Offset: 0x11E902C VA: 0x11E902C
	public static string RemoveBracketsTranslation(string text) { }

	// RVA: 0x11E90F0 Offset: 0x11E90F0 VA: 0x11E90F0
	public static Color GetPositionColour(int position) { }

	// RVA: 0x11E918C Offset: 0x11E918C VA: 0x11E918C
	public static void SetPlayerRatingAndColour(GameObject playerHexagon, float ovr) { }

	// RVA: 0x11E9348 Offset: 0x11E9348 VA: 0x11E9348
	public static Color GetColourForPlayerRating(float Value) { }

	// RVA: 0x11E9640 Offset: 0x11E9640 VA: 0x11E9640
	public static Color GetColourForOutterPlayerRating(float Value) { }

	// RVA: 0x11E95C4 Offset: 0x11E95C4 VA: 0x11E95C4
	public static Color GetColourForTextPlayerRating(float Value) { }

	// RVA: 0x11E96B8 Offset: 0x11E96B8 VA: 0x11E96B8
	public static string GetOrdinalString(int num) { }

	// RVA: 0x11E96C0 Offset: 0x11E96C0 VA: 0x11E96C0
	public static string GetOrdinalString(int num, bool isDate) { }

	// RVA: 0x11E9938 Offset: 0x11E9938 VA: 0x11E9938
	public static string GetFixtureDetailsString(Fixture fix) { }

	// RVA: 0x11E9E0C Offset: 0x11E9E0C VA: 0x11E9E0C
	public static string GetCompetitionTypeName(int compType) { }

	// RVA: 0x11E9F38 Offset: 0x11E9F38 VA: 0x11E9F38
	public static bool SortLeagueTables(ChosenLeague league, int a, int b) { }

	// RVA: 0x11EA2A0 Offset: 0x11EA2A0 VA: 0x11EA2A0
	public static void SortLeagueTables(CupGroup league) { }

	// RVA: 0x11EA3DC Offset: 0x11EA3DC VA: 0x11EA3DC
	private static bool sortLeagueTableHelper(CupGroup league, int a, int b) { }

	// RVA: 0x11EA744 Offset: 0x11EA744 VA: 0x11EA744
	public static List<int> GetPlayersByPos(PlayerSquad playersSquad, int mask, bool doSort = True) { }

	// RVA: 0x11EA8C8 Offset: 0x11EA8C8 VA: 0x11EA8C8
	public static string getCompetitionName(int compType) { }

	// RVA: 0x11EA8D0 Offset: 0x11EA8D0 VA: 0x11EA8D0
	public static string getCompetitionName(int compType, int compid) { }

	// RVA: 0x11EA8D4 Offset: 0x11EA8D4 VA: 0x11EA8D4
	public static string getCompetitionName(int compType, int compId, int countryID) { }

	// RVA: 0x11EAB78 Offset: 0x11EAB78 VA: 0x11EAB78
	public static DateTime GetDateFromWeekNum(int weekendNum, int assocID, bool UseMidweek, DayOfWeek dayOfWeek = 3) { }

	// RVA: 0x11EAD44 Offset: 0x11EAD44 VA: 0x11EAD44
	public static int[] GetAllContinents() { }

	// RVA: 0x11EADB0 Offset: 0x11EADB0 VA: 0x11EADB0
	public static string GetContinentName(byte continentId) { }

	// RVA: 0x11D7F4C Offset: 0x11D7F4C VA: 0x11D7F4C
	public static void ShowToast(string text) { }

	// RVA: 0x11EAE20 Offset: 0x11EAE20 VA: 0x11EAE20
	public static void ShowSaveToast() { }

	// RVA: 0x11EAEE0 Offset: 0x11EAEE0 VA: 0x11EAEE0
	public static void ShowMusicToast(string songName) { }

	// RVA: 0x11EAFC4 Offset: 0x11EAFC4 VA: 0x11EAFC4
	public static void ShowChallengeToast(string TitleText, string BodyText) { }

	// RVA: 0x11EB0A0 Offset: 0x11EB0A0 VA: 0x11EB0A0
	public static void ShowSaveToastDone() { }

	// RVA: 0x11EB160 Offset: 0x11EB160 VA: 0x11EB160
	public static void ShowSaveToastFailed() { }

	// RVA: 0x11EB21C Offset: 0x11EB21C VA: 0x11EB21C
	public static void ShowSaveOutOfMemory() { }

	// RVA: 0x11EB28C Offset: 0x11EB28C VA: 0x11EB28C
	public static bool HasSaveData() { }

	// RVA: 0x11EB370 Offset: 0x11EB370 VA: 0x11EB370
	public static List<PlayerRatingHistory> getPlayerRatingHistory(int playerID) { }

	// RVA: 0x11EBC74 Offset: 0x11EBC74 VA: 0x11EBC74
	public static string ObjectStringify(List<int> obj) { }

	// RVA: 0x11EBD7C Offset: 0x11EBD7C VA: 0x11EBD7C
	public static string ObjectStringify(int[,] obj) { }

	// RVA: -1 Offset: -1
	public static T[] InitializeArray<T>(int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F53928 Offset: 0x1F53928 VA: 0x1F53928
	|-Helpers.InitializeArray<object>
	*/

	// RVA: -1 Offset: -1
	public static T[,] Initialize2DArray<T>(int length, int length2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1F4FD84 Offset: 0x1F4FD84 VA: 0x1F4FD84
	|-Helpers.Initialize2DArray<PlayerNationalityChance>
	|-Helpers.Initialize2DArray<object>
	*/

	// RVA: 0x11EC044 Offset: 0x11EC044 VA: 0x11EC044
	public static int GetManagerLevelCashReward(int newManagerLevel, int clubReputation) { }

	// RVA: 0x11EC154 Offset: 0x11EC154 VA: 0x11EC154
	public static bool LeagueExistsInGameData(int leagueID) { }

	// RVA: 0x11E07A4 Offset: 0x11E07A4 VA: 0x11E07A4
	public static ChosenLeague GetLeagueFromSeason(int leagueID) { }

	// RVA: 0x11EC290 Offset: 0x11EC290 VA: 0x11EC290
	public static string GetLinkText(string text, Helpers.LinkTextType dataType, int dataID) { }

	// RVA: 0x11EC2C0 Offset: 0x11EC2C0 VA: 0x11EC2C0
	public static string GetLinkText(string text, Helpers.LinkTextType dataType, string data) { }

	// RVA: 0x11EC2C4 Offset: 0x11EC2C4 VA: 0x11EC2C4
	public static char GetCupGroupLetter(int groupNum) { }

	// RVA: 0x11EC320 Offset: 0x11EC320 VA: 0x11EC320
	public static string GetInternationalCupRoundText(int currentRound) { }

	// RVA: 0x11EC4F8 Offset: 0x11EC4F8 VA: 0x11EC4F8
	public static string RemoveDiacritics(string text) { }

	// RVA: 0x11EC628 Offset: 0x11EC628 VA: 0x11EC628
	public static DateTime UnixTimeStampToDateTime(int timestamp) { }

	// RVA: 0x11DBCE0 Offset: 0x11DBCE0 VA: 0x11DBCE0
	public static DateTime UnixTimeStampToDateTimeMilliseconds(long timestamp) { }

	// RVA: 0x11EC6A0 Offset: 0x11EC6A0 VA: 0x11EC6A0
	public static DateTime LongUnixTimeStampToDateTime(long timestamp) { }

	// RVA: 0x11EC718 Offset: 0x11EC718 VA: 0x11EC718
	public static Sprite GetLogo() { }

	// RVA: 0x11EC76C Offset: 0x11EC76C VA: 0x11EC76C
	public static List<short> GetAllCupClubs(Cup cup) { }

	// RVA: 0x11ECA40 Offset: 0x11ECA40 VA: 0x11ECA40
	public static List<short> GetAllContinentalClubs(ContinentalComp comp) { }

	// RVA: -1 Offset: -1
	public static T DeepCopy<T>(T other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1758EA0 Offset: 0x1758EA0 VA: 0x1758EA0
	|-Helpers.DeepCopy<object>
	*/

	// RVA: 0x11ED030 Offset: 0x11ED030 VA: 0x11ED030
	public static string GetTimeRemaining(DateTime currentDate, DateTime endDate) { }

	// RVA: 0x11ED354 Offset: 0x11ED354 VA: 0x11ED354
	public static void PrintLineup(int[] lineup, string prefix = "") { }

	// RVA: 0x11ED4AC Offset: 0x11ED4AC VA: 0x11ED4AC
	public static string RatingBandToString(int ratingBand) { }

	// RVA: 0x11ED510 Offset: 0x11ED510 VA: 0x11ED510
	public static string getFormationPositionName(FormationPosData formationValues) { }

	// RVA: 0x11ED5D8 Offset: 0x11ED5D8 VA: 0x11ED5D8
	public static int SwitchPosXFormationDataLeftToRight(int posX) { }

	// RVA: 0x11ED5F0 Offset: 0x11ED5F0 VA: 0x11ED5F0
	public static void DrawFormationLeftToRight(GameObject formationContainer, int[] lineup, int formationID) { }

	// RVA: 0x11ED8EC Offset: 0x11ED8EC VA: 0x11ED8EC
	public static int SwitchPosXFormationData(int posX) { }

	// RVA: 0x11ED908 Offset: 0x11ED908 VA: 0x11ED908
	public static List<int> GetContinentalPromoted(ChosenLeague league) { }

	// RVA: 0x11EDB50 Offset: 0x11EDB50 VA: 0x11EDB50
	public static double ConvertBytesToMegabytes(long bytes) { }

	// RVA: 0x11EDB6C Offset: 0x11EDB6C VA: 0x11EDB6C
	public static List<int> GetPlayableCountriesList() { }

	// RVA: 0x11D71E8 Offset: 0x11D71E8 VA: 0x11D71E8
	public static string GetLanguageNameFromLocale(string locale) { }

	// RVA: 0x11EDCEC Offset: 0x11EDCEC VA: 0x11EDCEC
	public static Color GetTeamTextColour(Color colour) { }

	// RVA: 0x11EDD3C Offset: 0x11EDD3C VA: 0x11EDD3C
	public static bool ShouldShowUpcomingMaintenance(long time) { }

	// RVA: 0x11EDE88 Offset: 0x11EDE88 VA: 0x11EDE88
	public static TransferTier TransferTierForClub(short clubId) { }

	// RVA: 0x11EDF74 Offset: 0x11EDF74 VA: 0x11EDF74
	public void .ctor() { }
}

// Namespace: 
