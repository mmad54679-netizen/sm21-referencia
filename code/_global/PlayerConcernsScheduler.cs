// namespace: (global)
// kind: class
// source: dump.cs lines 489089-489132

public class PlayerConcernsScheduler // TypeDefIndex: 9539
{
	// Fields
	public ConcernsTriggerSquadStatus concernsTriggerSquadStatus; // 0x10
	public ConcernsTriggerGameTime concernsTriggerGameTime; // 0x18
	public ConcernsTriggerClubStatus concernsTriggerClubStatus; // 0x20
	public ConcernsTriggerContractWage concernsTriggerContractWage; // 0x28
	public ConcernsTriggerClubResults concernsTriggerClubResults; // 0x30
	public ConcernsTriggerPlayerForm concernsTriggerPlayerForm; // 0x38
	public ConcernsTriggerColourCode concernsTriggerColourCode; // 0x40
	public ConcernsTriggerPlayerPromises concernsTriggerPlayerPromises; // 0x48
	public Dictionary<ConcernType, ConcernsTrigger> triggers; // 0x50

	// Properties
	public static PlayerConcernsScheduler Instance { get; }

	// Methods

	// RVA: 0x146937C Offset: 0x146937C VA: 0x146937C
	public static PlayerConcernsScheduler get_Instance() { }

	// RVA: 0x14693F0 Offset: 0x14693F0 VA: 0x14693F0
	public void .ctor() { }

	// RVA: 0x1469540 Offset: 0x1469540 VA: 0x1469540
	public void SetupTriggers() { }

	// RVA: 0x1469660 Offset: 0x1469660 VA: 0x1469660
	public void Process() { }

	// RVA: 0x1469848 Offset: 0x1469848 VA: 0x1469848
	public void ForceConcernCheckForClubs(ConcernType concernTrigger, List<short> clubIDs) { }

	// RVA: 0x1469A84 Offset: 0x1469A84 VA: 0x1469A84
	public void ForceFullConcernsCheckNow(ConcernType concernTrigger) { }

	// RVA: 0x1469B9C Offset: 0x1469B9C VA: 0x1469B9C
	public void AddToPriorityQueue(ConcernType concernTrigger, List<short> clubIDs, Nullable<DateTime> runDate) { }

	// RVA: 0x1469CB8 Offset: 0x1469CB8 VA: 0x1469CB8
	public void AddToPriorityQueue(ConcernType concernTrigger, short clubID, Nullable<DateTime> runDate) { }
}

// Namespace: 
