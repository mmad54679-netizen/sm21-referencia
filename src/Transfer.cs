using System;

[Serializable]
public class Transfer
{
	private short _003CClubIDOld_003Ek__BackingField;

	private short _003CClubIDNew_003Ek__BackingField;

	private int _003CPlayersIn_003Ek__BackingField;

	private int _003CAmount_003Ek__BackingField;

	private string _003CSeasonId_003Ek__BackingField;

	private DateTime _003CDate_003Ek__BackingField;

	private DateTime _003CLoanEndDate_003Ek__BackingField;

	private bool _003CToAddToSQL_003Ek__BackingField;

	public short ClubIDOld
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public short ClubIDNew
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public int PlayersIn
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public int Amount
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public string SeasonId
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public DateTime Date
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public DateTime LoanEndDate
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public bool ToAddToSQL
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public Transfer()
	{
		throw null;
	}

	public Transfer(Transfer existingTransfer)
	{
		throw null;
	}

	public Transfer(PendingTransfer pendingTransfer)
	{
		throw null;
	}

	public Transfer(TransferHistoryRec transferSQL)
	{
		throw null;
	}

	public bool IsPaidTransfer()
	{
		throw null;
	}

	public void PersistSQL()
	{
		throw null;
	}
}
