// namespace: (global)
// kind: class
// source: dump.cs lines 452134-452169

public class cPlayerDecisions // TypeDefIndex: 8653
{
	// Fields
	public eDecisionSet decisionSet; // 0x10
	private const float DEFAULT_TIME = -1;
	public int bestDecisionIndex; // 0x14
	public static readonly int TOTAL_ON_BALL_DECISIONS; // 0x0
	public static readonly int TOTAL_ATTACKING_DECISIONS; // 0x4
	public static readonly int TOTAL_DEFENSIVE_DECISIONS; // 0x8
	public bool resultsGenerated; // 0x18
	public cDecisionResult[] results; // 0x20
	public bool decisionMade; // 0x28
	public float decisionTime; // 0x2C
	public float decisionDuration; // 0x30
	public int totalConsideredResults; // 0x34
	public int totalCompletedResults; // 0x38

	// Methods

	// RVA: 0x108ED48 Offset: 0x108ED48 VA: 0x108ED48
	public void Reset() { }

	// RVA: 0x108EDD0 Offset: 0x108EDD0 VA: 0x108EDD0
	public int GetHighestScoringDecision() { }

	// RVA: 0x108EEB8 Offset: 0x108EEB8 VA: 0x108EEB8
	public cDecisionResult GetHighestScoringResult(float skillNoise) { }

	// RVA: 0x108E140 Offset: 0x108E140 VA: 0x108E140
	public void .ctor() { }

	// RVA: 0x108F0BC Offset: 0x108F0BC VA: 0x108F0BC
	private static void .cctor() { }
}

// Namespace: 
