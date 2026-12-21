// namespace: (global)
// kind: class
// source: dump.cs lines 526033-526098

public class ClubWorldScreen : MonoBehaviour // TypeDefIndex: 10306
{
	// Fields
	private List<int> chosenCountries; // 0x18
	private Dictionary<int, List<int>> leaguesSelected; // 0x20
	private Dictionary<int, List<short>> clubsSelected; // 0x28
	public Sprite StarOn; // 0x30
	public Sprite StarOff; // 0x38
	public Sprite StarHalf; // 0x40
	private Action<short> clubSelectedClick; // 0x48
	private List<short> omittedClubs; // 0x50
	private string selectClubButtonText; // 0x58

	// Methods

	// RVA: 0x183C784 Offset: 0x183C784 VA: 0x183C784
	public void Initialise() { }

	// RVA: 0x183C84C Offset: 0x183C84C VA: 0x183C84C
	public void ShowContinentClubPickerFromWorldMap(int continentID, int continentID2 = -1) { }

	// RVA: 0x183CBF4 Offset: 0x183CBF4 VA: 0x183CBF4
	public void ShowContinentClubPickerForModal(int continentID, Action<short> clubSelectedClick, List<short> omittedClubs) { }

	// RVA: 0x183C878 Offset: 0x183C878 VA: 0x183C878
	private void SetupClubPickerFromWorldMap() { }

	// RVA: 0x183CC2C Offset: 0x183CC2C VA: 0x183CC2C
	private void SetupClubPickerForModal() { }

	// RVA: 0x183CBC4 Offset: 0x183CBC4 VA: 0x183CBC4
	public void DrawContinentClubPicker(int continentID, int continentID2 = -1) { }

	// RVA: 0x183CF78 Offset: 0x183CF78 VA: 0x183CF78
	private void PopulateCountriesData(int continentID, int continentID2 = -1) { }

	// RVA: 0x183D210 Offset: 0x183D210 VA: 0x183D210
	private void PopulateCountriesLeague() { }

	// RVA: 0x183D9C0 Offset: 0x183D9C0 VA: 0x183D9C0
	private void DrawCountries() { }

	// RVA: 0x183E090 Offset: 0x183E090 VA: 0x183E090
	private void DrawLeague(int countryID, int leagueIndex) { }

	// RVA: 0x183EA30 Offset: 0x183EA30 VA: 0x183EA30
	private void SelectClub(int clubIndex, int leagueID) { }

	// RVA: 0x183DE5C Offset: 0x183DE5C VA: 0x183DE5C
	private void SelectCountry(int chosenCountryIndex) { }

	// RVA: 0x183EC74 Offset: 0x183EC74 VA: 0x183EC74
	private void DrawClub(short clubID) { }

	// RVA: 0x183F19C Offset: 0x183F19C VA: 0x183F19C
	private void ClubButtonClicked(short clubID) { }

	// RVA: 0x183EF98 Offset: 0x183EF98 VA: 0x183EF98
	private void calculateStarRating(GameObject container, short clubID) { }

	// RVA: 0x183F248 Offset: 0x183F248 VA: 0x183F248
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3B6A8 Offset: 0xE3B6A8 VA: 0xE3B6A8
