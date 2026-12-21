// namespace: (global)
// kind: class
// source: dump.cs lines 488951-489064

public class PlayerConcernsPromiseManager : PlayerConcern // TypeDefIndex: 9536
{
	// Fields
	[TupleElementNamesAttribute] // RVA: 0xE42098 Offset: 0xE42098 VA: 0xE42098
	private static readonly ValueTuple<int, int> MinMax; // 0x0
	[TupleElementNamesAttribute] // RVA: 0xE42120 Offset: 0xE42120 VA: 0xE42120
	private static readonly ValueTuple<int, int> MoraleMultiplier; // 0x8
	[CompilerGeneratedAttribute] // RVA: 0xE421A8 Offset: 0xE421A8 VA: 0xE421A8
	private List<PlayerPromise> <RequestList>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE421B8 Offset: 0xE421B8 VA: 0xE421B8
	private List<PlayerPromise> <PromiseList>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE421C8 Offset: 0xE421C8 VA: 0xE421C8
	private List<PlayerPromise> <BrokenPromiseList>k__BackingField; // 0x28

	// Properties
	public List<PlayerPromise> RequestList { get; set; }
	public List<PlayerPromise> PromiseList { get; set; }
	public List<PlayerPromise> BrokenPromiseList { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE535F4 Offset: 0xE535F4 VA: 0xE535F4
	// RVA: 0x14680E8 Offset: 0x14680E8 VA: 0x14680E8
	public List<PlayerPromise> get_RequestList() { }

	[CompilerGeneratedAttribute] // RVA: 0xE53604 Offset: 0xE53604 VA: 0xE53604
	// RVA: 0x14680F0 Offset: 0x14680F0 VA: 0x14680F0
	public void set_RequestList(List<PlayerPromise> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE53614 Offset: 0xE53614 VA: 0xE53614
	// RVA: 0x14680F8 Offset: 0x14680F8 VA: 0x14680F8
	public List<PlayerPromise> get_PromiseList() { }

	[CompilerGeneratedAttribute] // RVA: 0xE53624 Offset: 0xE53624 VA: 0xE53624
	// RVA: 0x1468100 Offset: 0x1468100 VA: 0x1468100
	public void set_PromiseList(List<PlayerPromise> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE53634 Offset: 0xE53634 VA: 0xE53634
	// RVA: 0x1468108 Offset: 0x1468108 VA: 0x1468108
	public List<PlayerPromise> get_BrokenPromiseList() { }

	[CompilerGeneratedAttribute] // RVA: 0xE53644 Offset: 0xE53644 VA: 0xE53644
	// RVA: 0x1468110 Offset: 0x1468110 VA: 0x1468110
	public void set_BrokenPromiseList(List<PlayerPromise> value) { }

	// RVA: 0x1467AA8 Offset: 0x1467AA8 VA: 0x1467AA8
	public static void ConcernChanged(int playerID, PlayerConcern playerConcern, int concernChange) { }

	// RVA: 0x14681FC Offset: 0x14681FC VA: 0x14681FC
	public static void ConcernMessageAnswered(int playerID, PlayerPromise playerPromise, ResponseEffectID effect) { }

	// RVA: 0x146852C Offset: 0x146852C VA: 0x146852C
	public bool HasPromiseGracePeriod(ConcernType concernType) { }

	// RVA: 0x1466C90 Offset: 0x1466C90 VA: 0x1466C90
	public void CheckOnPromises(int playerID, ConcernType concernType) { }

	// RVA: 0x1468850 Offset: 0x1468850 VA: 0x1468850
	public void SetResultForPromises(int playerID, ConcernType concernType, bool hasConcern) { }

	// RVA: 0x146830C Offset: 0x146830C VA: 0x146830C
	private PlayerPromise GetConcernRequest(Type promiseType) { }

	// RVA: 0x146841C Offset: 0x146841C VA: 0x146841C
	private void RemoveConcernRequest(Type promiseType) { }

	// RVA: 0x14689C4 Offset: 0x14689C4 VA: 0x14689C4
	public void Process(int playerID) { }

	// RVA: 0x1468A78 Offset: 0x1468A78 VA: 0x1468A78
	private void RemoveExpiredRequests() { }

	// RVA: 0x1468BD0 Offset: 0x1468BD0 VA: 0x1468BD0
	private void RemoveExpiredPromises(int playerID) { }

	// RVA: 0x1468D04 Offset: 0x1468D04 VA: 0x1468D04
	private void RemoveExpiredBrokenPromises(int playerID) { }

	// RVA: 0x14686A0 Offset: 0x14686A0 VA: 0x14686A0
	private void AddToBrokenPromiseList(int playerID, PlayerPromise promise) { }

	// RVA: 0x1468118 Offset: 0x1468118 VA: 0x1468118
	public bool ShouldCreateMessage(ConcernType concernType) { }

	// RVA: 0x1468F84 Offset: 0x1468F84 VA: 0x1468F84 Slot: 5
	public override string GetReasonTextID(int playerID) { }

	// RVA: 0x146905C Offset: 0x146905C VA: 0x146905C Slot: 9
	protected override int GetMoraleEffectMultiplier(int playerID, bool isConcerned) { }

	// RVA: 0x14690F0 Offset: 0x14690F0 VA: 0x14690F0 Slot: 6
	public override int GetMinValue() { }

	// RVA: 0x1469158 Offset: 0x1469158 VA: 0x1469158 Slot: 7
	public override int GetMaxValue() { }

	// RVA: 0x14691C0 Offset: 0x14691C0 VA: 0x14691C0 Slot: 8
	public override ConcernType GetConcernType() { }

	// RVA: 0x1468A44 Offset: 0x1468A44 VA: 0x1468A44
	protected void Debug(int playerID) { }

	// RVA: 0x14691C8 Offset: 0x14691C8 VA: 0x14691C8 Slot: 10
	protected override PlayerConcernChangeDebug CreateDebugObject(int playerID, sbyte change = 0, sbyte concern = 0) { }

	// RVA: 0x14678A8 Offset: 0x14678A8 VA: 0x14678A8
	public void .ctor() { }

	// RVA: 0x1469294 Offset: 0x1469294 VA: 0x1469294
	private static void .cctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A018 Offset: 0xE3A018 VA: 0xE3A018
