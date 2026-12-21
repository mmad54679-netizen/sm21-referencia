// namespace: (global)
// kind: class
// source: dump.cs lines 540120-540163

public class Trophy // TypeDefIndex: 10640
{
	// Fields
	public string TrophyID; // 0x10
	public string TrophyImagePath; // 0x18
	public int TimesWon; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE47E10 Offset: 0xE47E10 VA: 0xE47E10
	private List<string> <SeasonsWon>k__BackingField; // 0x28
	public Trophy.TrophyType Type; // 0x30
	public int CompID; // 0x34

	// Properties
	public List<string> SeasonsWon { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE60CDC Offset: 0xE60CDC VA: 0xE60CDC
	// RVA: 0x1238CAC Offset: 0x1238CAC VA: 0x1238CAC
	public List<string> get_SeasonsWon() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60CEC Offset: 0xE60CEC VA: 0xE60CEC
	// RVA: 0x1238CB4 Offset: 0x1238CB4 VA: 0x1238CB4
	public void set_SeasonsWon(List<string> value) { }

	// RVA: 0x1238CBC Offset: 0x1238CBC VA: 0x1238CBC
	public void .ctor() { }

	// RVA: 0x1238D2C Offset: 0x1238D2C VA: 0x1238D2C
	public void .ctor(Trophy.TrophyType type, int compID, string trophyID, string imagePath) { }

	// RVA: 0x1238E2C Offset: 0x1238E2C VA: 0x1238E2C
	public void .ctor(Trophy baseTrophy) { }

	// RVA: 0x1238EE4 Offset: 0x1238EE4 VA: 0x1238EE4
	public Sprite GetTrophyImage() { }

	// RVA: 0x1238F34 Offset: 0x1238F34 VA: 0x1238F34
	public string GetCountryOfTrophy() { }

	// RVA: 0x1239074 Offset: 0x1239074 VA: 0x1239074
	public string GetCurrentWinnerClubName() { }
}

// Namespace: 
