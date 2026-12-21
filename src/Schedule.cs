using System;
using System.Collections.Generic;

[Serializable]
public class Schedule
{
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public int countryId;

		public Predicate<Fixture> _003C_003E9__1;

		public _003C_003Ec__DisplayClass8_0()
		{
			throw null;
		}

		internal bool _003CRemoveFixturesForCountry_003Eb__1(Fixture fix)
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Predicate<FixtureSet> _003C_003E9__8_0;

		public static Predicate<Fixture> _003C_003E9__23_1;

		public static Predicate<FixtureSet> _003C_003E9__23_0;

		public static Predicate<FixtureSet> _003C_003E9__45_0;

		public static Predicate<Fixture> _003C_003E9__49_0;

		public static Predicate<Fixture> _003C_003E9__50_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal bool _003CRemoveFixturesForCountry_003Eb__8_0(FixtureSet set)
		{
			throw null;
		}

		internal bool _003CCleanUp_003Eb__23_1(Fixture item)
		{
			throw null;
		}

		internal bool _003CCleanUp_003Eb__23_0(FixtureSet set)
		{
			throw null;
		}

		internal bool _003CMoveMondayLeagueGames_003Eb__45_0(FixtureSet set)
		{
			throw null;
		}

		internal bool _003CRemoveUnplayedCupGames_003Eb__49_0(Fixture item)
		{
			throw null;
		}

		internal bool _003CRemoveUnplayedIntGames_003Eb__50_0(Fixture item)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public Fixture fix;

		public Predicate<Fixture> _003C_003E9__0;

		public _003C_003Ec__DisplayClass15_0()
		{
			throw null;
		}

		internal bool _003CGetSuitableDateForClashingFixture_003Eb__0(Fixture x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass45_0
	{
		public List<short> clubList;

		public Predicate<Fixture> _003C_003E9__1;

		public _003C_003Ec__DisplayClass45_0()
		{
			throw null;
		}

		internal bool _003CMoveMondayLeagueGames_003Eb__1(Fixture item)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass45_1
	{
		public List<Fixture> fixturesToRemove;

		public _003C_003Ec__DisplayClass45_1()
		{
			throw null;
		}

		internal bool _003CMoveMondayLeagueGames_003Eb__2(Fixture fixture)
		{
			throw null;
		}
	}

	public FixtureSetList schedule;

	public DateTime UnplayedScheduleDate;

	public DateTime UnplayedScheduleDateForDisplay;

	public DateTime UnplayedScheduleDateForManagedClub;

	public void AddFixture(Fixture fixture)
	{
		throw null;
	}

	public void AddFixture(Fixture fixture, DateTime desiredTime)
	{
		throw null;
	}

	public bool IsFixtureForDisplay(Fixture fixture)
	{
		throw null;
	}

	public int GetUnplayedScheduleIndex()
	{
		throw null;
	}

	public void RemoveFixturesForCountry(int countryId)
	{
		throw null;
	}

	public void RemoveAllFixtures()
	{
		throw null;
	}

	public void PersistPlayedFixtures()
	{
		throw null;
	}

	public int GetPlayedScheduleIndex()
	{
		throw null;
	}

	public bool UnplayedMatchExists()
	{
		throw null;
	}

	public bool UnplayedMatchExistsForDisplay()
	{
		throw null;
	}

	public void AddFixture(Fixture fixture, DateTime desiredTime, bool forceInsert)
	{
		throw null;
	}

	public DateTime GetSuitableDateForClashingFixture(Fixture fix, DayOfWeek desiredDay, int month, int year)
	{
		throw null;
	}

	public void UpdateUnplayedFixtureDateForDisplayAndManagedClub(DateTime startingAt)
	{
		throw null;
	}

	public void UpdateAssociationForArrangedFriendlies(int managedClubID, int countryID)
	{
		throw null;
	}

	public void UpdateUnplayedFixtureDate(Fixture fixture)
	{
		throw null;
	}

	public void UpdateUnplayedFixtureDateForManagedClub(Fixture fixture)
	{
		throw null;
	}

	public List<FixtureSet> GetFixtureSetsInDateRange(DateTime startDate, DateTime endDate)
	{
		throw null;
	}

	public List<Fixture> GetNumFixturesInDateRange(DateTime startDate, DateTime endDate, short leagueID)
	{
		throw null;
	}

	public void AddFixtures(List<Fixture> fixtureList, DateTime desiredTime)
	{
		throw null;
	}

	public void CleanUp()
	{
		throw null;
	}

	public void RemoveFixture(Fixture fixture)
	{
		throw null;
	}

	public void RemoveFixture(Fixture fixture, DateTime dateTime)
	{
		throw null;
	}

	private FixtureSet getFixtureSetForDate(DateTime time)
	{
		throw null;
	}

	private FixtureSet getFixtureSetForDate(DateTime time, bool createFixtureSet)
	{
		throw null;
	}

	public Fixture GetFixtureForClubOnDate(DateTime date, short clubId)
	{
		throw null;
	}

	public List<FixtureSet> getFixtureSetsForDateDay(DateTime time)
	{
		throw null;
	}

	public void RescheduleLeagueFixtureIfRequired(short clubId, DateTime euroMatchDate)
	{
		throw null;
	}

	public int getCountryKickOffTime(int countryId, DayOfWeek dayOfWeek)
	{
		throw null;
	}

	public List<FixtureSet> getLeagueFixtureSetsForDate(DateTime time, int countryId)
	{
		throw null;
	}

	public static bool HasClubUnplayedMatchScheduledNow(int clubid, DateTime thedate)
	{
		throw null;
	}

	public static Fixture GetClubMatchScheduledNow(int clubid, DateTime thedate)
	{
		throw null;
	}

	public void BringUpToDate()
	{
		throw null;
	}

	public DateTime GetFirstMatchDateForCountry(int countryID)
	{
		throw null;
	}

	public DateTime GetFirstLeagueMatchDateForCountry(int associationId)
	{
		throw null;
	}

	public List<Fixture> GetPromotionPlayoffUnplayedFixtures(int leagueID)
	{
		throw null;
	}

	public List<Fixture> GetAllPromotionPlayoffUnplayedFixtures(int leagueID)
	{
		throw null;
	}

	public List<Fixture> GetRelegationPlayoffUnplayedFixtures(int leagueID)
	{
		throw null;
	}

	public List<Fixture> GetPromotionPlayoffPlayedLegs(int leagueID, short clubid)
	{
		throw null;
	}

	public List<Fixture> GetRelegationPlayoffPlayedLegs(int leagueID, short clubid)
	{
		throw null;
	}

	public List<Fixture> GetRelegationPlayoffFixturesForLeague(int leagueID)
	{
		throw null;
	}

	public List<Fixture> GetAllPlayedFixturesForLeague(int leagueID)
	{
		throw null;
	}

	public void MoveMondayLeagueGames(List<short> clubList)
	{
		throw null;
	}

	public DateTime GetLastMatchDateForCountry(int countryID)
	{
		throw null;
	}

	public int DEBUG_GetScheduledGamesCount()
	{
		throw null;
	}

	public int DEBUG_GetUnplayedGamesCount()
	{
		throw null;
	}

	public void RemoveUnplayedCupGames()
	{
		throw null;
	}

	public void RemoveUnplayedIntGames()
	{
		throw null;
	}

	public int GetNumberOfGamesForClub(short clubid, int competitionType)
	{
		throw null;
	}

	public void DebugSameDateFixtures()
	{
		throw null;
	}

	public Schedule()
	{
		throw null;
	}
}
