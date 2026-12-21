// namespace: (global)
// kind: class
// source: dump.cs lines 475514-475543

public static class ContinentalComp.ClubWorldCupMessageHandler // TypeDefIndex: 9257
{
	// Fields
	private const int ScheduleMessageMonth = 12;

	// Methods

	// RVA: 0x172716C Offset: 0x172716C VA: 0x172716C
	public static void TriggerDrawMessage(Turn turn, List<short> entrants) { }

	// RVA: 0x1727374 Offset: 0x1727374 VA: 0x1727374
	public static void TriggerScheduleMessageStartDecember(int month) { }

	// RVA: 0x172751C Offset: 0x172751C VA: 0x172751C
	private static Fixture GetManagedClubWorldSemiFixture(ContinentalComp competition, short managedClubId) { }

	// RVA: 0x1727658 Offset: 0x1727658 VA: 0x1727658
	public static void TriggerSemiFinalsMessage(ContinentalComp competition) { }

	// RVA: 0x1727818 Offset: 0x1727818 VA: 0x1727818
	public static void TriggerFinalMessage(Fixture finalFixture, ContinentalComp comp, int prizeMoney, bool managedClubWon) { }

	// RVA: 0x172784C Offset: 0x172784C VA: 0x172784C
	public static void TriggerNotInFinalMessage(Fixture finalFixture, ContinentalComp comp) { }

	// RVA: 0x1727284 Offset: 0x1727284 VA: 0x1727284
	private static short GetOpponentId(Turn turn, short managedClubId) { }
}

// Namespace: 
