using SQLite4Unity3d;

public class BestTeamAwardTbl : DataServiceTbl
{
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public string seasonId;

		public int _CompetitionId;

		public int _CompetitionType;

		public _003C_003Ec__DisplayClass4_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public string seasonId;

		public int _Month;

		public int _CompetitionId;

		public int _CompetitionType;

		public _003C_003Ec__DisplayClass5_0()
		{
			throw null;
		}
	}

	public BestTeamAwardTbl(SQLiteConnection _dbConnection)
	{
		throw null;
	}

	public void CreateTable()
	{
		throw null;
	}

	public void AddSeason(string _SeasonId, int _CompetitionId, int _CompetitionType, BestTeamDictionary _Team)
	{
		throw null;
	}

	public void Add(string _SeasonId, int _Month, int _CompetitionId, int _CompetitionType, BestTeamDictionary _Team)
	{
		throw null;
	}

	public PlayerForBestTeamList SeasonAwards(string seasonId, int _CompetitionId, int _CompetitionType)
	{
		throw null;
	}

	public PlayerForBestTeamList MonthAwards(string seasonId, int _Month, int _CompetitionId, int _CompetitionType)
	{
		throw null;
	}
}
