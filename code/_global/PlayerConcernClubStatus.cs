// namespace: (global)
// kind: class
// source: dump.cs lines 488297-488356

public class PlayerConcernClubStatus : PlayerConcern // TypeDefIndex: 9523
{
	// Fields
	[TupleElementNamesAttribute] // RVA: 0xE41858 Offset: 0xE41858 VA: 0xE41858
	private static readonly ValueTuple<int, int> MinMax; // 0x0
	[TupleElementNamesAttribute] // RVA: 0xE418E0 Offset: 0xE418E0 VA: 0xE418E0
	private static readonly ValueTuple<int, int> MoraleMultiplier; // 0x8

	// Methods

	// RVA: 0x16EEAA8 Offset: 0x16EEAA8 VA: 0x16EEAA8
	public void Process(int playerID, ClubStatusConcernData concernData) { }

	// RVA: 0x16EED28 Offset: 0x16EED28 VA: 0x16EED28
	private PlayerConcernSummary GetHappinessWithClubStatus(int playerID, ClubStatusConcernData concernData) { }

	// RVA: 0x16EEE2C Offset: 0x16EEE2C VA: 0x16EEE2C
	private PlayerConcernSummary LowerIfRelegated(int playerID, ClubStatusConcernData concernData, PlayerConcernSummary isHappy) { }

	// RVA: 0x16EEFA0 Offset: 0x16EEFA0 VA: 0x16EEFA0
	private PlayerConcernSummary IncreaseIfTransferBanned(int playerID, PlayerConcernSummary isHappy) { }

	// RVA: 0x16EF030 Offset: 0x16EF030 VA: 0x16EF030
	private PlayerConcernSummary LowerForLoyalty(int playerID, PlayerConcernSummary isHappy) { }

	// RVA: 0x16EF0CC Offset: 0x16EF0CC VA: 0x16EF0CC
	private PlayerConcernSummary LowerForColourCode(int playerID, PlayerConcernSummary isHappy) { }

	// RVA: 0x16EF110 Offset: 0x16EF110 VA: 0x16EF110 Slot: 5
	public override string GetReasonTextID(int playerID) { }

	// RVA: 0x16EF154 Offset: 0x16EF154 VA: 0x16EF154 Slot: 9
	protected override int GetMoraleEffectMultiplier(int playerID, bool isConcerned) { }

	// RVA: 0x16EF1E8 Offset: 0x16EF1E8 VA: 0x16EF1E8 Slot: 6
	public override int GetMinValue() { }

	// RVA: 0x16EF250 Offset: 0x16EF250 VA: 0x16EF250 Slot: 7
	public override int GetMaxValue() { }

	// RVA: 0x16EF2B8 Offset: 0x16EF2B8 VA: 0x16EF2B8 Slot: 8
	public override ConcernType GetConcernType() { }

	// RVA: 0x16EF2C0 Offset: 0x16EF2C0 VA: 0x16EF2C0 Slot: 10
	protected override PlayerConcernChangeDebug CreateDebugObject(int playerID, sbyte change = 0, sbyte concern = 0) { }

	// RVA: 0x16EF384 Offset: 0x16EF384 VA: 0x16EF384
	protected PlayerConcernChangeDebug CreateDebugObject(int playerID, ClubStatusConcernData concernData, sbyte change = 0, sbyte concern = 0) { }

	// RVA: 0x16EECE0 Offset: 0x16EECE0 VA: 0x16EECE0
	private void Debug(int playerID, ClubStatusConcernData concernData) { }

	// RVA: 0x16EF5B0 Offset: 0x16EF5B0 VA: 0x16EF5B0
	public void .ctor() { }

	// RVA: 0x16EF5B8 Offset: 0x16EF5B8 VA: 0x16EF5B8
	private static void .cctor() { }
}

// Namespace: 
