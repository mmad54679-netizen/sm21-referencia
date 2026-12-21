// namespace: (global)
// kind: class
// source: dump.cs lines 452721-452770

public class cInjuries // TypeDefIndex: 8683
{
	// Fields
	public cSoccerEngine soccerEngine; // 0x10
	public Dictionary<string, int> causes; // 0x18
	public Dictionary<string, int> height; // 0x20
	public Dictionary<string, int> direction; // 0x28
	public static Dictionary<int, cInjuries.cInjuredPart> dataStatic; // 0x0
	public Dictionary<int, cInjuries.cInjuredPart> data; // 0x30

	// Methods

	// RVA: 0x14B4664 Offset: 0x14B4664 VA: 0x14B4664
	public List<int> getInjuryIDsFromLength(int length) { }

	// RVA: 0x14B47CC Offset: 0x14B47CC VA: 0x14B47CC
	public List<int> filter(cInjuries.injuryFilterCallback callback, object obj) { }

	// RVA: 0x14B4D34 Offset: 0x14B4D34 VA: 0x14B4D34
	public bool testInj(cInjuries.cInjuredPart inf, object obj) { }

	// RVA: 0x14B4DCC Offset: 0x14B4DCC VA: 0x14B4DCC
	public int getTestInjury(int severity) { }

	// RVA: 0x14B4E9C Offset: 0x14B4E9C VA: 0x14B4E9C
	public int getDuration(cInjuries.cInjuredPart injData) { }

	// RVA: 0x14B4EDC Offset: 0x14B4EDC VA: 0x14B4EDC
	public bool needsPhysio(cInjuries.cInjuredPart injData) { }

	// RVA: 0x14B4EFC Offset: 0x14B4EFC VA: 0x14B4EFC
	public bool needsMedics(cInjuries.cInjuredPart injData) { }

	// RVA: 0x14B4F1C Offset: 0x14B4F1C VA: 0x14B4F1C
	public bool isMatchEnding(cInjuries.cInjuredPart injuryData) { }

	// RVA: 0x14B4F3C Offset: 0x14B4F3C VA: 0x14B4F3C
	public bool isInjuryRecordState(int engineState) { }

	// RVA: 0x14B4F64 Offset: 0x14B4F64 VA: 0x14B4F64
	public int heightToBodyArea(float challengeHeight, float playerHeight, Dictionary<string, float> humanDims) { }

	// RVA: 0x14B511C Offset: 0x14B511C VA: 0x14B511C
	public void .ctor() { }

	// RVA: 0x14B6E60 Offset: 0x14B6E60 VA: 0x14B6E60
	private static void .cctor() { }
}

// Namespace: 
