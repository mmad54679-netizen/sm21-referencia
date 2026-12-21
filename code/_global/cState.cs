// namespace: (global)
// kind: class
// source: dump.cs lines 458143-458188

public class cState // TypeDefIndex: 8849
{
	// Fields
	public int stateCount; // 0x10
	public float time; // 0x14
	public int currentPeriod; // 0x18
	public int engineState; // 0x1C
	public float nextStateTime; // 0x20
	public int nextEngineState; // 0x24
	public string teamInPlay; // 0x28
	public string nextTeamInPlay; // 0x30
	public int seed; // 0x38
	public int playerOnBall; // 0x3C
	public int nextPlayerOnBall; // 0x40
	public cPlayer playerWithBall; // 0x48
	public Dictionary<string, object> engineStateInfo; // 0x50
	public Dictionary<string, object> nextEngineStateInfo; // 0x58
	public int action; // 0x60
	public int prevPlayerOnBall; // 0x64
	public string prevTeamInPlay; // 0x68
	public int prevAction; // 0x70
	public float prevStateTime; // 0x74
	public int prevEngineState; // 0x78
	public Dictionary<string, object> prevEngineStateInfo; // 0x80
	public Dictionary<string, object> actionInfo; // 0x88
	public cPlan plan; // 0x90
	public cPlan planNext; // 0x98
	public v3d lastHoldPos; // 0xA0
	public Dictionary<string, cTeamState> teams; // 0xA8
	public cRefState referee; // 0xB0
	public cLinesmanState linesman1; // 0xB8
	public cLinesmanState linesman2; // 0xC0
	public cPhysioState physio; // 0xC8
	public cMedicState medics; // 0xD0
	public bool halfStart; // 0xD8
	public v3d prevBallPos; // 0xE0
	public bool liveUpdated; // 0xE8
	public int[] shootoutGoals; // 0xF0

	// Methods

	// RVA: 0x10A0530 Offset: 0x10A0530 VA: 0x10A0530
	public void .ctor() { }
}

// Namespace: 
