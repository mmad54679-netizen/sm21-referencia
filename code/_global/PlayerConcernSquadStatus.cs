// namespace: (global)
// kind: class
// source: dump.cs lines 488690-488751

public class PlayerConcernSquadStatus : PlayerConcern // TypeDefIndex: 9532
{
	// Fields
	[TupleElementNamesAttribute] // RVA: 0xE41DC8 Offset: 0xE41DC8 VA: 0xE41DC8
	private static readonly ValueTuple<int, int> MinMax; // 0x0
	[TupleElementNamesAttribute] // RVA: 0xE41E50 Offset: 0xE41E50 VA: 0xE41E50
	private static readonly ValueTuple<int, int> NotNeededMoraleMultiplier; // 0x8
	[TupleElementNamesAttribute] // RVA: 0xE41ED8 Offset: 0xE41ED8 VA: 0xE41ED8
	private static readonly ValueTuple<int, int> TooLowMoraleMultiplier; // 0x10

	// Methods

	// RVA: 0x1465FC4 Offset: 0x1465FC4 VA: 0x1465FC4 Slot: 12
	public virtual void Process(int playerID) { }

	// RVA: 0x146606C Offset: 0x146606C VA: 0x146606C
	private bool HasSquadStatusConcern(int playerID) { }

	// RVA: 0x1466184 Offset: 0x1466184 VA: 0x1466184
	protected bool IsPlayerHappyWithSquadStatusForStageOfCareer(int playerID) { }

	// RVA: 0x1466108 Offset: 0x1466108 VA: 0x1466108
	protected bool IsPlayerNotNeeded(int playerID) { }

	// RVA: 0x14662F4 Offset: 0x14662F4 VA: 0x14662F4
	protected bool IsATopSquadStatus(ePlayerSquadStatus squadStatus) { }

	// RVA: 0x1466314 Offset: 0x1466314 VA: 0x1466314 Slot: 5
	public override string GetReasonTextID(int playerID) { }

	// RVA: 0x1466384 Offset: 0x1466384 VA: 0x1466384 Slot: 9
	protected override int GetMoraleEffectMultiplier(int playerID, bool isConcerned) { }

	// RVA: 0x14663B8 Offset: 0x14663B8 VA: 0x14663B8
	protected int GetNotNeededMoraleEffect(bool isConcerned) { }

	// RVA: 0x146644C Offset: 0x146644C VA: 0x146644C
	protected int GetTooLowMoraleEffect(bool isConcerned) { }

	// RVA: 0x14664E0 Offset: 0x14664E0 VA: 0x14664E0 Slot: 6
	public override int GetMinValue() { }

	// RVA: 0x1466548 Offset: 0x1466548 VA: 0x1466548 Slot: 7
	public override int GetMaxValue() { }

	// RVA: 0x14665B0 Offset: 0x14665B0 VA: 0x14665B0 Slot: 8
	public override ConcernType GetConcernType() { }

	// RVA: 0x14665B8 Offset: 0x14665B8 VA: 0x14665B8 Slot: 13
	protected virtual void Debug(int playerID) { }

	// RVA: 0x14665F0 Offset: 0x14665F0 VA: 0x14665F0 Slot: 10
	protected override PlayerConcernChangeDebug CreateDebugObject(int playerID, sbyte change = 0, sbyte concern = 0) { }

	// RVA: 0x1466758 Offset: 0x1466758 VA: 0x1466758
	public void .ctor() { }

	// RVA: 0x1466760 Offset: 0x1466760 VA: 0x1466760
	private static void .cctor() { }
}

// Namespace: 
