// namespace: (global)
// kind: class
// source: dump.cs lines 476851-476930

public class CountryData // TypeDefIndex: 9287
{
	// Fields
	public string Code; // 0x10
	public string Name; // 0x18
	public string Nationality; // 0x20
	public int Continent; // 0x28
	public int Economy; // 0x2C
	public float Latitude; // 0x30
	public float Longitude; // 0x34
	public bool Popular; // 0x38
	public int FlagID; // 0x3C
	public string HomeColour1; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xE40430 Offset: 0xE40430 VA: 0xE40430
	private readonly List<short> <internationalTransferAssociationPartners>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE40440 Offset: 0xE40440 VA: 0xE40440
	private bool <isTransferWindowOpen>k__BackingField; // 0x50

	// Properties
	public List<short> internationalTransferAssociationPartners { get; }
	public bool isTransferWindowOpen { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE509D0 Offset: 0xE509D0 VA: 0xE509D0
	// RVA: 0x1738524 Offset: 0x1738524 VA: 0x1738524
	public List<short> get_internationalTransferAssociationPartners() { }

	[CompilerGeneratedAttribute] // RVA: 0xE509E0 Offset: 0xE509E0 VA: 0xE509E0
	// RVA: 0x173852C Offset: 0x173852C VA: 0x173852C
	public bool get_isTransferWindowOpen() { }

	[CompilerGeneratedAttribute] // RVA: 0xE509F0 Offset: 0xE509F0 VA: 0xE509F0
	// RVA: 0x1738534 Offset: 0x1738534 VA: 0x1738534
	public void set_isTransferWindowOpen(bool value) { }

	// RVA: 0x1738540 Offset: 0x1738540 VA: 0x1738540
	public void .ctor() { }

	// RVA: 0x17385D8 Offset: 0x17385D8 VA: 0x17385D8
	public void .ctor(string file, List<int> FieldsInFile) { }

	// RVA: 0x17389E4 Offset: 0x17389E4 VA: 0x17389E4
	public void .ctor(string[] fields) { }

	// RVA: 0x1738F48 Offset: 0x1738F48 VA: 0x1738F48
	internal bool WillBuyFromAssociation(short partnerAssocId) { }

	// RVA: 0x1738FB0 Offset: 0x1738FB0 VA: 0x1738FB0
	public static string GetNationality(int id) { }

	// RVA: 0x173D22C Offset: 0x173D22C VA: 0x173D22C
	public static string GetCupName(int id, string nationality) { }

	// RVA: 0x173D3CC Offset: 0x173D3CC VA: 0x173D3CC
	public static float GetLatitude(int ID) { }

	// RVA: 0x173D4B0 Offset: 0x173D4B0 VA: 0x173D4B0
	public static float GetLongitude(int ID) { }

	// RVA: 0x173D594 Offset: 0x173D594 VA: 0x173D594
	public static int GetEconomy(int ID) { }

	// RVA: 0x173609C Offset: 0x173609C VA: 0x173609C
	public static int GetContinent(int ID) { }

	// RVA: 0x173D67C Offset: 0x173D67C VA: 0x173D67C
	public static string GetName(int ID) { }

	// RVA: 0x1737784 Offset: 0x1737784 VA: 0x1737784
	public static int GetCountryIDFromCode(string code) { }

	// RVA: 0x173D8A8 Offset: 0x173D8A8 VA: 0x173D8A8
	public static CountryData getCountryDataFromCode(string code) { }

	// RVA: 0x173D9FC Offset: 0x173D9FC VA: 0x173D9FC
	public static string GetCode(int ID) { }
}

// Namespace: 
