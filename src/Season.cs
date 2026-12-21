using System;
using System.Collections.Generic;

[Serializable]
public class Season
{
	public class SeasonHonours
	{
		public int ClubDataID;

		public int Year;

		public SeasonHonours()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<short, bool> _003C_003E9__31_0;

		public static Func<short, bool> _003C_003E9__33_0;

		public static Func<KeyValuePair<int, short>, bool> _003C_003E9__33_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003CProcessSeasonLog_003Eb__31_0(short x)
		{
			throw null;
		}

		internal bool _003CIsSeasonLogCupsValid_003Eb__33_0(short x)
		{
			throw null;
		}

		internal bool _003CIsSeasonLogCupsValid_003Eb__33_1(KeyValuePair<int, short> x)
		{
			throw null;
		}
	}

	private string _003CSeasonID_003Ek__BackingField;

	public List<ChosenLeague> Leagues;

	public List<Cup> Cups;

	public bool Finished;

	public Schedule Schedule;

	public List<int> CountriesBetweenSeasons;

	public List<int> CountriesLeaguesComplete;

	internal SeasonIDStringManager seasonIdStringManager;

	public string SeasonID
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

	public Cup GetCupFromID(int compid)
	{
		throw null;
	}

	public Cup GetCupFromOrderIx(int countryid, int orderIx)
	{
		throw null;
	}

	internal int FindCurrentSeasonID()
	{
		throw null;
	}

	internal int FindSeasonID(string _seasonID)
	{
		throw null;
	}

	private void CreateSeasonID(string _seasonId)
	{
		throw null;
	}

	public static bool IsFirstSeason(string seasonId = "", int assocId = -1)
	{
		throw null;
	}

	public static string GetNextSeasonID(string seasonid)
	{
		throw null;
	}

	public static string GetCurrentSeasonID()
	{
		throw null;
	}

	public static FirstFixtureDetails GetFirstFixtureDetails(Season season, int clubID)
	{
		throw null;
	}

	public static void processNewSeasonManagedClub(string seasonID, Season season, int assocID, DateTime? date)
	{
		throw null;
	}

	private static string GetImportantFixtureMessageDetails(List<FirstFixtureDetails> importantFixtures)
	{
		throw null;
	}

	public void GetImportantFixtureMessageData(List<FirstFixtureDetails> importantFixtures, short[] oppositionIds, DateTime[] fixtureDates, string[] venueNames)
	{
		throw null;
	}

	public static string GetFirstFixtureMessageDetails(FirstFixtureDetails fixtureInfo)
	{
		throw null;
	}

	public static FixtureSet CreateFixtureSetForDate(FixtureSetList schedule, DateTime thedate)
	{
		throw null;
	}

	public static bool IsFirstDayOfNewSeason()
	{
		throw null;
	}

	public static void NewSeasonProcess()
	{
		throw null;
	}

	public static void NewSeason(string seasonID, Season season, int assocID, DateTime startDate, bool useInitialClubIDs)
	{
		throw null;
	}

	public static FixtureSet FindFixturesForDate(FixtureSetList schedule, DateTime thedate)
	{
		throw null;
	}

	public static void ProcessEndOfSeason(int countryID)
	{
		throw null;
	}

	public static void ProcessLeaguePlayoffs(int countryID, bool getPastFixtures = false)
	{
		throw null;
	}

	public static void ProcessSeasonLog(int countryID, SeasonLog seasonLog)
	{
		throw null;
	}

	private static bool IsSeasonLogValid(int countryID, SeasonLog seasonLog)
	{
		throw null;
	}

	private static bool IsSeasonLogCupsValid(int countryID, SeasonLog seasonLog)
	{
		throw null;
	}

	private static bool IsSeasonLogLeaguesValid(int countryID, SeasonLog seasonLog)
	{
		throw null;
	}

	public static void ProcessContinentalSeasonLog()
	{
		throw null;
	}

	private static bool IsContinentalSeasonLogValid()
	{
		throw null;
	}

	private static bool IsContinentalSeasonLogValid(int continentalCompId)
	{
		throw null;
	}

	private static bool ContinentalSeasonLogExists(int continentalCompId)
	{
		throw null;
	}

	private static void FixBrokenSeasonLog(int countryID, SeasonLog seasonLog)
	{
		throw null;
	}

	private static void FixBrokenSeasonLogCups(int countryID, SeasonLog seasonLog)
	{
		throw null;
	}

	private static void FixBrokenSeasonLogLeagues(int countryID, SeasonLog seasonLog)
	{
		throw null;
	}

	private static void FixBrokenContinentalSeasonLog()
	{
		throw null;
	}

	private static void FixBrokenContinentalSeasonLog(int continentalCompId)
	{
		throw null;
	}

	private static List<short> GetSeasonLogContinentalWinnersInSeason(string seasonId)
	{
		throw null;
	}

	public static SeasonLog CreateOrGetSeasonLog(int associd, string seasonid)
	{
		throw null;
	}

	public static bool SeasonLogExists(int associd, string seasonid)
	{
		throw null;
	}

	public static SeasonLog GetSeasonLog(int associd, string seasonid)
	{
		throw null;
	}

	public static int GetStartYear(string seasonid)
	{
		throw null;
	}

	public static int GetEndYear(string seasonid)
	{
		throw null;
	}

	public static string GetPreviousSeasonID(string seasonid)
	{
		throw null;
	}

	public static DateTime GetNextUnplayedFixtureDate()
	{
		throw null;
	}

	public static bool HasRemainingFixturesThisSeason()
	{
		throw null;
	}

	public static List<SeasonHonours> GetPastLeagueWinners(int associd, int division)
	{
		throw null;
	}

	public Season()
	{
		throw null;
	}
}
