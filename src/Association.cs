using System;
using System.Collections.Generic;

public class Association
{
	public struct FirstSeasonDetails
	{
		public string SeasonID;

		public DateTime StartDate;
	}

	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public int associd;

		public _003C_003Ec__DisplayClass14_0()
		{
			throw null;
		}

		internal bool _003CGetNumberOfDivisions_003Eb__0(ChosenLeague i)
		{
			throw null;
		}
	}

	public Dictionary<int, int> MatchBan;

	public Dictionary<int, MatchBanHistoryArray> MatchBanHistory;

	public static DateTime GetSeasonStartDate(int associd, string seasonid)
	{
		throw null;
	}

	public static string GetCurrentSeasonID(int associd)
	{
		throw null;
	}

	public static List<string> GetAllSeasonIDsForDate(int associd, DateTime thedate)
	{
		throw null;
	}

	public static void NewSeason(Association assoc, int assocID)
	{
		throw null;
	}

	public static bool IsSingleYearSeason(int assocID)
	{
		throw null;
	}

	public static FirstSeasonDetails GetFirstSeasonDetails(int assocID)
	{
		throw null;
	}

	public static LeagueData GetTopDivision(int assocID)
	{
		throw null;
	}

	public static List<short> GetClubList(int assocID)
	{
		throw null;
	}

	public static List<int> GetAllPlayerList(int assocID)
	{
		throw null;
	}

	public static List<int> GetPlayerList(int assocID)
	{
		throw null;
	}

	public static List<ChosenLeague> GetAllLeagues(int assocID)
	{
		throw null;
	}

	public static int GetNumberOfDivisions(int associd)
	{
		throw null;
	}

	public static List<Cup> GetAllCups(int assocID)
	{
		throw null;
	}

	public static List<short> GetTopDivisionClubs(int associd)
	{
		throw null;
	}

	public Association()
	{
		throw null;
	}
}
