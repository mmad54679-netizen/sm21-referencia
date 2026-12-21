using System.Collections.Generic;
using SQLite4Unity3d;

public class RatingBandingGroupTbl : DataServiceTbl
{
	private RatingBandRec _ratingBandRec;

	public RatingBandingGroupTbl(SQLiteConnection _dbConnection)
	{
		throw null;
	}

	public void CreateTable()
	{
		throw null;
	}

	public IEnumerable<RatingBandRec> GetItems()
	{
		throw null;
	}

	public List<RatingBandingGroup> GetHistory()
	{
		throw null;
	}

	public void Add(RatingBandingGroup ratingBandingGroup, short clubID, bool isOriginal)
	{
		throw null;
	}
}
