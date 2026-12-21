// namespace: (global)
// kind: class
// source: dump.cs lines 488563-488632

public class PlayerConcernPlayerForm : PlayerConcern // TypeDefIndex: 9530
{
	// Fields
	[TupleElementNamesAttribute] // RVA: 0xE41CA8 Offset: 0xE41CA8 VA: 0xE41CA8
	private static readonly ValueTuple<int, int> MinMax; // 0x0
	[TupleElementNamesAttribute] // RVA: 0xE41D30 Offset: 0xE41D30 VA: 0xE41D30
	private static readonly ValueTuple<int, int> MoraleMultiplier; // 0x8
	protected const int MinAppearances = 2;

	// Methods

	// RVA: 0x16F0C3C Offset: 0x16F0C3C VA: 0x16F0C3C
	public void Process(int playerID) { }

	// RVA: 0x16F4138 Offset: 0x16F4138 VA: 0x16F4138
	protected void SetConcern(int playerID, PlayerConcernSummary concern) { }

	// RVA: 0x16F40E0 Offset: 0x16F40E0 VA: 0x16F40E0
	private PlayerConcernSummary GetHappinessFromPlayerStats(int playerID) { }

	// RVA: 0x16F4238 Offset: 0x16F4238 VA: 0x16F4238
	protected PlayerConcernSummary GetHappinessFromAveragePerformance(int playerID, float averagePerformance) { }

	// RVA: 0x16F4210 Offset: 0x16F4210 VA: 0x16F4210
	private float GetAveragePerformanceFromPlayerStats(int playerID) { }

	// RVA: 0x16F427C Offset: 0x16F427C VA: 0x16F427C
	private bool IsHappyWithPerformance(float averagePerformance) { }

	// RVA: 0x16F428C Offset: 0x16F428C VA: 0x16F428C
	private bool IsUnhappyWithPerformance(int playerID, float averagePerformance) { }

	// RVA: 0x16F43A0 Offset: 0x16F43A0 VA: 0x16F43A0 Slot: 12
	protected virtual bool WasRecentHappinessLevelIncrease() { }

	// RVA: 0x16F43A8 Offset: 0x16F43A8 VA: 0x16F43A8 Slot: 13
	protected virtual bool WasRecentConcernLevelIncrease() { }

	// RVA: 0x16F43B0 Offset: 0x16F43B0 VA: 0x16F43B0 Slot: 14
	protected virtual void UpdateLastLevelChange() { }

	// RVA: 0x16F43B4 Offset: 0x16F43B4 VA: 0x16F43B4 Slot: 5
	public override string GetReasonTextID(int playerID) { }

	// RVA: 0x16F43F8 Offset: 0x16F43F8 VA: 0x16F43F8 Slot: 9
	protected override int GetMoraleEffectMultiplier(int playerID, bool isConcerned) { }

	// RVA: 0x16F448C Offset: 0x16F448C VA: 0x16F448C Slot: 7
	public override int GetMaxValue() { }

	// RVA: 0x16F44F4 Offset: 0x16F44F4 VA: 0x16F44F4 Slot: 6
	public override int GetMinValue() { }

	// RVA: 0x16F455C Offset: 0x16F455C VA: 0x16F455C Slot: 8
	public override ConcernType GetConcernType() { }

	// RVA: 0x16F4090 Offset: 0x16F4090 VA: 0x16F4090
	protected void Debug(int playerID) { }

	// RVA: 0x16F4564 Offset: 0x16F4564 VA: 0x16F4564 Slot: 10
	protected override PlayerConcernChangeDebug CreateDebugObject(int playerID, sbyte change = 0, sbyte concern = 0) { }

	// RVA: 0x16F4610 Offset: 0x16F4610 VA: 0x16F4610
	public void .ctor() { }

	// RVA: 0x16F4618 Offset: 0x16F4618 VA: 0x16F4618
	private static void .cctor() { }
}

// Namespace: 
