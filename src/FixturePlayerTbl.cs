using System.Collections.Generic;
using SQLite4Unity3d;

public class FixturePlayerTbl : DataServiceTbl
{
	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public int _fixtureId;

		public short _clubId;

		public _003C_003Ec__DisplayClass3_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public int _fixtureId;

		public int _PlayerId;

		public _003C_003Ec__DisplayClass4_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public int _competitionid;

		public _003C_003Ec__DisplayClass5_0()
		{
			throw null;
		}
	}

	public FixturePlayerTbl(SQLiteConnection _dbConnection)
	{
		throw null;
	}

	public void CreateTable()
	{
		throw null;
	}

	public void AddItem(FixturePlayerRec _Record)
	{
		throw null;
	}

	public IEnumerable<FixturePlayerRec> GetPlayerRecsForFixtureClub(int _fixtureId, short _clubId)
	{
		throw null;
	}

	public IEnumerable<FixturePlayerRec> GetPlayerRecForFixture(int _fixtureId, int _PlayerId)
	{
		throw null;
	}

	public void RemoveAllForCompetitionId(int _competitionid)
	{
		throw null;
	}
}
