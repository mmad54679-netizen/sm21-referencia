// namespace: (global)
// kind: class
// source: dump.cs lines 490454-490529

public class PlayerTeamCohesion // TypeDefIndex: 9566
{
	// Fields
	[TupleElementNamesAttribute] // RVA: 0xE42850 Offset: 0xE42850 VA: 0xE42850
	public static readonly ValueTuple<int, int, int> PercentageDistribution; // 0x0
	public static readonly Dictionary<RGYBCompatibility, int> RGYBCompatibilityBaseValue; // 0x10
	public static readonly Dictionary<ePlayerSquadStatus, int> InitBaseValue; // 0x18
	public static readonly Dictionary<RGYBCompatibility, int> InitBaseValueRGYBCompatibilityPenalty; // 0x20
	private const float MatchWeeklyIncreaseFullMatch = 4;
	private const float MatchWeeklyDecreaseNoMatch = -1;
	[CompilerGeneratedAttribute] // RVA: 0xE428E8 Offset: 0xE428E8 VA: 0xE428E8
	private float <RGYBAmount>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE428F8 Offset: 0xE428F8 VA: 0xE428F8
	private float <MatchAmount>k__BackingField; // 0x14
	[CompilerGeneratedAttribute] // RVA: 0xE42908 Offset: 0xE42908 VA: 0xE42908
	private float <TrainingAmount>k__BackingField; // 0x18

	// Properties
	public int Total { get; }
	public float RGYBAmount { get; set; }
	public float MatchAmount { get; set; }
	public float TrainingAmount { get; set; }

	// Methods

	// RVA: 0x13EAC2C Offset: 0x13EAC2C VA: 0x13EAC2C
	public int get_Total() { }

	[CompilerGeneratedAttribute] // RVA: 0xE53DF4 Offset: 0xE53DF4 VA: 0xE53DF4
	// RVA: 0x13F8AC8 Offset: 0x13F8AC8 VA: 0x13F8AC8
	public float get_RGYBAmount() { }

	[CompilerGeneratedAttribute] // RVA: 0xE53E04 Offset: 0xE53E04 VA: 0xE53E04
	// RVA: 0x13F8AD0 Offset: 0x13F8AD0 VA: 0x13F8AD0
	public void set_RGYBAmount(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE53E14 Offset: 0xE53E14 VA: 0xE53E14
	// RVA: 0x13F8AD8 Offset: 0x13F8AD8 VA: 0x13F8AD8
	public float get_MatchAmount() { }

	[CompilerGeneratedAttribute] // RVA: 0xE53E24 Offset: 0xE53E24 VA: 0xE53E24
	// RVA: 0x13F8AE0 Offset: 0x13F8AE0 VA: 0x13F8AE0
	public void set_MatchAmount(float value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE53E34 Offset: 0xE53E34 VA: 0xE53E34
	// RVA: 0x13F8AE8 Offset: 0x13F8AE8 VA: 0x13F8AE8
	public float get_TrainingAmount() { }

	[CompilerGeneratedAttribute] // RVA: 0xE53E44 Offset: 0xE53E44 VA: 0xE53E44
	// RVA: 0x13F8AF0 Offset: 0x13F8AF0 VA: 0x13F8AF0
	public void set_TrainingAmount(float value) { }

	// RVA: 0x13F8AF8 Offset: 0x13F8AF8 VA: 0x13F8AF8
	public void AlterTrainingCohesion(float amount) { }

	// RVA: 0x13F8BB0 Offset: 0x13F8BB0 VA: 0x13F8BB0
	public void AlterTacticsCohesion(float amount) { }

	// RVA: 0x13F8C68 Offset: 0x13F8C68 VA: 0x13F8C68
	public void AlterMatchCohesion(int playerID, List<ClubScheduleInfo> gamesInLastWeek) { }

	// RVA: 0x13F8794 Offset: 0x13F8794 VA: 0x13F8794
	public void SetStartingCohesion(int playerID) { }

	// RVA: 0x13F86E0 Offset: 0x13F86E0 VA: 0x13F86E0
	public void SetTransferCohesion(int playerID) { }

	// RVA: 0x13F8AC0 Offset: 0x13F8AC0 VA: 0x13F8AC0
	public void .ctor() { }

	// RVA: 0x13F8E34 Offset: 0x13F8E34 VA: 0x13F8E34
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A088 Offset: 0xE3A088 VA: 0xE3A088
