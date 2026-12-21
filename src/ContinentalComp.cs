using System;
using System.Collections.Generic;
using System.Linq;

public class ContinentalComp
{
	public static class ClubWorldCupMessageHandler
	{
		private const int ScheduleMessageMonth = 12;

		public static void TriggerDrawMessage(Turn turn, List<short> entrants)
		{
			throw null;
		}

		public static void TriggerScheduleMessageStartDecember(int month)
		{
			throw null;
		}

		private static Fixture GetManagedClubWorldSemiFixture(ContinentalComp competition, short managedClubId)
		{
			throw null;
		}

		public static void TriggerSemiFinalsMessage(ContinentalComp competition)
		{
			throw null;
		}

		public static void TriggerFinalMessage(Fixture finalFixture, ContinentalComp comp, int prizeMoney, bool managedClubWon)
		{
			throw null;
		}

		public static void TriggerNotInFinalMessage(Fixture finalFixture, ContinentalComp comp)
		{
			throw null;
		}

		private static short GetOpponentId(Turn turn, short managedClubId)
		{
			throw null;
		}
	}

	public class ClubCoefficientInfo
	{
		public short clubid;

		public int coeff;

		public ClubCoefficientInfo()
		{
			throw null;
		}
	}

	public class ContinentalFixtureDetails
	{
		public Fixture fix;

		public DateTime date;

		public ContinentalFixtureDetails()
		{
			throw null;
		}
	}

	public class ContinentalResultsList
	{
		public string compname;

		public int compid;

		public List<ContinentalFixtureDetails> fixtures;

		public ContinentalResultsList()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<short, short> _003C_003E9__47_0;

		public static Func<IGrouping<short, short>, bool> _003C_003E9__47_1;

		public static Func<IGrouping<short, short>, short> _003C_003E9__47_2;

		public static Func<short, short> _003C_003E9__47_3;

		public static Func<IGrouping<short, short>, bool> _003C_003E9__47_4;

		public static Func<IGrouping<short, short>, short> _003C_003E9__47_5;

		public static Func<short, byte> _003C_003E9__55_0;

		public static Func<short, short> _003C_003E9__55_1;

		public static Func<short, byte> _003C_003E9__55_2;

		public static Func<short, short> _003C_003E9__55_3;

		public static Func<short, byte> _003C_003E9__56_0;

		public static Func<short, short> _003C_003E9__56_1;

		public static Func<short, byte> _003C_003E9__60_0;

		public static Func<short, short> _003C_003E9__60_1;

		public static Func<short, byte> _003C_003E9__60_2;

		public static Func<short, short> _003C_003E9__60_3;

		public static Func<KeyValuePair<short, short>, short> _003C_003E9__62_0;

		public static Func<KeyValuePair<short, short>, short> _003C_003E9__62_1;

		public static Func<KeyValuePair<short, short>, short> _003C_003E9__62_2;

		public static Func<short, byte> _003C_003E9__65_0;

		public static Func<short, short> _003C_003E9__65_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal short _003CCreateGroups_003Eb__47_0(short x)
		{
			throw null;
		}

		internal bool _003CCreateGroups_003Eb__47_1(IGrouping<short, short> group)
		{
			throw null;
		}

		internal short _003CCreateGroups_003Eb__47_2(IGrouping<short, short> group)
		{
			throw null;
		}

		internal short _003CCreateGroups_003Eb__47_3(short x)
		{
			throw null;
		}

		internal bool _003CCreateGroups_003Eb__47_4(IGrouping<short, short> group)
		{
			throw null;
		}

		internal short _003CCreateGroups_003Eb__47_5(IGrouping<short, short> group)
		{
			throw null;
		}

		internal byte _003CGetClubFromLeaguePosition_003Eb__55_0(short x)
		{
			throw null;
		}

		internal short _003CGetClubFromLeaguePosition_003Eb__55_1(short x)
		{
			throw null;
		}

		internal byte _003CGetClubFromLeaguePosition_003Eb__55_2(short x)
		{
			throw null;
		}

		internal short _003CGetClubFromLeaguePosition_003Eb__55_3(short x)
		{
			throw null;
		}

		internal byte _003CGetNextBestLeagueClub_003Eb__56_0(short x)
		{
			throw null;
		}

		internal short _003CGetNextBestLeagueClub_003Eb__56_1(short x)
		{
			throw null;
		}

		internal byte _003CGetCupWinnerClub_003Eb__60_0(short x)
		{
			throw null;
		}

		internal short _003CGetCupWinnerClub_003Eb__60_1(short x)
		{
			throw null;
		}

		internal byte _003CGetCupWinnerClub_003Eb__60_2(short x)
		{
			throw null;
		}

		internal short _003CGetCupWinnerClub_003Eb__60_3(short x)
		{
			throw null;
		}

		internal short _003CPopulateGroupStageTeams_003Eb__62_0(KeyValuePair<short, short> i)
		{
			throw null;
		}

		internal short _003CPopulateGroupStageTeams_003Eb__62_1(KeyValuePair<short, short> i)
		{
			throw null;
		}

		internal short _003CPopulateGroupStageTeams_003Eb__62_2(KeyValuePair<short, short> x)
		{
			throw null;
		}

		internal byte _003CPopulateELGroupStageAutomaticClubs_003Eb__65_0(short x)
		{
			throw null;
		}

		internal short _003CPopulateELGroupStageAutomaticClubs_003Eb__65_1(short x)
		{
			throw null;
		}
	}

	private const int HostCountryID = 186;

	private const int WeekNumToScheduleSemiForEurope = 18;

	private const int WeekNumToScheduleSemiForAmericas = 44;

	private const int WeekNumToScheduleSemiForAsia = 36;

	private const int DaysBetweenClubWorldCupSemiAndFinal = 2;

	private static List<short> topEuropeTeams;

	private static List<short> topAsianTeams;

	private static List<short> topSouthAmericanTeams;

	private static List<short> topNorthAmericanTeams;

	private static bool topTeamsInitialised;

	public ContinentalCompStatus Status;

	public int CurrentCupTurnID;

	public string SeasonID;

	public int competitionid;

	public string name;

	public List<int> continents;

	public int numclubs;

	public List<short> clubs;

	public List<int> stadiums;

	public int startmonth;

	public List<ContinentalCompAssocInfo> associations;

	public List<CupGroup> groups;

	public int numgroups;

	public Cup cup;

	public Cup qualifiers;

	public List<short> playoffAutoQualifyClubs;

	public Dictionary<int, int> matchban;

	public ContinentalWinnersQualifyStatus WinnerQualifyStatus;

	public int CurrentQualiferTurnID;

	public Dictionary<short, short> Honours;

	public List<ContinentalRound> qualifiersConfig;

	public List<ContinentalRound> groupStageConfig;

	public List<ContinentalRound> knockoutConfig;

	public string LogoFilename;

	private void CreateClubWorldCup(string seasonId)
	{
		throw null;
	}

	private static void PostWorldSemiStage(ContinentalComp comp, Fixture fixture)
	{
		throw null;
	}

	private DateTime GetSemiFinalDateForClubWorldCup()
	{
		throw null;
	}

	private short GetWinnerFromSeason(ContinentalCompetitionID competition, string seasonID)
	{
		throw null;
	}

	private static void LoadTopFutureClubs()
	{
		throw null;
	}

	public static bool IsClubLikelyInvolvedInClubWorldCup(short clubId)
	{
		throw null;
	}

	public void LoadNamePack(string nameString, string logoFileUrl)
	{
		throw null;
	}

	public void LoadCupHonors(List<short> honours, int competitionID)
	{
		throw null;
	}

	public void Reset()
	{
		throw null;
	}

	public List<int> BuildAllPlayersList()
	{
		throw null;
	}

	public void CreateCompetition(string seasonid)
	{
		throw null;
	}

	public void ReadContinentalStructure()
	{
		throw null;
	}

	public static void CreateGroups(ContinentalComp comp, string seasonid, int previousWinnerID)
	{
		throw null;
	}

	public void CreateEuropaLeagueQualifiers(string seasonid)
	{
		throw null;
	}

	public void CreateChampionsLeagueQualifiers(string seasonid)
	{
		throw null;
	}

	public void CreateCopaLibGroupStage(string seasonid)
	{
		throw null;
	}

	public void CreateCopaSubAmericaStage(string seasonid)
	{
		throw null;
	}

	public void CreateNorthAmericanChampionshipGroupStages(string seasonid)
	{
		throw null;
	}

	public void CreateAsianChampionshipGroupStages(string seasonid)
	{
		throw null;
	}

	private void CreateEuropeanSuperCup(string seasonId)
	{
		throw null;
	}

	private short GetClubFromLeaguePosition(int countryID, int position)
	{
		throw null;
	}

	private short GetNextBestLeagueClub(int countryID, int position)
	{
		throw null;
	}

	public bool IsClubAlreadyIncluded(short clubId)
	{
		throw null;
	}

	private short GetNextBestClub(int countryID, List<short> orderedClubs, int nextPos = 0)
	{
		throw null;
	}

	private short GetBackupClub()
	{
		throw null;
	}

	private short GetCupWinnerClub(int countryID, int position)
	{
		throw null;
	}

	public void PopulateCLGroupStageAutomaticClubs(string seasonid)
	{
		throw null;
	}

	public void PopulateGroupStageTeams(string seasonid, Dictionary<string, byte> countries)
	{
		throw null;
	}

	public void PopulateCopaLibGroupClubs(string seasonid)
	{
		throw null;
	}

	public void PopulateCopaSubClubs(string seasonid)
	{
		throw null;
	}

	public void PopulateELGroupStageAutomaticClubs(string seasonid)
	{
		throw null;
	}

	public static void CreateCopaSubAmericaKnockoutCup(ContinentalComp comp, string seasonid)
	{
		throw null;
	}

	public static List<List<short>> CreatePots(List<short> clubids)
	{
		throw null;
	}

	public static List<List<short>> CreatePots(List<short> clubids, int numPots, int seededTeam)
	{
		throw null;
	}

	public static int FindClubInTurn(Turn turn, int clubid)
	{
		throw null;
	}

	public static void DrawNextRoundIfDueDayArrived()
	{
		throw null;
	}

	public static void ProgressCompetitionIfRequired()
	{
		throw null;
	}

	public static void DrawCupFromGroups(int compid)
	{
		throw null;
	}

	public static bool GroupGamesFinished(int compid)
	{
		throw null;
	}

	public static void PostFixture(Fixture fix, DateTime fixturetime)
	{
		throw null;
	}

	public static void DrawNextRound(int compid, string seasonid, int currentturnid)
	{
		throw null;
	}

	public void DrawPlayoffRound(string seasonid)
	{
		throw null;
	}

	private void AddAutoPlayoffClubs()
	{
		throw null;
	}

	public static List<int> GetCompList(int continentId)
	{
		throw null;
	}

	public static string GetName(int compid)
	{
		throw null;
	}

	public static int GetCompetitionForClub(short clubid)
	{
		throw null;
	}

	public static void UpdateGroupLeagueTables(int compid)
	{
		throw null;
	}

	public static void RefreshScheduleAfterGameLoad()
	{
		throw null;
	}

	public static bool IsCompetitionEuropean(ContinentalComp comp)
	{
		throw null;
	}

	public static ContinentalSecondLegDetails IsContinentalSecondLeg(Fixture fixture)
	{
		throw null;
	}

	public List<Turn> GetAllPlayedTurns()
	{
		throw null;
	}

	public ContinentalCompStatus GetFixtureCompStage(Fixture fixture)
	{
		throw null;
	}

	public bool IsFixtureFinal(Fixture fixture)
	{
		throw null;
	}

	private bool IsFixtureInTurnList(Fixture fixture, List<Turn> turnList)
	{
		throw null;
	}

	public string GetRoundName()
	{
		throw null;
	}

	internal void AddTeamOfTheYear(BestTeamDictionary bestTeam)
	{
		throw null;
	}

	public static PlayerForBestTeamList GetTeamOfTheYearAwards(string SeasonId, int competitionId)
	{
		throw null;
	}

	public static string GetLastWinnerClubName(int compID)
	{
		throw null;
	}

	public static short GetLastWinnerClubID(int compID)
	{
		throw null;
	}

	public static string GetContinentName(int compID)
	{
		throw null;
	}

	public static void RemoveInvalidCompetitions()
	{
		throw null;
	}

	public ContinentalComp()
	{
		throw null;
	}
}
