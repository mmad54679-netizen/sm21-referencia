// namespace: (global)
// kind: class
// source: dump.cs lines 488633-488689

public class PlayerConcernPlayerFormExtra : PlayerConcernPlayerForm // TypeDefIndex: 9531
{
	// Fields
	private const int MinDaysBetweenLevelChange = 28;
	private const int MinMinutesForAppearance = 10;
	private const int NumDaysPreviousFixtures = -31;
	[CompilerGeneratedAttribute] // RVA: 0xE41DB8 Offset: 0xE41DB8 VA: 0xE41DB8
	private GameDaysElapsedShort <LastLevelChange>k__BackingField; // 0x18

	// Properties
	public GameDaysElapsedShort LastLevelChange { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE53474 Offset: 0xE53474 VA: 0xE53474
	// RVA: 0x16F46BC Offset: 0x16F46BC VA: 0x16F46BC
	public GameDaysElapsedShort get_LastLevelChange() { }

	[CompilerGeneratedAttribute] // RVA: 0xE53484 Offset: 0xE53484 VA: 0xE53484
	// RVA: 0x16F46C4 Offset: 0x16F46C4 VA: 0x16F46C4
	public void set_LastLevelChange(GameDaysElapsedShort value) { }

	// RVA: 0x16F46CC Offset: 0x16F46CC VA: 0x16F46CC
	public static List<Fixture> GetFixturesForChecks(short clubID) { }

	// RVA: 0x16F4770 Offset: 0x16F4770 VA: 0x16F4770
	public void Process(int playerID, List<Fixture> fixtureList) { }

	// RVA: 0x16F4864 Offset: 0x16F4864 VA: 0x16F4864
	private PlayerConcernSummary GetHappinessFromFixtures(int playerID, List<Fixture> fixtureList) { }

	// RVA: 0x16F48BC Offset: 0x16F48BC VA: 0x16F48BC
	private float GetAveragePerformanceFromFixtures(int playerID, List<Fixture> fixtureList) { }

	// RVA: 0x16F4A34 Offset: 0x16F4A34 VA: 0x16F4A34 Slot: 12
	protected override bool WasRecentHappinessLevelIncrease() { }

	// RVA: 0x16F4AD8 Offset: 0x16F4AD8 VA: 0x16F4AD8 Slot: 13
	protected override bool WasRecentConcernLevelIncrease() { }

	// RVA: 0x16F4B80 Offset: 0x16F4B80 VA: 0x16F4B80 Slot: 14
	protected override void UpdateLastLevelChange() { }

	// RVA: 0x16F481C Offset: 0x16F481C VA: 0x16F481C
	protected void Debug(int playerID, List<Fixture> fixtureList) { }

	// RVA: 0x16F4C24 Offset: 0x16F4C24 VA: 0x16F4C24
	private PlayerConcernChangeDebug CreateDebugObject(int playerID, List<Fixture> fixtureList, sbyte change = 0, sbyte concern = 0) { }

	// RVA: 0x16F4CDC Offset: 0x16F4CDC VA: 0x16F4CDC Slot: 10
	protected override PlayerConcernChangeDebug CreateDebugObject(int playerID, sbyte change = 0, sbyte concern = 0) { }

	// RVA: 0x16F4D7C Offset: 0x16F4D7C VA: 0x16F4D7C
	public void .ctor() { }
}

// Namespace: 
