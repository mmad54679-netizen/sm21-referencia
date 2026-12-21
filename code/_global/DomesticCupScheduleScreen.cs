// namespace: (global)
// kind: class
// source: dump.cs lines 527408-527497

public class DomesticCupScheduleScreen : MonoBehaviour // TypeDefIndex: 10338
{
	// Fields
	public static DomesticCupScheduleScreen Instance; // 0x0
	private Cup cupToShow; // 0x18
	private int cupShownCurrentRound; // 0x20
	private int cupShownLastPlayedRound; // 0x24
	private int cupShownNumRounds; // 0x28
	private List<Cup> cupsLoaded; // 0x30
	private Transform container; // 0x38
	private Transform optionsBar; // 0x40
	private Transform fixturesLeft; // 0x48
	private Transform fixturesRight; // 0x50
	private Transform cupInfoContainer; // 0x58
	private GameObject fixtureLeftRow; // 0x60
	private GameObject fixtureRightRow; // 0x68
	private GameObject finalLeftRow; // 0x70
	private GameObject finalRightRow; // 0x78
	private Text cupName; // 0x80
	private List<GameObject> gameObjectPool; // 0x88
	public Dropdown countryDropdown; // 0x90
	public Dropdown cupDropdown; // 0x98
	public Dropdown viewDropdown; // 0xA0

	// Methods

	// RVA: 0x16BC4AC Offset: 0x16BC4AC VA: 0x16BC4AC
	public void Awake() { }

	// RVA: 0x16BC938 Offset: 0x16BC938 VA: 0x16BC938
	private void OnEnable() { }

	// RVA: 0x16BCAC4 Offset: 0x16BCAC4 VA: 0x16BCAC4
	public void ShowCupSchedule(int cupID) { }

	// RVA: 0x16BC95C Offset: 0x16BC95C VA: 0x16BC95C
	private void LoadOptionsBar() { }

	// RVA: 0x16BC960 Offset: 0x16BC960 VA: 0x16BC960
	private void ChangeCup() { }

	// RVA: 0x16BCD78 Offset: 0x16BCD78 VA: 0x16BCD78
	private void InitialiseCountryFilter() { }

	// RVA: 0x16BE410 Offset: 0x16BE410 VA: 0x16BE410
	private void UpdateCountryFilter(int value) { }

	// RVA: 0x16BE640 Offset: 0x16BE640 VA: 0x16BE640
	private void InitialiseCupFilter() { }

	// RVA: 0x16BCB7C Offset: 0x16BCB7C VA: 0x16BCB7C
	private void UpdateCupFilter(int value) { }

	// RVA: 0x16BD3AC Offset: 0x16BD3AC VA: 0x16BD3AC
	private void DrawCupFinal(int round) { }

	// RVA: 0x16BD240 Offset: 0x16BD240 VA: 0x16BD240
	private void DrawCupInfo() { }

	// RVA: 0x16BDD60 Offset: 0x16BDD60 VA: 0x16BDD60
	private void DrawCupFixtures() { }

	// RVA: 0x16BD0C4 Offset: 0x16BD0C4 VA: 0x16BD0C4
	private void ClearRows() { }

	// RVA: 0x16BE8F4 Offset: 0x16BE8F4 VA: 0x16BE8F4
	private bool HighlightRowRequired(short homeClubID, short awayClubID) { }

	// RVA: 0x16BE9B0 Offset: 0x16BE9B0 VA: 0x16BE9B0
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5ED78 Offset: 0xE5ED78 VA: 0xE5ED78
	// RVA: 0x16BEA20 Offset: 0x16BEA20 VA: 0x16BEA20
	private void <Awake>b__20_0(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5ED88 Offset: 0xE5ED88 VA: 0xE5ED88
	// RVA: 0x16BEA24 Offset: 0x16BEA24 VA: 0x16BEA24
	private void <Awake>b__20_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5ED98 Offset: 0xE5ED98 VA: 0xE5ED98
	// RVA: 0x16BEBB4 Offset: 0x16BEBB4 VA: 0x16BEBB4
	private void <Awake>b__20_2(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EDA8 Offset: 0xE5EDA8 VA: 0xE5EDA8
	// RVA: 0x16BEBB8 Offset: 0x16BEBB8 VA: 0x16BEBB8
	private void <Awake>b__20_3() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3B7F8 Offset: 0xE3B7F8 VA: 0xE3B7F8
