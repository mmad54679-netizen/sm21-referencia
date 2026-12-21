using System;
using System.Collections.Generic;
using SQLite4Unity3d;

public class GameInjuryEventTbl : DataServiceTbl
{
	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public int _fixtureId;

		public _003C_003Ec__DisplayClass3_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public int _competitionid;

		public _003C_003Ec__DisplayClass6_0()
		{
			throw null;
		}
	}

	public GameInjuryEventTbl(SQLiteConnection _dbConnection)
	{
		throw null;
	}

	public void CreateTable()
	{
		throw null;
	}

	public void AddItem(GameInjuryEventRec _Record)
	{
		throw null;
	}

	public IEnumerable<GameInjuryEventRec> GetAllForFixture(int _fixtureId)
	{
		throw null;
	}

	public void Add(List<Injury> _injury, int _fixtureID, int _competitionid, DateTime matchDate)
	{
		throw null;
	}

	public void Restore(List<Injury> _injury, int _fixtureID)
	{
		throw null;
	}

	public void RemoveAllForCompetitionId(int _competitionid)
	{
		throw null;
	}
}
