using System;
using System.Collections.Generic;

public class PlayerConcernsScheduler
{
	public ConcernsTriggerSquadStatus concernsTriggerSquadStatus;

	public ConcernsTriggerGameTime concernsTriggerGameTime;

	public ConcernsTriggerClubStatus concernsTriggerClubStatus;

	public ConcernsTriggerContractWage concernsTriggerContractWage;

	public ConcernsTriggerClubResults concernsTriggerClubResults;

	public ConcernsTriggerPlayerForm concernsTriggerPlayerForm;

	public ConcernsTriggerColourCode concernsTriggerColourCode;

	public ConcernsTriggerPlayerPromises concernsTriggerPlayerPromises;

	public Dictionary<ConcernType, ConcernsTrigger> triggers;

	public static PlayerConcernsScheduler Instance
	{
		get
		{
			throw null;
		}
	}

	public PlayerConcernsScheduler()
	{
		throw null;
	}

	public void SetupTriggers()
	{
		throw null;
	}

	public void Process()
	{
		throw null;
	}

	public void ForceConcernCheckForClubs(ConcernType concernTrigger, List<short> clubIDs)
	{
		throw null;
	}

	public void ForceFullConcernsCheckNow(ConcernType concernTrigger)
	{
		throw null;
	}

	public void AddToPriorityQueue(ConcernType concernTrigger, List<short> clubIDs, DateTime? runDate = null)
	{
		throw null;
	}

	public void AddToPriorityQueue(ConcernType concernTrigger, short clubID, DateTime? runDate = null)
	{
		throw null;
	}
}
