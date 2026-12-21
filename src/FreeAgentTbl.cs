using System.Collections.Generic;
using SQLite4Unity3d;

public class FreeAgentTbl : DataServiceTbl
{
	private FreeAgentRec _freeAgentRec;

	private RecordManager recordManager;

	public FreeAgentTbl(SQLiteConnection _dbConnection)
	{
		throw null;
	}

	public void CreateTable()
	{
		throw null;
	}

	public IEnumerable<FreeAgentRec> GetItems()
	{
		throw null;
	}

	public Dictionary<int, FreeAgent> Restore()
	{
		throw null;
	}

	public void AddItem(int playerId)
	{
		throw null;
	}

	public void ModifyItem(int playerId)
	{
		throw null;
	}

	public void DeleteItem(int playerId)
	{
		throw null;
	}

	public void Persist(Dictionary<int, FreeAgent> freeAgents)
	{
		throw null;
	}
}
