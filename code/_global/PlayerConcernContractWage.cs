// namespace: (global)
// kind: class
// source: dump.cs lines 488427-488487

public class PlayerConcernContractWage : PlayerConcern // TypeDefIndex: 9527
{
	// Fields
	[TupleElementNamesAttribute] // RVA: 0xE41A78 Offset: 0xE41A78 VA: 0xE41A78
	private static readonly ValueTuple<int, int> MinMax; // 0x0
	[TupleElementNamesAttribute] // RVA: 0xE41B00 Offset: 0xE41B00 VA: 0xE41B00
	private static readonly ValueTuple<int, int> MoraleMultiplier; // 0x8
	private const sbyte DelightedWithWage = -1;
	private const sbyte IndifferentWithWage = 0;
	private const float MaxWageShortfall = 0.2;
	private const float AboveExpectedWage = 1.1;

	// Methods

	// RVA: 0x16EFBB0 Offset: 0x16EFBB0 VA: 0x16EFBB0
	public void Process(int playerID) { }

	// RVA: 0x16EFF2C Offset: 0x16EFF2C VA: 0x16EFF2C
	private bool HasRecentlySignedContract(int playerId) { }

	// RVA: 0x16EFE5C Offset: 0x16EFE5C VA: 0x16EFE5C
	private PlayerConcernSummary GetHappinessWithWage(int playerID) { }

	// RVA: 0x16F0184 Offset: 0x16F0184 VA: 0x16F0184
	public int GetExpectedWage(int playerID, int contractLength = -1) { }

	// RVA: 0x16F0280 Offset: 0x16F0280 VA: 0x16F0280
	private float GetMinAcceptableWage(int playerID, int expectedWage) { }

	// RVA: 0x16F03A0 Offset: 0x16F03A0 VA: 0x16F03A0
	private float GetAboveExpectedWage(int expectedWage) { }

	// RVA: 0x16F03B4 Offset: 0x16F03B4 VA: 0x16F03B4 Slot: 5
	public override string GetReasonTextID(int playerID) { }

	// RVA: 0x16F03F8 Offset: 0x16F03F8 VA: 0x16F03F8 Slot: 9
	protected override int GetMoraleEffectMultiplier(int playerID, bool isConcerned) { }

	// RVA: 0x16F048C Offset: 0x16F048C VA: 0x16F048C Slot: 6
	public override int GetMinValue() { }

	// RVA: 0x16F04F4 Offset: 0x16F04F4 VA: 0x16F04F4 Slot: 7
	public override int GetMaxValue() { }

	// RVA: 0x16F055C Offset: 0x16F055C VA: 0x16F055C Slot: 8
	public override ConcernType GetConcernType() { }

	// RVA: 0x16F0564 Offset: 0x16F0564 VA: 0x16F0564 Slot: 10
	protected override PlayerConcernChangeDebug CreateDebugObject(int playerID, sbyte change = 0, sbyte concern = 0) { }

	// RVA: 0x16EFE0C Offset: 0x16EFE0C VA: 0x16EFE0C
	private void Debug(int playerID) { }

	// RVA: 0x16F0668 Offset: 0x16F0668 VA: 0x16F0668
	public void .ctor() { }

	// RVA: 0x16F0670 Offset: 0x16F0670 VA: 0x16F0670
	private static void .cctor() { }
}

// Namespace: 
