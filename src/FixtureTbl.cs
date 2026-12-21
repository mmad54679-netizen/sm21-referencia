using System;
using System.Collections.Generic;
using SQLite4Unity3d;

public class FixtureTbl : DataServiceTbl
{
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public int _competitionid;

		public _003C_003Ec__DisplayClass4_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public DateTime _time;

		public _003C_003Ec__DisplayClass5_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public short _ClubId;

		public _003C_003Ec__DisplayClass6_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public DateTime _time;

		public _003C_003Ec__DisplayClass7_0()
		{
			throw null;
		}
	}

	private FixtureRec fixtureRec;

	public FixtureTbl(SQLiteConnection _dbConnection)
	{
		throw null;
	}

	public void CreateTable()
	{
		throw null;
	}

	public int AddItem(Fixture _Fixture)
	{
		throw null;
	}

	public void RemoveAllForCompetitionId(int _competitionid)
	{
		throw null;
	}

	public IEnumerable<FixtureRec> GetFixtureRecsForDate(DateTime _time)
	{
		throw null;
	}

	public IEnumerable<FixtureRec> GetFixtureRecsForClub(short _ClubId)
	{
		throw null;
	}

	public int GetFixtureRecIdForFixture(DateTime _time, int _competitionid, short _homeClubId, short _awayClubId)
	{
		throw null;
	}
}
