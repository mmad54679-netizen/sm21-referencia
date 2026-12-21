using System.Collections.Generic;
using SQLite4Unity3d;

public class TransferProfileTbl : DataServiceTbl
{
	private TransferProfileRec _transferProfileRec;

	public TransferProfileTbl(SQLiteConnection _dbConnection)
	{
		throw null;
	}

	public void CreateTable()
	{
		throw null;
	}

	public void Add(TransferProfileData profile, short clubId, bool isOriginal)
	{
		throw null;
	}

	public IEnumerable<TransferProfileRec> GetItems()
	{
		throw null;
	}

	public List<TransferProfile> GetHistory()
	{
		throw null;
	}

	public void AddItem(TransferProfile _Record)
	{
		throw null;
	}
}
