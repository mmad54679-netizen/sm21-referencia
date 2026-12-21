// namespace: (global)
// kind: class
// source: dump.cs lines 488488-488550

public class PlayerConcernGameTime : PlayerConcern // TypeDefIndex: 9528
{
	// Fields
	[TupleElementNamesAttribute] // RVA: 0xE41B88 Offset: 0xE41B88 VA: 0xE41B88
	private static readonly ValueTuple<int, int> MinMax; // 0x0
	[TupleElementNamesAttribute] // RVA: 0xE41C10 Offset: 0xE41C10 VA: 0xE41C10
	private static readonly ValueTuple<int, int> MoraleMultiplier; // 0x8
	private const int MinDaysBetweenLevelChange = 30;
	private static GameTimeConcernsCalculator gameTimeCalc; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE41C98 Offset: 0xE41C98 VA: 0xE41C98
	private GameDaysElapsedShort <LastLevelChange>k__BackingField; // 0x18

	// Properties
	public GameDaysElapsedShort LastLevelChange { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE53454 Offset: 0xE53454 VA: 0xE53454
	// RVA: 0x16F3A08 Offset: 0x16F3A08 VA: 0x16F3A08
	public GameDaysElapsedShort get_LastLevelChange() { }

	[CompilerGeneratedAttribute] // RVA: 0xE53464 Offset: 0xE53464 VA: 0xE53464
	// RVA: 0x16F3A10 Offset: 0x16F3A10 VA: 0x16F3A10
	public void set_LastLevelChange(GameDaysElapsedShort value) { }

	// RVA: 0x16F0CDC Offset: 0x16F0CDC VA: 0x16F0CDC
	public void Process(int playerID) { }

	// RVA: 0x16F3A68 Offset: 0x16F3A68 VA: 0x16F3A68
	private bool WasRecentConcernLevelIncrease() { }

	// RVA: 0x16F3B10 Offset: 0x16F3B10 VA: 0x16F3B10
	private void UpdateLastLevelChange() { }

	// RVA: 0x16F3BB4 Offset: 0x16F3BB4 VA: 0x16F3BB4 Slot: 5
	public override string GetReasonTextID(int playerID) { }

	// RVA: 0x16F3BF8 Offset: 0x16F3BF8 VA: 0x16F3BF8 Slot: 9
	protected override int GetMoraleEffectMultiplier(int playerID, bool isConcerned) { }

	// RVA: 0x16F3C8C Offset: 0x16F3C8C VA: 0x16F3C8C Slot: 6
	public override int GetMinValue() { }

	// RVA: 0x16F3CF4 Offset: 0x16F3CF4 VA: 0x16F3CF4 Slot: 7
	public override int GetMaxValue() { }

	// RVA: 0x16F3D5C Offset: 0x16F3D5C VA: 0x16F3D5C Slot: 8
	public override ConcernType GetConcernType() { }

	// RVA: 0x16F3A18 Offset: 0x16F3A18 VA: 0x16F3A18
	protected void Debug(int playerID) { }

	// RVA: 0x16F3D64 Offset: 0x16F3D64 VA: 0x16F3D64 Slot: 10
	protected override PlayerConcernChangeDebug CreateDebugObject(int playerID, sbyte change = 0, sbyte concern = 0) { }

	// RVA: 0x16F3F5C Offset: 0x16F3F5C VA: 0x16F3F5C
	public void .ctor() { }

	// RVA: 0x16F3FC4 Offset: 0x16F3FC4 VA: 0x16F3FC4
	private static void .cctor() { }
}

// Namespace: 
