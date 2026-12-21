// namespace: (global)
// kind: class
// source: dump.cs lines 483917-483981

public class ManagerData // TypeDefIndex: 9418
{
	// Fields
	public string Forename; // 0x10
	public string Surname; // 0x18
	public int CountryDataID; // 0x20
	public DateTime DateOfBirth; // 0x28
	public short ClubID; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE411A0 Offset: 0xE411A0 VA: 0xE411A0
	private RGYBCode <RGYBCode>k__BackingField; // 0x32
	public string PhotoFilename; // 0x38
	public int ManagerDataID; // 0x40
	public byte Rating; // 0x44
	public byte TeamFormation; // 0x45
	public int PlayerDataID; // 0x48
	public CareerEntryList CareerHistory; // 0x50

	// Properties
	public RGYBCode RGYBCode { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE529DC Offset: 0xE529DC VA: 0xE529DC
	// RVA: 0x1379EDC Offset: 0x1379EDC VA: 0x1379EDC
	public RGYBCode get_RGYBCode() { }

	[CompilerGeneratedAttribute] // RVA: 0xE529EC Offset: 0xE529EC VA: 0xE529EC
	// RVA: 0x1379EE4 Offset: 0x1379EE4 VA: 0x1379EE4
	public void set_RGYBCode(RGYBCode value) { }

	// RVA: 0x1379EEC Offset: 0x1379EEC VA: 0x1379EEC
	public void .ctor() { }

	// RVA: 0x1379FE0 Offset: 0x1379FE0 VA: 0x1379FE0
	public void .ctor(string file, List<int> FieldsInFile, int ID, int endLine) { }

	// RVA: 0x137A2B8 Offset: 0x137A2B8 VA: 0x137A2B8
	public void .ctor(string[] fields) { }

	// RVA: 0x137A41C Offset: 0x137A41C VA: 0x137A41C
	public void LoadNamePack(string forenameString, string surNameString, string photoUrlString) { }

	// RVA: 0x137A428 Offset: 0x137A428 VA: 0x137A428
	public static void InitRGYBCodes() { }

	// RVA: 0x137A57C Offset: 0x137A57C VA: 0x137A57C
	public static RGYBCode GetRGYBCode(int managerID) { }

	// RVA: 0x137A614 Offset: 0x137A614 VA: 0x137A614
	public static List<CareerEntry> GetCareerHistory(int managerID) { }

	// RVA: 0x137A6DC Offset: 0x137A6DC VA: 0x137A6DC
	public static DateTime GetCurrentJobStartDate(int managerID) { }

	// RVA: 0x137A82C Offset: 0x137A82C VA: 0x137A82C
	public static string GetName(int ID) { }

	// RVA: 0x137AA10 Offset: 0x137AA10 VA: 0x137AA10
	public static int GetCountryDataID(int ID) { }

	// RVA: 0x137AAF8 Offset: 0x137AAF8 VA: 0x137AAF8
	public static short GetClubID(int managerID) { }
}

// Namespace: 
