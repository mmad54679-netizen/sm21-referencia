using System.Collections.Generic;
using SQLite4Unity3d;

public class TransferHistoryTbl : DataServiceTbl
{
	private TransferHistoryRec _transferHistoryRec;

	public TransferHistoryTbl(SQLiteConnection _dbConnection)
	{
		throw null;
	}

	public void CreateTable()
	{
		throw null;
	}

	public IEnumerable<TransferHistoryRec> GetItems()
	{
		throw null;
	}

	public List<Transfer> GetHistory()
	{
		throw null;
	}

	public List<Transfer> GetHistoryForSeason(string seasonId)
	{
		throw null;
	}

	public List<Transfer> GetHistoryForPlayer(int PlayerId)
	{
		throw null;
	}

	public void AddItem(Transfer _Record)
	{
		throw null;
	}
}
