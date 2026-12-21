// namespace: (global)
// kind: class
// source: dump.cs lines 461514-461576

public class ContinetalPickerScreen : MonoBehaviour // TypeDefIndex: 8913
{
	// Fields
	[HeaderAttribute] // RVA: 0xE3E9D0 Offset: 0xE3E9D0 VA: 0xE3E9D0
	public Text screentitle; // 0x18
	public Text euText; // 0x20
	public Text americaText; // 0x28
	public Text asiaText; // 0x30
	public Text availableLeagues1; // 0x38
	public Text availableLeagues2; // 0x40
	public Text availableLeagues3; // 0x48
	public Text backButtonText; // 0x50
	[HeaderAttribute] // RVA: 0xE3EA08 Offset: 0xE3EA08 VA: 0xE3EA08
	public Button EUROPE; // 0x58
	public Button AMERICAS; // 0x60
	public Button ASIA; // 0x68
	public Button closeScreenBtn; // 0x70
	public GameObject confirmButtonTextEU; // 0x78
	public GameObject confirmButtonTextUSA; // 0x80
	public GameObject confirmButtonTextASIA; // 0x88
	private bool flagsGenerated; // 0x90
	private static UI ui; // 0x0
	private List<string> EUCountryList; // 0x98
	private List<string> AmericasCountryList; // 0xA0
	private List<string> AsiaCountryList; // 0xA8
	public List<int> EUCountryListID; // 0xB0
	public List<int> AmericasCountryListID; // 0xB8
	public List<int> AsiaCountryListID; // 0xC0

	// Methods

	// RVA: 0x17363C8 Offset: 0x17363C8 VA: 0x17363C8
	private void Start() { }

	// RVA: 0x173673C Offset: 0x173673C VA: 0x173673C
	private void closeThisModal() { }

	// RVA: 0x17367F8 Offset: 0x17367F8 VA: 0x17367F8
	public void GenerateFlags() { }

	// RVA: 0x17376B8 Offset: 0x17376B8 VA: 0x17376B8
	public void createEUCountriesList() { }

	// RVA: 0x1736830 Offset: 0x1736830 VA: 0x1736830
	public void PopulateEUFlags() { }

	// RVA: 0x17378DC Offset: 0x17378DC VA: 0x17378DC
	public void createAmericasCountriesList() { }

	// RVA: 0x17371E0 Offset: 0x17371E0 VA: 0x17371E0
	public void PopulateAmericasFlags() { }

	// RVA: 0x17379A8 Offset: 0x17379A8 VA: 0x17379A8
	public void createAsiaCountriesList() { }

	// RVA: 0x1736D08 Offset: 0x1736D08 VA: 0x1736D08
	public void PopulateAsiaFlags() { }

	// RVA: 0x1737A74 Offset: 0x1737A74 VA: 0x1737A74
	public void .ctor() { }
}

// Namespace: 
