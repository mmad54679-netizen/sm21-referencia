using System;
using System.Collections.Generic;

public class PendingTransferList
{
	private List<PendingTransfer> _003Clist_003Ek__BackingField;

	public List<PendingTransfer> list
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

	public void Add(PendingTransfer pendingTransfer)
	{
		throw null;
	}

	internal void AddPendingTransfer(short clubFromID, short clubToID, int playerId, int amount, DateTime date, ContractInfo contract)
	{
		throw null;
	}

	internal void Process(DateTime timestamp)
	{
		throw null;
	}

	public PendingTransfer getPendingTransfer(int playerId)
	{
		throw null;
	}

	public void deletePendingTransfer(int listIdx)
	{
		throw null;
	}

	public void removePendingTransfer(int playerId)
	{
		throw null;
	}

	public PendingTransferList()
	{
		throw null;
	}
}
