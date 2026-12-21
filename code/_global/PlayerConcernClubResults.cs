// namespace: (global)
// kind: class
// source: dump.cs lines 488200-488296

public class PlayerConcernClubResults : PlayerConcern // TypeDefIndex: 9522
{
	// Fields
	public const float GoodPtsPerGame = 2.25;
	[TupleElementNamesAttribute] // RVA: 0xE41738 Offset: 0xE41738 VA: 0xE41738
	private static readonly ValueTuple<int, int> MinMax; // 0x0
	private const int MinGamesPlayed = 10;
	private const int MinDaysBetweenLevelChange = 30;
	[TupleElementNamesAttribute] // RVA: 0xE417C0 Offset: 0xE417C0 VA: 0xE417C0
	private static readonly ValueTuple<int, int> MoraleMultiplier; // 0x8
	[CompilerGeneratedAttribute] // RVA: 0xE41848 Offset: 0xE41848 VA: 0xE41848
	private GameDaysElapsedShort <LastLevelChange>k__BackingField; // 0x18

	// Properties
	public GameDaysElapsedShort LastLevelChange { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE53434 Offset: 0xE53434 VA: 0xE53434
	// RVA: 0x16EDEF8 Offset: 0x16EDEF8 VA: 0x16EDEF8
	public GameDaysElapsedShort get_LastLevelChange() { }

	[CompilerGeneratedAttribute] // RVA: 0xE53444 Offset: 0xE53444 VA: 0xE53444
	// RVA: 0x16EDF00 Offset: 0x16EDF00 VA: 0x16EDF00
	public void set_LastLevelChange(GameDaysElapsedShort value) { }

	// RVA: 0x16EDF08 Offset: 0x16EDF08 VA: 0x16EDF08
	public void Process(int playerID, ClubResultsConcernData leagueData) { }

	// RVA: 0x16EE148 Offset: 0x16EE148 VA: 0x16EE148
	private bool WasRecentHappinessLevelIncrease() { }

	// RVA: 0x16EE290 Offset: 0x16EE290 VA: 0x16EE290
	private bool WasRecentConcernLevelIncrease() { }

	// RVA: 0x16EE1EC Offset: 0x16EE1EC VA: 0x16EE1EC
	private void UpdateLastLevelChange() { }

	// RVA: 0x16EE110 Offset: 0x16EE110 VA: 0x16EE110
	private bool IsAcceptableLeaguePosition(int playerID, ClubResultsConcernData leagueData) { }

	// RVA: 0x16EE338 Offset: 0x16EE338 VA: 0x16EE338
	private int GetAcceptableLeaguePositionDifference(int playerID) { }

	// RVA: 0x16EE424 Offset: 0x16EE424 VA: 0x16EE424
	private int GetAcceptableDiffForAmbition(PlayerHiddenAttributes hiddenAttributes) { }

	// RVA: 0x16EE460 Offset: 0x16EE460 VA: 0x16EE460
	private int GetAcceptableDiffForHandlingPressure(PlayerHiddenAttributes hiddenAttributes) { }

	// RVA: 0x16EE498 Offset: 0x16EE498 VA: 0x16EE498
	private int GetAcceptableDiffForColourCode(int playerID) { }

	// RVA: 0x16EE0CC Offset: 0x16EE0CC VA: 0x16EE0CC
	private bool IsGreatLeaguePosition(int playerID, ClubResultsConcernData leagueData) { }

	// RVA: 0x16EE4C8 Offset: 0x16EE4C8 VA: 0x16EE4C8
	private int GetGreatLeaguePositionDifference(int playerID) { }

	// RVA: 0x16EE568 Offset: 0x16EE568 VA: 0x16EE568
	private int GreatLeaguePositionDiffForAmbition(int playerID) { }

	// RVA: 0x16EE5F8 Offset: 0x16EE5F8 VA: 0x16EE5F8
	private int GreatLeaguePositionDiffForColourCode(int playerID) { }

	// RVA: 0x16EE62C Offset: 0x16EE62C VA: 0x16EE62C Slot: 5
	public override string GetReasonTextID(int playerID) { }

	// RVA: 0x16EE670 Offset: 0x16EE670 VA: 0x16EE670 Slot: 9
	protected override int GetMoraleEffectMultiplier(int playerID, bool isConcerned) { }

	// RVA: 0x16EE704 Offset: 0x16EE704 VA: 0x16EE704 Slot: 6
	public override int GetMinValue() { }

	// RVA: 0x16EE76C Offset: 0x16EE76C VA: 0x16EE76C Slot: 7
	public override int GetMaxValue() { }

	// RVA: 0x16EE7D4 Offset: 0x16EE7D4 VA: 0x16EE7D4 Slot: 8
	public override ConcernType GetConcernType() { }

	// RVA: 0x16EE7DC Offset: 0x16EE7DC VA: 0x16EE7DC Slot: 10
	protected override PlayerConcernChangeDebug CreateDebugObject(int playerID, sbyte change = 0, sbyte concern = 0) { }

	// RVA: 0x16EE8A0 Offset: 0x16EE8A0 VA: 0x16EE8A0
	protected PlayerConcernChangeDebug CreateDebugObject(int playerID, ClubResultsConcernData leagueData, sbyte change = 0, sbyte concern = 0) { }

	// RVA: 0x16EE084 Offset: 0x16EE084 VA: 0x16EE084
	protected void Debug(int playerID, ClubResultsConcernData leagueData) { }

	// RVA: 0x16EE99C Offset: 0x16EE99C VA: 0x16EE99C
	public void .ctor() { }

	// RVA: 0x16EEA04 Offset: 0x16EEA04 VA: 0x16EEA04
	private static void .cctor() { }
}

// Namespace: 
