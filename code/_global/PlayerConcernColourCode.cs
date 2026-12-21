// namespace: (global)
// kind: class
// source: dump.cs lines 488369-488416

public class PlayerConcernColourCode : PlayerConcern // TypeDefIndex: 9525
{
	// Fields
	[TupleElementNamesAttribute] // RVA: 0xE41968 Offset: 0xE41968 VA: 0xE41968
	private static readonly ValueTuple<int, int> MinMax; // 0x0
	[TupleElementNamesAttribute] // RVA: 0xE419F0 Offset: 0xE419F0 VA: 0xE419F0
	private static readonly ValueTuple<int, int> MoraleMultiplier; // 0x8

	// Methods

	// RVA: 0x16EF65C Offset: 0x16EF65C VA: 0x16EF65C
	public void Process(int playerID) { }

	// RVA: 0x16EF800 Offset: 0x16EF800 VA: 0x16EF800
	private PlayerConcernSummary GetColourCodeHappiness(int playerID) { }

	// RVA: 0x16EF844 Offset: 0x16EF844 VA: 0x16EF844
	private PlayerConcernSummary GetHappinessFromColour(int playerID) { }

	// RVA: 0x16EF878 Offset: 0x16EF878 VA: 0x16EF878 Slot: 8
	public override ConcernType GetConcernType() { }

	// RVA: 0x16EF880 Offset: 0x16EF880 VA: 0x16EF880 Slot: 5
	public override string GetReasonTextID(int playerID) { }

	// RVA: 0x16EF8C4 Offset: 0x16EF8C4 VA: 0x16EF8C4 Slot: 10
	protected override PlayerConcernChangeDebug CreateDebugObject(int playerID, sbyte change = 0, sbyte concern = 0) { }

	// RVA: 0x16EF9A0 Offset: 0x16EF9A0 VA: 0x16EF9A0 Slot: 9
	protected override int GetMoraleEffectMultiplier(int playerID, bool isConcerned) { }

	// RVA: 0x16EFA34 Offset: 0x16EFA34 VA: 0x16EFA34 Slot: 7
	public override int GetMaxValue() { }

	// RVA: 0x16EFA9C Offset: 0x16EFA9C VA: 0x16EFA9C Slot: 6
	public override int GetMinValue() { }

	// RVA: 0x16EF7B0 Offset: 0x16EF7B0 VA: 0x16EF7B0
	private void Debug(int playerID) { }

	// RVA: 0x16EFB04 Offset: 0x16EFB04 VA: 0x16EFB04
	public void .ctor() { }

	// RVA: 0x16EFB0C Offset: 0x16EFB0C VA: 0x16EFB0C
	private static void .cctor() { }
}

// Namespace: 
