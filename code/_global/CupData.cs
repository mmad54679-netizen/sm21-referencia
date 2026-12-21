// namespace: (global)
// kind: class
// source: dump.cs lines 476152-476199

public class CupData // TypeDefIndex: 9277
{
	// Fields
	public short CupDataID; // 0x10
	public string Name; // 0x18
	public string LogoFilename; // 0x20
	public List<int> stadiumID; // 0x28
	public string CountryCode; // 0x30
	public CupTypeID SubType; // 0x38
	public int CupOrderIndex; // 0x3C
	public short LastSeasonsWinner; // 0x40
	public Dictionary<short, short> Honours; // 0x48
	public List<short> Entrants; // 0x50

	// Methods

	// RVA: 0x167E2FC Offset: 0x167E2FC VA: 0x167E2FC
	public void LoadNamePack(string nameString, string logoFileUrl) { }

	// RVA: 0x167E304 Offset: 0x167E304 VA: 0x167E304
	public void LoadNamePack(string[] fields) { }

	// RVA: 0x167E340 Offset: 0x167E340 VA: 0x167E340
	public void LoadCupHonors(List<short> honours) { }

	// RVA: 0x1677C58 Offset: 0x1677C58 VA: 0x1677C58
	public static short GetFirstCupIDForCountry(int associd) { }

	// RVA: 0x167E4D8 Offset: 0x167E4D8 VA: 0x167E4D8
	public static string GetName(int cupDataID) { }

	// RVA: 0x167E5C8 Offset: 0x167E5C8 VA: 0x167E5C8
	public static string GetCupLogoFilename(int cupDataID) { }

	// RVA: 0x16795D0 Offset: 0x16795D0 VA: 0x16795D0
	public static CupData GetCupData(int cupDataID) { }

	// RVA: 0x167E6B8 Offset: 0x167E6B8 VA: 0x167E6B8
	public static string GetLastWinnerClubName(int cupDataID) { }

	// RVA: 0x167E768 Offset: 0x167E768 VA: 0x167E768
	public static short GetLastWinnerClubID(int cupDataID) { }

	// RVA: 0x167E814 Offset: 0x167E814 VA: 0x167E814
	public void .ctor() { }
}

// Namespace: 
