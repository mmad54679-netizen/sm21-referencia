// namespace: (global)
// kind: class
// source: dump.cs lines 488752-488802

public class PlayerConcernSquadStatusExtra : PlayerConcernSquadStatus // TypeDefIndex: 9533
{
	// Fields
	[TupleElementNamesAttribute] // RVA: 0xE41F60 Offset: 0xE41F60 VA: 0xE41F60
	private static readonly ValueTuple<int, int> HighGameTimeMoraleMultiplier; // 0x0
	protected static GameTimeConcernsCalculator gameTimeConcernsCalculator; // 0x8
	[CompilerGeneratedAttribute] // RVA: 0xE41FE8 Offset: 0xE41FE8 VA: 0xE41FE8
	private ConcernReasonType <ConcernReason>k__BackingField; // 0x14

	// Properties
	public ConcernReasonType ConcernReason { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE53494 Offset: 0xE53494 VA: 0xE53494
	// RVA: 0x146682C Offset: 0x146682C VA: 0x146682C
	public ConcernReasonType get_ConcernReason() { }

	[CompilerGeneratedAttribute] // RVA: 0xE534A4 Offset: 0xE534A4 VA: 0xE534A4
	// RVA: 0x1466834 Offset: 0x1466834 VA: 0x1466834
	public void set_ConcernReason(ConcernReasonType value) { }

	// RVA: 0x146683C Offset: 0x146683C VA: 0x146683C Slot: 11
	public override void Reset() { }

	// RVA: 0x1466848 Offset: 0x1466848 VA: 0x1466848 Slot: 12
	public override void Process(int playerID) { }

	// RVA: 0x14669A8 Offset: 0x14669A8 VA: 0x14669A8
	private bool HasSquadStatusConcern(int playerID) { }

	// RVA: 0x1466EA0 Offset: 0x1466EA0 VA: 0x1466EA0 Slot: 5
	public override string GetReasonTextID(int playerID) { }

	// RVA: 0x1466F00 Offset: 0x1466F00 VA: 0x1466F00 Slot: 9
	protected override int GetMoraleEffectMultiplier(int playerID, bool isConcerned) { }

	// RVA: 0x1466FEC Offset: 0x1466FEC VA: 0x1466FEC Slot: 13
	protected override void Debug(int playerID) { }

	// RVA: 0x1467020 Offset: 0x1467020 VA: 0x1467020 Slot: 10
	protected override PlayerConcernChangeDebug CreateDebugObject(int playerID, sbyte change = 0, sbyte concern = 0) { }

	// RVA: 0x1467370 Offset: 0x1467370 VA: 0x1467370
	public void .ctor() { }

	// RVA: 0x14673D8 Offset: 0x14673D8 VA: 0x14673D8
	private static void .cctor() { }
}

// Namespace: 
