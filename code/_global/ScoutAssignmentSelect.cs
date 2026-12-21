// namespace: (global)
// kind: class
// source: dump.cs lines 515656-515840

public class ScoutAssignmentSelect : MonoBehaviour // TypeDefIndex: 10068
{
	// Fields
	public Scout scout; // 0x18
	public int slot; // 0x20
	private List<int> selectedPositions; // 0x28
	private List<int> selectedCountries; // 0x30
	private GameObject selectScoutPositionModal; // 0x38
	private int numSelectablePositions; // 0x40
	private int minAge; // 0x44
	private int maxAge; // 0x48
	private double minValue; // 0x50
	private double maxValue; // 0x58
	private float minContract; // 0x60
	private float maxContract; // 0x64
	private byte transferStatus; // 0x68
	private int selectedContinent; // 0x6C
	private int selectedCountry; // 0x70
	private int selectedLeague; // 0x74
	private int selectedClub; // 0x78
	private int selectedNationality; // 0x7C
	private int maxTeamBoxes; // 0x80
	private int selectedOptions; // 0x84
	private int[] Nations; // 0x88

	// Methods

	// RVA: 0x1702E58 Offset: 0x1702E58 VA: 0x1702E58
	public void Start() { }

	// RVA: 0x1702FE8 Offset: 0x1702FE8 VA: 0x1702FE8
	private void ShowScoutPlayer() { }

	// RVA: 0x1703FF8 Offset: 0x1703FF8 VA: 0x1703FF8
	private void CreatePlayerSearch() { }

	// RVA: 0x170429C Offset: 0x170429C VA: 0x170429C
	private void SendScoutFirebaseEvent() { }

	// RVA: 0x1704548 Offset: 0x1704548 VA: 0x1704548
	private void CreateLeagueSearch() { }

	// RVA: 0x1704670 Offset: 0x1704670 VA: 0x1704670
	private void CreateClubSearch() { }

	// RVA: 0x170414C Offset: 0x170414C VA: 0x170414C
	private ScoutingOptions CreatePlayerScoutingOptions() { }

	// RVA: 0x1704798 Offset: 0x1704798 VA: 0x1704798
	private void ShowPlayerPositionOptions() { }

	// RVA: 0x1704EC8 Offset: 0x1704EC8 VA: 0x1704EC8
	private void SetPositionButtonText() { }

	// RVA: 0x17050E4 Offset: 0x17050E4 VA: 0x17050E4
	private void ShowPlayerAgeOptions() { }

	// RVA: 0x1705930 Offset: 0x1705930 VA: 0x1705930
	private void SetAgeButtonText() { }

	// RVA: 0x1705A38 Offset: 0x1705A38 VA: 0x1705A38
	private void ShowPlayerContractOptions() { }

	// RVA: 0x1705F10 Offset: 0x1705F10 VA: 0x1705F10
	private void SetContractButtonText() { }

	// RVA: 0x1706004 Offset: 0x1706004 VA: 0x1706004
	private double GetSliderValue(float sliderVal) { }

	// RVA: 0x1706018 Offset: 0x1706018 VA: 0x1706018
	private void SetValueButtonText() { }

	// RVA: 0x17060FC Offset: 0x17060FC VA: 0x17060FC
	private void ShowPlayerValueOptions() { }

	// RVA: 0x1706998 Offset: 0x1706998 VA: 0x1706998
	private void ShowPlayerTransferStatusOptions() { }

	// RVA: 0x1706F0C Offset: 0x1706F0C VA: 0x1706F0C
	private void SetTransferStatusButtonText() { }

	// RVA: 0x17071B8 Offset: 0x17071B8 VA: 0x17071B8
	private void ShowPlayerLeagueOptions() { }

	// RVA: 0x17077B4 Offset: 0x17077B4 VA: 0x17077B4
	private void SetLeagueButtonText() { }

	// RVA: 0x17078A0 Offset: 0x17078A0 VA: 0x17078A0
	private List<int> GetSelectableNations(int selectedCont) { }

	// RVA: 0x17079C0 Offset: 0x17079C0 VA: 0x17079C0
	private void ShowPlayerCountryOptions() { }

	// RVA: 0x170841C Offset: 0x170841C VA: 0x170841C
	public void ConfirmSearchContinent(int continentId) { }

	// RVA: 0x1708440 Offset: 0x1708440 VA: 0x1708440
	private void SetCountryButtonText() { }

	// RVA: 0x1708584 Offset: 0x1708584 VA: 0x1708584
	private void ShowPlayerNationalityOptions() { }

	// RVA: 0x1708AA4 Offset: 0x1708AA4 VA: 0x1708AA4
	private void SetNationalityButtonText() { }

	// RVA: 0x1703BC0 Offset: 0x1703BC0 VA: 0x1703BC0
	private void ResetPlayerSearch() { }

	// RVA: 0x1708B6C Offset: 0x1708B6C VA: 0x1708B6C
	private void ShowClubPicker(int continent, bool club) { }

	// RVA: 0x17095B0 Offset: 0x17095B0 VA: 0x17095B0
	private void ChangeCountryForClubSearch(int country) { }

	// RVA: 0x170AAD0 Offset: 0x170AAD0 VA: 0x170AAD0
	private void DisableExtraTeams(int start) { }

	// RVA: 0x170ABB8 Offset: 0x170ABB8 VA: 0x170ABB8
	private void SetSelectedClub(short clubID) { }

	// RVA: 0x170AEB4 Offset: 0x170AEB4 VA: 0x170AEB4
	private void calculateStarRating(GameObject container, short clubChosen) { }

	// RVA: 0x170A23C Offset: 0x170A23C VA: 0x170A23C
	private void ChangeCountryForLeagueSearch(int country) { }

	// RVA: 0x170B1B0 Offset: 0x170B1B0 VA: 0x170B1B0
	private void SetSelectedLeague(int league) { }

	// RVA: 0x170B0D0 Offset: 0x170B0D0 VA: 0x170B0D0
	private void DisableExtraLeagues(int start) { }

	// RVA: 0x170B3D8 Offset: 0x170B3D8 VA: 0x170B3D8
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C008 Offset: 0xE5C008 VA: 0xE5C008
	// RVA: 0x170B4A0 Offset: 0x170B4A0 VA: 0x170B4A0
	private void <ShowScoutPlayer>b__24_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C018 Offset: 0xE5C018 VA: 0xE5C018
	// RVA: 0x170B4A4 Offset: 0x170B4A4 VA: 0x170B4A4
	private void <ShowScoutPlayer>b__24_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C028 Offset: 0xE5C028 VA: 0xE5C028
	// RVA: 0x170B4A8 Offset: 0x170B4A8 VA: 0x170B4A8
	private void <ShowScoutPlayer>b__24_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C038 Offset: 0xE5C038 VA: 0xE5C038
	// RVA: 0x170B4AC Offset: 0x170B4AC VA: 0x170B4AC
	private void <ShowScoutPlayer>b__24_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C048 Offset: 0xE5C048 VA: 0xE5C048
	// RVA: 0x170B4B0 Offset: 0x170B4B0 VA: 0x170B4B0
	private void <ShowScoutPlayer>b__24_4() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C058 Offset: 0xE5C058 VA: 0xE5C058
	// RVA: 0x170B4B4 Offset: 0x170B4B4 VA: 0x170B4B4
	private void <ShowScoutPlayer>b__24_5() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C068 Offset: 0xE5C068 VA: 0xE5C068
	// RVA: 0x170B4B8 Offset: 0x170B4B8 VA: 0x170B4B8
	private void <ShowScoutPlayer>b__24_6() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C078 Offset: 0xE5C078 VA: 0xE5C078
	// RVA: 0x170B4BC Offset: 0x170B4BC VA: 0x170B4BC
	private void <ShowScoutPlayer>b__24_7() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C088 Offset: 0xE5C088 VA: 0xE5C088
	// RVA: 0x170B4C0 Offset: 0x170B4C0 VA: 0x170B4C0
	private void <ShowScoutPlayer>b__24_8() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C098 Offset: 0xE5C098 VA: 0xE5C098
	// RVA: 0x170B554 Offset: 0x170B554 VA: 0x170B554
	private void <ShowScoutPlayer>b__24_9() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C0A8 Offset: 0xE5C0A8 VA: 0xE5C0A8
	// RVA: 0x170B558 Offset: 0x170B558 VA: 0x170B558
	private void <SetSelectedClub>b__53_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5C0B8 Offset: 0xE5C0B8 VA: 0xE5C0B8
	// RVA: 0x170B55C Offset: 0x170B55C VA: 0x170B55C
	private void <SetSelectedLeague>b__56_0() { }
}

// Namespace: 
