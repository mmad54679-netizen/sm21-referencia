// namespace: (global)
// kind: class
// source: dump.cs lines 527284-527380

public class DomesticCupResultsScreen : MonoBehaviour // TypeDefIndex: 10336
{
	// Fields
	public static DomesticCupResultsScreen Instance; // 0x0
	private Cup cupToShow; // 0x18
	private int cupShownCurrentRound; // 0x20
	private int cupShownLastPlayedRound; // 0x24
	private List<Cup> cupsLoaded; // 0x28
	private Transform container; // 0x30
	private Transform optionsBar; // 0x38
	private Transform scheduleTable; // 0x40
	private Transform fixturePanel; // 0x48
	private GameObject fixtureContainer; // 0x50
	private GameObject fixtureRow; // 0x58
	private Text cupName; // 0x60
	private List<GameObject> gameObjectPool; // 0x68
	public Dropdown countryDropdown; // 0x70
	public Dropdown cupDropdown; // 0x78
	public Dropdown roundDropdown; // 0x80

	// Methods

	// RVA: 0x16B9968 Offset: 0x16B9968 VA: 0x16B9968
	public void Awake() { }

	// RVA: 0x16B9D8C Offset: 0x16B9D8C VA: 0x16B9D8C
	private void OnEnable() { }

	// RVA: 0x16B9E2C Offset: 0x16B9E2C VA: 0x16B9E2C
	private void OnDisable() { }

	// RVA: 0x16B9EC0 Offset: 0x16B9EC0 VA: 0x16B9EC0
	private void HideDropdowns() { }

	// RVA: 0x16B9E28 Offset: 0x16B9E28 VA: 0x16B9E28
	private void LoadOptionsBar() { }

	// RVA: 0x16BA288 Offset: 0x16BA288 VA: 0x16BA288
	private void ChangeCup() { }

	// RVA: 0x16B9F3C Offset: 0x16B9F3C VA: 0x16B9F3C
	private void InitialiseCountryFilter() { }

	// RVA: 0x16BA32C Offset: 0x16BA32C VA: 0x16BA32C
	private void UpdateCountryFilter(int value) { }

	// RVA: 0x16BA55C Offset: 0x16BA55C VA: 0x16BA55C
	private void InitialiseCupFilter() { }

	// RVA: 0x16BA8C8 Offset: 0x16BA8C8 VA: 0x16BA8C8
	private void UpdateCupFilter(int value) { }

	// RVA: 0x16BAAD0 Offset: 0x16BAAD0 VA: 0x16BAAD0
	private void InitialiseRoundFilter() { }

	// RVA: 0x16BAC8C Offset: 0x16BAC8C VA: 0x16BAC8C
	private void UpdateRoundFilter(int value) { }

	// RVA: 0x16BBB1C Offset: 0x16BBB1C VA: 0x16BBB1C
	private void ClearRows() { }

	// RVA: 0x16BADA4 Offset: 0x16BADA4 VA: 0x16BADA4
	private void DrawFixtures(int round) { }

	// RVA: 0x16BBBF0 Offset: 0x16BBBF0 VA: 0x16BBBF0
	private bool HighlightRowRequired(short homeClubID, short awayClubID) { }

	// RVA: 0x16BBCA4 Offset: 0x16BBCA4 VA: 0x16BBCA4
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5ED18 Offset: 0xE5ED18 VA: 0xE5ED18
	// RVA: 0x16BBD14 Offset: 0x16BBD14 VA: 0x16BBD14
	private void <Awake>b__16_0(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5ED28 Offset: 0xE5ED28 VA: 0xE5ED28
	// RVA: 0x16BBD18 Offset: 0x16BBD18 VA: 0x16BBD18
	private void <Awake>b__16_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5ED38 Offset: 0xE5ED38 VA: 0xE5ED38
	// RVA: 0x16BBEA8 Offset: 0x16BBEA8 VA: 0x16BBEA8
	private void <Awake>b__16_2(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5ED48 Offset: 0xE5ED48 VA: 0xE5ED48
	// RVA: 0x16BBEAC Offset: 0x16BBEAC VA: 0x16BBEAC
	private void <Awake>b__16_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5ED58 Offset: 0xE5ED58 VA: 0xE5ED58
	// RVA: 0x16BC03C Offset: 0x16BC03C VA: 0x16BC03C
	private void <Awake>b__16_4(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5ED68 Offset: 0xE5ED68 VA: 0xE5ED68
	// RVA: 0x16BC040 Offset: 0x16BC040 VA: 0x16BC040
	private void <Awake>b__16_5() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3B7E8 Offset: 0xE3B7E8 VA: 0xE3B7E8
