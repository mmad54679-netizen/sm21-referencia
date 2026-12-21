// namespace: (global)
// kind: class
// source: dump.cs lines 479428-479590

public class Schedule // TypeDefIndex: 9365
{
	// Fields
	public FixtureSetList schedule; // 0x10
	public DateTime UnplayedScheduleDate; // 0x18
	public DateTime UnplayedScheduleDateForDisplay; // 0x20
	public DateTime UnplayedScheduleDateForManagedClub; // 0x28

	// Methods

	// RVA: 0x18FB834 Offset: 0x18FB834 VA: 0x18FB834
	public void AddFixture(Fixture fixture) { }

	// RVA: 0x18FB8B8 Offset: 0x18FB8B8 VA: 0x18FB8B8
	public void AddFixture(Fixture fixture, DateTime desiredTime) { }

	// RVA: 0x18FBDB0 Offset: 0x18FBDB0 VA: 0x18FBDB0
	public bool IsFixtureForDisplay(Fixture fixture) { }

	// RVA: 0x18FBE4C Offset: 0x18FBE4C VA: 0x18FBE4C
	public int GetUnplayedScheduleIndex() { }

	// RVA: 0x18FC030 Offset: 0x18FC030 VA: 0x18FC030
	public void RemoveFixturesForCountry(int countryId) { }

	// RVA: 0x18FC210 Offset: 0x18FC210 VA: 0x18FC210
	public void RemoveAllFixtures() { }

	// RVA: 0x18FC270 Offset: 0x18FC270 VA: 0x18FC270
	public void PersistPlayedFixtures() { }

	// RVA: 0x18FC408 Offset: 0x18FC408 VA: 0x18FC408
	public int GetPlayedScheduleIndex() { }

	// RVA: 0x18FC564 Offset: 0x18FC564 VA: 0x18FC564
	public bool UnplayedMatchExists() { }

	// RVA: 0x18FC660 Offset: 0x18FC660 VA: 0x18FC660
	public bool UnplayedMatchExistsForDisplay() { }

	// RVA: 0x18FB8C0 Offset: 0x18FB8C0 VA: 0x18FB8C0
	public void AddFixture(Fixture fixture, DateTime desiredTime, bool forceInsert) { }

	// RVA: 0x18FCAB0 Offset: 0x18FCAB0 VA: 0x18FCAB0
	public DateTime GetSuitableDateForClashingFixture(Fixture fix, DayOfWeek desiredDay, int month, int year) { }

	// RVA: 0x18FCCD0 Offset: 0x18FCCD0 VA: 0x18FCCD0
	public void UpdateUnplayedFixtureDateForDisplayAndManagedClub(DateTime startingAt) { }

	// RVA: 0x18FD160 Offset: 0x18FD160 VA: 0x18FD160
	public void UpdateAssociationForArrangedFriendlies(int managedClubID, int countryID) { }

	// RVA: 0x18FC950 Offset: 0x18FC950 VA: 0x18FC950
	public void UpdateUnplayedFixtureDate(Fixture fixture) { }

	// RVA: 0x18FD3E4 Offset: 0x18FD3E4 VA: 0x18FD3E4
	public void UpdateUnplayedFixtureDateForManagedClub(Fixture fixture) { }

	// RVA: 0x18FD4F0 Offset: 0x18FD4F0 VA: 0x18FD4F0
	public List<FixtureSet> GetFixtureSetsInDateRange(DateTime startDate, DateTime endDate) { }

	// RVA: 0x18FD718 Offset: 0x18FD718 VA: 0x18FD718
	public List<Fixture> GetNumFixturesInDateRange(DateTime startDate, DateTime endDate, short leagueID) { }

	// RVA: 0x18FDA5C Offset: 0x18FDA5C VA: 0x18FDA5C
	public void AddFixtures(List<Fixture> fixtureList, DateTime desiredTime) { }

	// RVA: 0x18FDB28 Offset: 0x18FDB28 VA: 0x18FDB28
	public void CleanUp() { }

	// RVA: 0x18FD364 Offset: 0x18FD364 VA: 0x18FD364
	public void RemoveFixture(Fixture fixture) { }

	// RVA: 0x18FDDC0 Offset: 0x18FDDC0 VA: 0x18FDDC0
	public void RemoveFixture(Fixture fixture, DateTime dateTime) { }

	// RVA: 0x18FCCC8 Offset: 0x18FCCC8 VA: 0x18FCCC8
	private FixtureSet getFixtureSetForDate(DateTime time) { }

	// RVA: 0x18FC75C Offset: 0x18FC75C VA: 0x18FC75C
	private FixtureSet getFixtureSetForDate(DateTime time, bool createFixtureSet) { }

	// RVA: 0x18FDF38 Offset: 0x18FDF38 VA: 0x18FDF38
	public Fixture GetFixtureForClubOnDate(DateTime date, short clubId) { }

	// RVA: 0x18FE0C8 Offset: 0x18FE0C8 VA: 0x18FE0C8
	public List<FixtureSet> getFixtureSetsForDateDay(DateTime time) { }

	// RVA: 0x18FE2C0 Offset: 0x18FE2C0 VA: 0x18FE2C0
	public void RescheduleLeagueFixtureIfRequired(short clubId, DateTime euroMatchDate) { }

	// RVA: 0x18FE768 Offset: 0x18FE768 VA: 0x18FE768
	public int getCountryKickOffTime(int countryId, DayOfWeek dayOfWeek) { }

	// RVA: 0x18FE868 Offset: 0x18FE868 VA: 0x18FE868
	public List<FixtureSet> getLeagueFixtureSetsForDate(DateTime time, int countryId) { }

	// RVA: 0x18FED08 Offset: 0x18FED08 VA: 0x18FED08
	public static bool HasClubUnplayedMatchScheduledNow(int clubid, DateTime thedate) { }

	// RVA: 0x18FED5C Offset: 0x18FED5C VA: 0x18FED5C
	public static Fixture GetClubMatchScheduledNow(int clubid, DateTime thedate) { }

	// RVA: 0x18FEFB8 Offset: 0x18FEFB8 VA: 0x18FEFB8
	public void BringUpToDate() { }

	// RVA: 0x18FFEF0 Offset: 0x18FFEF0 VA: 0x18FFEF0
	public DateTime GetFirstMatchDateForCountry(int countryID) { }

	// RVA: 0x19000A0 Offset: 0x19000A0 VA: 0x19000A0
	public DateTime GetFirstLeagueMatchDateForCountry(int associationId) { }

	// RVA: 0x19002CC Offset: 0x19002CC VA: 0x19002CC
	public List<Fixture> GetPromotionPlayoffUnplayedFixtures(int leagueID) { }

	// RVA: 0x190053C Offset: 0x190053C VA: 0x190053C
	public List<Fixture> GetAllPromotionPlayoffUnplayedFixtures(int leagueID) { }

	// RVA: 0x1900734 Offset: 0x1900734 VA: 0x1900734
	public List<Fixture> GetRelegationPlayoffUnplayedFixtures(int leagueID) { }

	// RVA: 0x19009A4 Offset: 0x19009A4 VA: 0x19009A4
	public List<Fixture> GetPromotionPlayoffPlayedLegs(int leagueID, short clubid) { }

	// RVA: 0x1900C3C Offset: 0x1900C3C VA: 0x1900C3C
	public List<Fixture> GetRelegationPlayoffPlayedLegs(int leagueID, short clubid) { }

	// RVA: 0x1900ED4 Offset: 0x1900ED4 VA: 0x1900ED4
	public List<Fixture> GetRelegationPlayoffFixturesForLeague(int leagueID) { }

	// RVA: 0x1901144 Offset: 0x1901144 VA: 0x1901144
	public List<Fixture> GetAllPlayedFixturesForLeague(int leagueID) { }

	// RVA: 0x19013A4 Offset: 0x19013A4 VA: 0x19013A4
	public void MoveMondayLeagueGames(List<short> clubList) { }

	// RVA: 0x1901BAC Offset: 0x1901BAC VA: 0x1901BAC
	public DateTime GetLastMatchDateForCountry(int countryID) { }

	// RVA: 0x1901D5C Offset: 0x1901D5C VA: 0x1901D5C
	public int DEBUG_GetScheduledGamesCount() { }

	// RVA: 0x1901E0C Offset: 0x1901E0C VA: 0x1901E0C
	public int DEBUG_GetUnplayedGamesCount() { }

	// RVA: 0x1901F54 Offset: 0x1901F54 VA: 0x1901F54
	public void RemoveUnplayedCupGames() { }

	// RVA: 0x190213C Offset: 0x190213C VA: 0x190213C
	public void RemoveUnplayedIntGames() { }

	// RVA: 0x1902324 Offset: 0x1902324 VA: 0x1902324
	public int GetNumberOfGamesForClub(short clubid, int competitionType) { }

	// RVA: 0x1902598 Offset: 0x1902598 VA: 0x1902598
	public void DebugSameDateFixtures() { }

	// RVA: 0x19029A8 Offset: 0x19029A8 VA: 0x19029A8
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE39D28 Offset: 0xE39D28 VA: 0xE39D28
