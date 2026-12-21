// namespace: (global)
// kind: class
// source: dump.cs lines 488114-488199

public abstract class PlayerConcern : IPlayerConcernDebug // TypeDefIndex: 9521
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE41728 Offset: 0xE41728 VA: 0xE41728
	private sbyte <Concern>k__BackingField; // 0x10

	// Properties
	public sbyte Concern { get; set; }
	public bool IsConcerned { get; }
	public bool IsHappy { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE53414 Offset: 0xE53414 VA: 0xE53414
	// RVA: 0x16ED5F8 Offset: 0x16ED5F8 VA: 0x16ED5F8
	public sbyte get_Concern() { }

	[CompilerGeneratedAttribute] // RVA: 0xE53424 Offset: 0xE53424 VA: 0xE53424
	// RVA: 0x16ED600 Offset: 0x16ED600 VA: 0x16ED600
	public void set_Concern(sbyte value) { }

	// RVA: -1 Offset: -1 Slot: 5
	public abstract string GetReasonTextID(int playerID);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract int GetMinValue();

	// RVA: -1 Offset: -1 Slot: 7
	public abstract int GetMaxValue();

	// RVA: -1 Offset: -1 Slot: 8
	public abstract ConcernType GetConcernType();

	// RVA: -1 Offset: -1 Slot: 9
	protected abstract int GetMoraleEffectMultiplier(int playerID, bool isConcerned);

	// RVA: -1 Offset: -1 Slot: 10
	protected abstract PlayerConcernChangeDebug CreateDebugObject(int playerID, sbyte change, sbyte concern);

	// RVA: 0x16ED608 Offset: 0x16ED608 VA: 0x16ED608
	public bool get_IsConcerned() { }

	// RVA: 0x16ED618 Offset: 0x16ED618 VA: 0x16ED618
	public bool get_IsHappy() { }

	// RVA: 0x16ED628 Offset: 0x16ED628 VA: 0x16ED628
	public sbyte GetConcern() { }

	// RVA: 0x16ED630 Offset: 0x16ED630 VA: 0x16ED630
	public void UpdateConcern(int playerID, sbyte newVal) { }

	// RVA: 0x16ED768 Offset: 0x16ED768 VA: 0x16ED768
	public void IncreaseConcern(int playerID) { }

	// RVA: 0x16ED780 Offset: 0x16ED780 VA: 0x16ED780
	public void ReduceConcern(int playerID) { }

	// RVA: 0x16ED794 Offset: 0x16ED794 VA: 0x16ED794
	protected void IncreaseHappiness(int playerID) { }

	// RVA: 0x16ED7A8 Offset: 0x16ED7A8 VA: 0x16ED7A8
	protected void DecreaseHappiness(int playerID) { }

	// RVA: 0x16ED6C0 Offset: 0x16ED6C0 VA: 0x16ED6C0
	private void OnConcernChange(int playerID, int change) { }

	// RVA: 0x16ED884 Offset: 0x16ED884 VA: 0x16ED884
	protected bool HasPromiseGracePeriod(int playerID) { }

	// RVA: 0x16ED9B0 Offset: 0x16ED9B0 VA: 0x16ED9B0
	public int GetMoraleEffect(int playerID) { }

	// RVA: 0x16EDA5C Offset: 0x16EDA5C VA: 0x16EDA5C
	protected PlayerConcernSummary AdjustDecisionIfSpotlightPlayer(int playerID, PlayerConcernSummary isHappy) { }

	// RVA: 0x16ED7BC Offset: 0x16ED7BC VA: 0x16ED7BC
	private void CreateLog(int playerID, int change) { }

	// RVA: 0x16EDB60 Offset: 0x16EDB60 VA: 0x16EDB60 Slot: 11
	public virtual void Reset() { }

	// RVA: 0x16EDB68 Offset: 0x16EDB68 VA: 0x16EDB68
	protected void .ctor() { }
}

// Namespace: 
