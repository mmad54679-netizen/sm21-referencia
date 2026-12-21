using System;
using System.Collections.Generic;
using SQLite4Unity3d;

public class PlayerAwardTbl : DataServiceTbl
{
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public int playerId;

		public string seasonId;

		public _003C_003Ec__DisplayClass5_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public int competitionId;

		public int competitionType;

		public string seasonId;

		public _003C_003Ec__DisplayClass6_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public int competitionId;

		public int competitionType;

		public string seasonId;

		public int month;

		public _003C_003Ec__DisplayClass7_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public AwardType award;

		public string seasonId;

		public _003C_003Ec__DisplayClass8_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public AwardType award;

		public string seasonId;

		public int leagueId;

		public _003C_003Ec__DisplayClass9_0()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<PlayerAwardRec, PlayerAwardContainer> _003C_003E9__10_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal PlayerAwardContainer _003CToList_003Eb__10_0(PlayerAwardRec awardRec)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public string seasonId;

		public _003C_003Ec__DisplayClass12_0()
		{
			throw null;
		}
	}

	public PlayerAwardTbl(SQLiteConnection _dbConnection)
	{
		throw null;
	}

	public void CreateTable()
	{
		throw null;
	}

	public void AddItem(PlayerAwardRec _Record)
	{
		throw null;
	}

	public void AddMonthAward(int playerID, AwardType type, int month, int competitionType, int competitionID)
	{
		throw null;
	}

	public void AddSeasonAward(int playerID, AwardType type, int _CompetitionType, int _CompetitionId, float AvgRating, short Goals, short CleanSheets)
	{
		throw null;
	}

	public List<PlayerAwardContainer> GetCurrentSeasonAwards(int playerId, string seasonId)
	{
		throw null;
	}

	public List<PlayerAwardContainer> GetLeagueSeasonAwards(int competitionId, int competitionType, string seasonId)
	{
		throw null;
	}

	public List<PlayerAwardContainer> GetLeagueMonthAwards(int competitionId, int competitionType, string seasonId, int month)
	{
		throw null;
	}

	public AwardsContainerList GetSeasonAward(AwardType award, string seasonId)
	{
		throw null;
	}

	public AwardsContainerList GetLeagueSeasonAward(AwardType award, string seasonId, int leagueId)
	{
		throw null;
	}

	private static List<PlayerAwardContainer> ToList(IEnumerable<PlayerAwardRec> list)
	{
		throw null;
	}

	private static AwardsContainerList ToList50(IEnumerable<PlayerAwardRec> list)
	{
		throw null;
	}

	public AwardsContainerList LastSeasonsAwardWinners(string seasonId)
	{
		throw null;
	}

	public void RemoveRunnersUp()
	{
		throw null;
	}
}
