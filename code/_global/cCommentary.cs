// namespace: (global)
// kind: class
// source: dump.cs lines 450614-450676

public class cCommentary // TypeDefIndex: 8623
{
	// Fields
	public float lastMatchTime; // 0x10
	public cCommentaryRes comRes; // 0x18
	public cSoccerEngine soccerEngine; // 0x20
	public bool showingCommentary; // 0x28
	public SeFixtureInfo fixInfo; // 0x30
	public Dictionary<string, Color32[]> teamColours; // 0x38
	public Color32[] ycColours; // 0x40
	public Color32[] rcColours; // 0x48
	public bool enabled; // 0x50
	public bool hasChanges; // 0x51
	public int gt; // 0x54
	public bool soundChanges; // 0x58
	public cCommentary.cSoundData soundData; // 0x60

	// Methods

	// RVA: 0x15DB428 Offset: 0x15DB428 VA: 0x15DB428
	public void .ctor(cSoccerEngine soccerEngine) { }

	// RVA: 0x15DB7BC Offset: 0x15DB7BC VA: 0x15DB7BC
	public void setCommentary(cMatch match, cState state, int goalType) { }

	// RVA: 0x15DB7C0 Offset: 0x15DB7C0 VA: 0x15DB7C0
	public void setSoundData(cMatch match, cState state, cState state2) { }

	// RVA: 0x15DB9BC Offset: 0x15DB9BC VA: 0x15DB9BC
	public cCommentaryRes updateCommentary(float time) { }

	// RVA: 0x15DF074 Offset: 0x15DF074 VA: 0x15DF074
	public string getPlayerName(string team, int playerNum) { }

	// RVA: 0x15DF14C Offset: 0x15DF14C VA: 0x15DF14C
	public string getTeamName(string team) { }

	// RVA: 0x15DEE24 Offset: 0x15DEE24 VA: 0x15DEE24
	public int getPassFlags(cMatch match) { }

	// RVA: 0x15DEC2C Offset: 0x15DEC2C VA: 0x15DEC2C
	public int getSaveFlags(cMatch match) { }

	// RVA: 0x15DE6EC Offset: 0x15DE6EC VA: 0x15DE6EC
	public int getMissFlags(cMatch match) { }

	// RVA: 0x15DE31C Offset: 0x15DE31C VA: 0x15DE31C
	public int getFoulFlags(cMatch match) { }

	// RVA: 0x15DF1E8 Offset: 0x15DF1E8 VA: 0x15DF1E8
	public int getGoalFlags(cMatch match) { }

	// RVA: 0x15DE9A4 Offset: 0x15DE9A4 VA: 0x15DE9A4
	public int getShotFlags(cMatch match) { }

	// RVA: 0x15DF41C Offset: 0x15DF41C VA: 0x15DF41C
	public void SetupHomeAwayColours(Color home, Color away) { }

	// RVA: 0x15DE538 Offset: 0x15DE538 VA: 0x15DE538
	public string getComment(int flags, cNewComm[] comments) { }
}

// Namespace: 
