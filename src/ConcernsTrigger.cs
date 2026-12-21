using System;
using System.Collections.Generic;

public abstract class ConcernsTrigger : IPlayerConcernDebug
{
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public short clubID;

		public DateTime runDate;

		public _003C_003Ec__DisplayClass10_0()
		{
			throw null;
		}

		internal bool _003CAddToPriorityQueue_003Eb__0(ConcernsQueueJob x)
		{
			throw null;
		}
	}

	public DateTime dateLastTriggered;

	public int queueDailyProcessNum;

	public List<short> clubIdQueue;

	public List<ConcernsQueueJob> clubIdPriorityQueue;

	protected abstract bool IsTriggerPoint();

	protected abstract void ProcessTriggerPoint();

	public abstract void RunConcernChecks(short clubID);

	public abstract ConcernType GetConcernType();

	public void IfTriggerPointThenProcess()
	{
		throw null;
	}

	public void ForceConcernsCheck()
	{
		throw null;
	}

	public void AddToPriorityQueue(short clubID, DateTime runDate)
	{
		throw null;
	}

	public void ProcessPriorityQueue()
	{
		throw null;
	}

	protected void AddToQueue(List<short> clubIDs, int daysToProcess, bool shuffle = true)
	{
		throw null;
	}

	public void ProcessQueue()
	{
		throw null;
	}

	protected ConcernsTrigger()
	{
		throw null;
	}
}
