using System.Collections.Generic;
using SQLite4Unity3d;

public class GameDisciplinaryEventTbl : DataServiceTbl
{
	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public int _fixtureId;

		public _003C_003Ec__DisplayClass3_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public int _competitionid;

		public _003C_003Ec__DisplayClass4_0()
		{
			throw null;
		}
	}

	public GameDisciplinaryEventTbl(SQLiteConnection _dbConnection)
	{
		throw null;
	}

	public void CreateTable()
	{
		throw null;
	}

	public void AddItem(GameDisciplinaryEventRec _Record)
	{
		throw null;
	}

	public IEnumerable<GameDisciplinaryEventRec> GetAllForFixture(int _fixtureId)
	{
		throw null;
	}

	public void RemoveAllForCompetitionId(int _competitionid)
	{
		throw null;
	}

	public void Add(List<GameEvent> _yellow, List<GameEvent> _red, int _fixtureID, int _competitionid)
	{
		throw null;
	}

	public void Restore(List<GameEvent> _yellow, List<GameEvent> _red, int _fixtureID)
	{
		throw null;
	}
}
