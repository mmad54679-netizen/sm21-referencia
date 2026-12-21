using System;
using System.Collections.Generic;

[Serializable]
public class ChosenLeague
{
	public struct ChangeFixtureDayInfo
	{
		public int Offset;

		public bool NeedDiffDay;

		public int KickOffHour;
	}

	public struct ClubValue
	{
		public short ClubID;

		public int Value;
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<LeagueWeekNumInfo, byte> _003C_003E9__52_0;

		public static Func<LeagueWeekNumInfo, WeekNumType> _003C_003E9__52_1;

		public static Func<int, bool> _003C_003E9__56_0;

		public static Func<KeyValuePair<short, double>, double> _003C_003E9__72_0;

		public static Func<KeyValuePair<short, double>, short> _003C_003E9__72_1;

		public static Func<KeyValuePair<short, double>, double> _003C_003E9__72_2;

		public static Func<ClubRating, byte> _003C_003E9__82_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal byte _003CReadLeagueDatesData_003Eb__52_0(LeagueWeekNumInfo x)
		{
			throw null;
		}

		internal WeekNumType _003CReadLeagueDatesData_003Eb__52_1(LeagueWeekNumInfo x)
		{
			throw null;
		}

		internal bool _003CBuildAllGkList_003Eb__56_0(int x)
		{
			throw null;
		}

		internal double _003CGetClubsByProfits_003Eb__72_0(KeyValuePair<short, double> kpv)
		{
			throw null;
		}

		internal short _003CGetClubsByProfits_003Eb__72_1(KeyValuePair<short, double> kpv)
		{
			throw null;
		}

		internal double _003CGetClubsByProfits_003Eb__72_2(KeyValuePair<short, double> kpv)
		{
			throw null;
		}

		internal byte _003CGeneratePredictedLeagueStandings_003Eb__82_0(ClubRating s)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass55_0
	{
		public DateTime startDate;

		public Func<int, bool> _003C_003E9__0;

		public _003C_003Ec__DisplayClass55_0()
		{
			throw null;
		}

		internal bool _003CBuildU23PlayersList_003Eb__0(int x)
		{
			throw null;
		}
	}

	private short _003CLeagueDataID_003Ek__BackingField;

	private short[] _003CClubID_003Ek__BackingField;

	private byte[] _003CClubIX_003Ek__BackingField;

	private List<LeagueWeekNumInfo> _003CAllLeagueFixtureDates_003Ek__BackingField;

	private byte[] _003CGamesPld_003Ek__BackingField;

	private byte[] _003CGamesWon_003Ek__BackingField;

	private byte[] _003CGamesDrawn_003Ek__BackingField;

	private short[] _003CGoalsFor_003Ek__BackingField;

	private short[] _003CGoalsAgainst_003Ek__BackingField;

	private string[] _003CForm_003Ek__BackingField;

	private List<ClubRating> _003CPredictedStandings_003Ek__BackingField;

	public short AssocID
	{
		get
		{
			throw null;
		}
	}

	public short LeagueDataID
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

	public byte Division
	{
		get
		{
			throw null;
		}
	}

	public byte NumClubs
	{
		get
		{
			throw null;
		}
	}

	public short[] ClubID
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

	public byte[] ClubIX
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

	public List<LeagueWeekNumInfo> AllLeagueFixtureDates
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

	public byte[] GamesPld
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

	public byte[] GamesWon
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

	public byte[] GamesDrawn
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

	public short[] GoalsFor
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

	public short[] GoalsAgainst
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

	public string[] Form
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

	public List<ClubRating> PredictedStandings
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

	public ChosenLeague()
	{
		throw null;
	}

	public static void Init(int leagueIndex, DateTime startdate, bool useInitialClubIDs, string seasonID)
	{
		throw null;
	}

	private static void ReadLeagueDatesData(int leagueDataID, ChosenLeague _chosenLeague, int NumDates)
	{
		throw null;
	}

	public static void SortLeagueTables(ChosenLeague _chosenLeague)
	{
		throw null;
	}

	public List<int> BuildAllPlayersList()
	{
		throw null;
	}

	public List<int> BuildU23PlayersList()
	{
		throw null;
	}

	public List<int> BuildAllGkList()
	{
		throw null;
	}

	private static void CreatePromotionPlayoffGames(LeagueData leagueData, ChosenLeague _chosenLeague, int numfix4turn, DateTime fixdate)
	{
		throw null;
	}

	private static void CreateRelegationPlayoffGames(LeagueData leagueData, ChosenLeague _chosenLeague, int numfix4turn, DateTime fixdate)
	{
		throw null;
	}

	public static short GetPromotionPlayoffAggWinner(Fixture _Fixture)
	{
		throw null;
	}

	public static short GetRelegationPlayoffAggLoser(Fixture _Fixture)
	{
		throw null;
	}

	public static ChangeFixtureDayInfo ChangeFixtureDay(string countryCode, int numSatFix, int numSunFix, int numMonFix)
	{
		throw null;
	}

	public static short GetCurrentTopClub(int leagueID)
	{
		throw null;
	}

	public short GetClubAtPos(int pos)
	{
		throw null;
	}

	public int GetLeaguePositionOfClub(short clubID)
	{
		throw null;
	}

	public int GetNumGamesPlayed(short clubID)
	{
		throw null;
	}

	public int GetClubIDIndex(short clubID)
	{
		throw null;
	}

	public string GetClubForm(short clubID)
	{
		throw null;
	}

	public int GetPointsFromLast6Games(short clubID)
	{
		throw null;
	}

	public int GetPointsFromLast6Games(string form)
	{
		throw null;
	}

	public static LeagueFinances GetClubsByProfits(int leagueID)
	{
		throw null;
	}

	public static List<short> GetClubsByValue(int leagueID)
	{
		throw null;
	}

	public static short GetAverageClubReputation(int leagueId)
	{
		throw null;
	}

	public static short GetNumTeams(int leagueId)
	{
		throw null;
	}

	public static List<short> GetPromotionPlayoffTeams(int leagueId)
	{
		throw null;
	}

	public static List<short> GetRelegationPlayoffTeams(int leagueId)
	{
		throw null;
	}

	internal void AddTeamOfTheYear(BestTeamDictionary bestTeam)
	{
		throw null;
	}

	internal void AddTeamOfTheMonth(int month, BestTeamDictionary bestTeam)
	{
		throw null;
	}

	internal PlayerForBestTeamList GetTeamOfTheYearAwards(string SeasonId)
	{
		throw null;
	}

	internal PlayerForBestTeamList GetTeamOfTheMonthAwards(string SeasonId, int month)
	{
		throw null;
	}

	internal void GeneratePredictedLeagueStandings()
	{
		throw null;
	}

	internal int GetPredictedLeaguePosition(short clubID)
	{
		throw null;
	}
}
