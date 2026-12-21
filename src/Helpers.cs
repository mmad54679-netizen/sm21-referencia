using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class Helpers : MonoBehaviour
{
	public enum LinkTextType
	{
		Player,
		Club,
		League,
		ContinentalComp,
		Web,
		ScoutReport
	}

	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public int playerID;

		public _003C_003Ec__DisplayClass1_0()
		{
			throw null;
		}

		internal void _003CPopulateStatsPanel_003Eb__0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public int leagueId;

		public _003C_003Ec__DisplayClass4_0()
		{
			throw null;
		}

		internal bool _003CDrawClubForm_003Eb__0(ChosenLeague x)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Comparison<short[]> _003C_003E9__7_0;

		public static Func<int, int> _003C_003E9__37_0;

		public static Func<KeyValuePair<DateTime, int>, int> _003C_003E9__127_0;

		public static Func<KeyValuePair<DateTime, int>, DateTime> _003C_003E9__127_1;

		public static Func<KeyValuePair<DateTime, int>, int> _003C_003E9__127_2;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal int _003CGetLeagueFormStats_003Eb__7_0(short[] x, short[] y)
		{
			throw null;
		}

		internal int _003CGetClubValue_003Eb__37_0(int i)
		{
			throw null;
		}

		internal int _003CgetPlayerRatingHistory_003Eb__127_0(KeyValuePair<DateTime, int> v)
		{
			throw null;
		}

		internal DateTime _003CgetPlayerRatingHistory_003Eb__127_1(KeyValuePair<DateTime, int> kv)
		{
			throw null;
		}

		internal int _003CgetPlayerRatingHistory_003Eb__127_2(KeyValuePair<DateTime, int> kv)
		{
			throw null;
		}
	}

	public static void PopulateStatsView(Transform panel, Dictionary<int, StatContainer> statistics, StatsViews statView, int requiredRows)
	{
		throw null;
	}

	public static void PopulateStatsPanel(Transform panel, Dictionary<int, StatContainer> statistics, StatType statType, int requiredRows)
	{
		throw null;
	}

	private static void SetChildrenActive(bool active, Transform parent)
	{
		throw null;
	}

	private static void PopulateStatItems(StatType statType, Transform itemsContainer, StatContainer stats)
	{
		throw null;
	}

	public static void DrawClubForm(Transform formContainer, short clubID)
	{
		throw null;
	}

	public static void DrawForm(Transform formContainer, string fullForm)
	{
		throw null;
	}

	public static string GetLastSixFormData(short clubID, ChosenLeague leagueToShow)
	{
		throw null;
	}

	public static List<short[]> GetLeagueFormStats(ChosenLeague leagueToShow)
	{
		throw null;
	}

	public static short GetOpponentId(Fixture fixture, short managedClubId)
	{
		throw null;
	}

	public static List<int> GetPlayersListForManagedLeague()
	{
		throw null;
	}

	public static void LogConsole(string log)
	{
		throw null;
	}

	public static List<int> GetPlayersListForTopLoadedDivisions()
	{
		throw null;
	}

	public static List<int> GetPlayersListForTopLoadedEuropeanLeagues()
	{
		throw null;
	}

	public static List<int> GetPlayersListForTopLoadedLeagueDivisions(List<int> omittedCountries)
	{
		throw null;
	}

	public static DateTime GetStartOfMonth(DateTime date)
	{
		throw null;
	}

	public static DateTime GetEndOfMonth(DateTime date)
	{
		throw null;
	}

	public static int GetDaysInMonth(DateTime date)
	{
		throw null;
	}

	public static void LoadCompetitionImage(int competitionType, int competitionID, Image competitionImage)
	{
		throw null;
	}

	public static string GetAndroidArchitecture()
	{
		throw null;
	}

	public static string MATCHDAY_debug_getFlowPosName(int flowPos)
	{
		throw null;
	}

	public static void CreateAndInitAssociation(int assocID)
	{
		throw null;
	}

	public static void NotImplemented()
	{
		throw null;
	}

	public static void NotFullyPorted()
	{
		throw null;
	}

	public static void NotFullyPorted(string explanation)
	{
		throw null;
	}

	public static void Deprecated()
	{
		throw null;
	}

	public static string CompressString(string text)
	{
		throw null;
	}

	public static string DecompressString(string compressedText)
	{
		throw null;
	}

	public static double calculateClubStarRatingNumber(int clubRating)
	{
		throw null;
	}

	public static void calculateStarRating(GameObject container, int clubID)
	{
		throw null;
	}

	public static void calculateFiananceStarRating(GameObject container, int clubID)
	{
		throw null;
	}

	public static bool CompareVersionNumbers(string passedInVersionNumber)
	{
		throw null;
	}

	public static string TemplateReplace(string originalString, Dictionary<string, string> replacements)
	{
		throw null;
	}

	public static void updateManagerPoints()
	{
		throw null;
	}

	public static void updateManagerPointsCallback(UnityWebRequest response)
	{
		throw null;
	}

	public static void calculateTableEntries()
	{
		throw null;
	}

	public static bool WebRequestSuccessful(WWW webRequest)
	{
		throw null;
	}

	public static bool HasInternetConnection()
	{
		throw null;
	}

	public static int GetClubValue(short clubID)
	{
		throw null;
	}

	public static int getClubPlayersRating(short clubID)
	{
		throw null;
	}

	public static Dictionary<BalanceType, double> GetManagedClubIncome(List<BalanceSheet> balanceSheets, bool forAvg = false)
	{
		throw null;
	}

	public static Dictionary<BalanceType, double> GetManagedClubOutgoings(List<BalanceSheet> balanceSheets, bool forAvg = false)
	{
		throw null;
	}

	public static double GetManagedClubProfits()
	{
		throw null;
	}

	public static double GetManagedClubPercentProfit()
	{
		throw null;
	}

	public static void SetCurrency(string country)
	{
		throw null;
	}

	public static void SetCurrency(short SelectedCurrency)
	{
		throw null;
	}

	public static string GetValueText(double value, bool userConversion = true)
	{
		throw null;
	}

	public static string GetValueTextPrecise(double value, bool userConversion = true)
	{
		throw null;
	}

	public static string GetLongValueText(double value, bool userConversion = true)
	{
		throw null;
	}

	public static double IncrementMonetaryValue(double value, bool round)
	{
		throw null;
	}

	public static double DecrementMonetaryValue(double value, bool round)
	{
		throw null;
	}

	public static List<string> SearchForClub(string searchString)
	{
		throw null;
	}

	private static bool SearchString(string clubName, string searchString)
	{
		throw null;
	}

	public static int RoundMonetaryValue(double num)
	{
		throw null;
	}

	public static int toNearest(double num, double nearest)
	{
		throw null;
	}

	public static int toNearestUp(double num, double nearest)
	{
		throw null;
	}

	public static byte WeightedRand(byte[][] data)
	{
		throw null;
	}

	public static short WeightedRand(short[][] data)
	{
		throw null;
	}

	public static int WeightedRand(int[,] data)
	{
		throw null;
	}

	public static short WeightedRand(short[,] data)
	{
		throw null;
	}

	public static byte WeightedRand(byte[,] data)
	{
		throw null;
	}

	public static int WeightedRand(List<int[]> data)
	{
		throw null;
	}

	public static List<int> CreateRangedList(int count)
	{
		throw null;
	}

	public static List<short> CreateRangedList(short count)
	{
		throw null;
	}

	public static List<byte> CreateRangedList(byte count)
	{
		throw null;
	}

	public static DateTime GetNthDayOfMonth(int index, DayOfWeek day, int month, int year)
	{
		throw null;
	}

	public static string GetLocale()
	{
		throw null;
	}

	public static string FormatShortDateForVersion(DateTime date)
	{
		throw null;
	}

	public static string FormatShortDateForFixture(DateTime date)
	{
		throw null;
	}

	public static bool IsStringDateChinese(string date)
	{
		throw null;
	}

	public static string FormatDayAndTimeForVersion(DateTime date)
	{
		throw null;
	}

	public static string FormatShorterDateForVersion(DateTime date)
	{
		throw null;
	}

	public static string FormatTimeOnly(DateTime date)
	{
		throw null;
	}

	public static string FormatYearOnly(DateTime date)
	{
		throw null;
	}

	public static string FormatDayInNumberOnly(DateTime date)
	{
		throw null;
	}

	public static string FormatDay(DateTime date)
	{
		throw null;
	}

	public static string FormatMonthOnly(DateTime date)
	{
		throw null;
	}

	public static string GetPreferredFootString(int foot)
	{
		throw null;
	}

	public static int GetPlayerBasicPosition(int position)
	{
		throw null;
	}

	public static string GetBasicPositionAnalyticString(int position)
	{
		throw null;
	}

	public static int GetPlayerBasicPositionMask(int position)
	{
		throw null;
	}

	public static string GetPlayerPositionString(int position)
	{
		throw null;
	}

	public static string GetPlayerPositionString(int position, bool acronym)
	{
		throw null;
	}

	public static string GetPlayerDescriptionString(int desc)
	{
		throw null;
	}

	public static Constants.PlayerMainRole IsPlayerAttackingDefendingOrBoth(int desc)
	{
		throw null;
	}

	public static string GetScoutForString(int scoutfor)
	{
		throw null;
	}

	public static ChosenLeague FindCurrentLeague(int leagueID = 0)
	{
		throw null;
	}

	public static string GetShortMonthName(int currMonth)
	{
		throw null;
	}

	public static string GetFullMonthName(DateTime thedate)
	{
		throw null;
	}

	public static string GetFullMonthName(int currMonth)
	{
		throw null;
	}

	public static string GetLongDayName(DayOfWeek day)
	{
		throw null;
	}

	public static string GetShortDayName(DateTime date)
	{
		throw null;
	}

	public static string GetShortDayNameByDay(int day)
	{
		throw null;
	}

	public static string GetCurrentDateString(DateTime date)
	{
		throw null;
	}

	public static DateTime TruncateDate(DateTime thedate)
	{
		throw null;
	}

	public static DateTime GetFirstOfMonthDate(DateTime thedate)
	{
		throw null;
	}

	public static byte[] GetPenScore(int rand0to100, bool awayWon)
	{
		throw null;
	}

	public static Color GetProgressBarFillColour(float fillValue)
	{
		throw null;
	}

	public static Color GetDonutFillColour(float fillValue)
	{
		throw null;
	}

	public static Color HexToColour(string hex)
	{
		throw null;
	}

	public static string RemoveBracketsTranslation(string text)
	{
		throw null;
	}

	public static Color GetPositionColour(int position)
	{
		throw null;
	}

	public static void SetPlayerRatingAndColour(GameObject playerHexagon, float ovr)
	{
		throw null;
	}

	public static Color GetColourForPlayerRating(float Value)
	{
		throw null;
	}

	public static Color GetColourForOutterPlayerRating(float Value)
	{
		throw null;
	}

	public static Color GetColourForTextPlayerRating(float Value)
	{
		throw null;
	}

	public static string GetOrdinalString(int num)
	{
		throw null;
	}

	public static string GetOrdinalString(int num, bool isDate)
	{
		throw null;
	}

	public static string GetFixtureDetailsString(Fixture fix)
	{
		throw null;
	}

	public static string GetCompetitionTypeName(int compType)
	{
		throw null;
	}

	public static bool SortLeagueTables(ChosenLeague league, int a, int b)
	{
		throw null;
	}

	public static void SortLeagueTables(CupGroup league)
	{
		throw null;
	}

	private static bool sortLeagueTableHelper(CupGroup league, int a, int b)
	{
		throw null;
	}

	public static List<int> GetPlayersByPos(PlayerSquad playersSquad, int mask, bool doSort = true)
	{
		throw null;
	}

	public static string getCompetitionName(int compType)
	{
		throw null;
	}

	public static string getCompetitionName(int compType, int compid)
	{
		throw null;
	}

	public static string getCompetitionName(int compType, int compId, int countryID)
	{
		throw null;
	}

	public static DateTime GetDateFromWeekNum(int weekendNum, int assocID, bool UseMidweek, DayOfWeek dayOfWeek = DayOfWeek.Wednesday)
	{
		throw null;
	}

	public static int[] GetAllContinents()
	{
		throw null;
	}

	public static string GetContinentName(byte continentId)
	{
		throw null;
	}

	public static void ShowToast(string text)
	{
		throw null;
	}

	public static void ShowSaveToast()
	{
		throw null;
	}

	public static void ShowMusicToast(string songName)
	{
		throw null;
	}

	public static void ShowChallengeToast(string TitleText, string BodyText)
	{
		throw null;
	}

	public static void ShowSaveToastDone()
	{
		throw null;
	}

	public static void ShowSaveToastFailed()
	{
		throw null;
	}

	public static void ShowSaveOutOfMemory()
	{
		throw null;
	}

	public static bool HasSaveData()
	{
		throw null;
	}

	public static List<PlayerRatingHistory> getPlayerRatingHistory(int playerID)
	{
		throw null;
	}

	public static string ObjectStringify(List<int> obj)
	{
		throw null;
	}

	public static string ObjectStringify(int[,] obj)
	{
		throw null;
	}

	public static T[] InitializeArray<T>(int length) where T : new()
	{
		throw null;
	}

	public static T[,] Initialize2DArray<T>(int length, int length2) where T : new()
	{
		throw null;
	}

	public static int GetManagerLevelCashReward(int newManagerLevel, int clubReputation)
	{
		throw null;
	}

	public static bool LeagueExistsInGameData(int leagueID)
	{
		throw null;
	}

	public static ChosenLeague GetLeagueFromSeason(int leagueID)
	{
		throw null;
	}

	public static string GetLinkText(string text, LinkTextType dataType, int dataID)
	{
		throw null;
	}

	public static string GetLinkText(string text, LinkTextType dataType, string data)
	{
		throw null;
	}

	public static char GetCupGroupLetter(int groupNum)
	{
		throw null;
	}

	public static string GetInternationalCupRoundText(int currentRound)
	{
		throw null;
	}

	public static string RemoveDiacritics(string text)
	{
		throw null;
	}

	public static DateTime UnixTimeStampToDateTime(int timestamp)
	{
		throw null;
	}

	public static DateTime UnixTimeStampToDateTimeMilliseconds(long timestamp)
	{
		throw null;
	}

	public static DateTime LongUnixTimeStampToDateTime(long timestamp)
	{
		throw null;
	}

	public static Sprite GetLogo()
	{
		throw null;
	}

	public static List<short> GetAllCupClubs(Cup cup)
	{
		throw null;
	}

	public static List<short> GetAllContinentalClubs(ContinentalComp comp)
	{
		throw null;
	}

	public static T DeepCopy<T>(T other)
	{
		throw null;
	}

	public static string GetTimeRemaining(DateTime currentDate, DateTime endDate)
	{
		throw null;
	}

	public static void PrintLineup(int[] lineup, string prefix = "")
	{
		throw null;
	}

	public static string RatingBandToString(int ratingBand)
	{
		throw null;
	}

	public static string getFormationPositionName(FormationPosData formationValues)
	{
		throw null;
	}

	public static int SwitchPosXFormationDataLeftToRight(int posX)
	{
		throw null;
	}

	public static void DrawFormationLeftToRight(GameObject formationContainer, int[] lineup, int formationID)
	{
		throw null;
	}

	public static int SwitchPosXFormationData(int posX)
	{
		throw null;
	}

	public static List<int> GetContinentalPromoted(ChosenLeague league)
	{
		throw null;
	}

	public static double ConvertBytesToMegabytes(long bytes)
	{
		throw null;
	}

	public static List<int> GetPlayableCountriesList()
	{
		throw null;
	}

	public static string GetLanguageNameFromLocale(string locale)
	{
		throw null;
	}

	public static Color GetTeamTextColour(Color colour)
	{
		throw null;
	}

	public static bool ShouldShowUpcomingMaintenance(long time)
	{
		throw null;
	}

	public static TransferTier TransferTierForClub(short clubId)
	{
		throw null;
	}

	public Helpers()
	{
		throw null;
	}
}
