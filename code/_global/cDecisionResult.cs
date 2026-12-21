// namespace: (global)
// kind: class
// source: dump.cs lines 452220-452268

public class cDecisionResult // TypeDefIndex: 8658
{
	// Fields
	private const eDecisionSet DEFAULT_DECISION_SET = 0;
	public eDecisionSet decisionSet; // 0x10
	private const eDecisionState DEFAULT_STATE = 0;
	private eDecisionState state; // 0x14
	public string reason; // 0x18
	public int type; // 0x20
	public cDecisionScoreData scoreData; // 0x28
	public Dictionary<string, object> options; // 0x30
	public cDecisionData decisionData; // 0x38
	public cDecisionPositions positionData; // 0x40
	public cPlayerDecisions parent; // 0x48
	public float duration; // 0x50

	// Properties
	public eDecisionState State { get; }
	public bool HasOptions { get; }
	public virtual string Name { get; }

	// Methods

	// RVA: 0x14AFFE8 Offset: 0x14AFFE8 VA: 0x14AFFE8
	public eDecisionState get_State() { }

	// RVA: 0x14AFFF0 Offset: 0x14AFFF0 VA: 0x14AFFF0
	public bool get_HasOptions() { }

	// RVA: 0x14B0000 Offset: 0x14B0000 VA: 0x14B0000
	public void SetAsConsidered() { }

	// RVA: 0x14B0050 Offset: 0x14B0050 VA: 0x14B0050
	public void SetAsCompleted() { }

	// RVA: 0x14B009C Offset: 0x14B009C VA: 0x14B009C
	public void Reject(string reason) { }

	// RVA: 0x14B00F8 Offset: 0x14B00F8 VA: 0x14B00F8
	public void Reset() { }

	// RVA: 0x14B0180 Offset: 0x14B0180 VA: 0x14B0180 Slot: 4
	public virtual string get_Name() { }

	// RVA: 0x14AFC18 Offset: 0x14AFC18 VA: 0x14AFC18
	public void .ctor() { }
}

// Namespace: 
