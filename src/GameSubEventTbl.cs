using System.Collections.Generic;
using SQLite4Unity3d;

public class GameSubEventTbl : DataServiceTbl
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

	public GameSubEventTbl(SQLiteConnection _dbConnection)
	{
		throw null;
	}

	public void CreateTable()
	{
		throw null;
	}

	public void AddItem(GameSubEventRec _Record)
	{
		throw null;
	}

	public IEnumerable<GameSubEventRec> GetAllForFixture(int _fixtureId)
	{
		throw null;
	}

	public void Add(List<Sub> _sub, int _fixtureID, int _competitionid)
	{
		throw null;
	}

	public void Restore(List<Sub> _sub, int _fixtureID)
	{
		throw null;
	}

	public void RemoveAllForCompetitionId(int _competitionid)
	{
		throw null;
	}
}
