// namespace: (global)
// kind: class
// source: dump.cs lines 469357-469535

public class ScoutStartAssignmentModal : MonoBehaviour // TypeDefIndex: 9099
{
	// Fields
	public Dictionary<ScoutStartAssignmentModal.ScoutAssignmentParameter, int> SCOUT_ASSIGNMENT_MIN_NUM_SELECTIONS; // 0x18
	private Scout scout; // 0x20
	private GameObject selectScoutPositionModal; // 0x28
	private GameObject selectContinentButton; // 0x30
	private GameObject selectCountryButton; // 0x38
	private GameObject selectSquadStatusButton; // 0x40
	private GameObject selectPositionButton; // 0x48
	private GameObject selectAttributesButton; // 0x50
	private GameObject countriesSelectedPanel; // 0x58
	private GameObject squadStatusSelectedPanel; // 0x60
	private GameObject positionsSelectedPanel; // 0x68
	private GameObject attributesSelectedPanel; // 0x70
	private GameObject durationPanel; // 0x78
	private GameObject createButton; // 0x80
	private GameObject repeatButton; // 0x88
	public int[] searchContinents; // 0x90
	public int numSelectableCountries; // 0x98
	public int numSelectableRoles; // 0x9C
	public int numSelectablePositions; // 0xA0
	public int numSelectableAttributes; // 0xA4
	public int searchDuration; // 0xA8
	private int selectedContinent; // 0xAC
	private Dictionary<int, bool> selectedCountries; // 0xB0
	private bool[] scoutingFor; // 0xB8
	private Dictionary<int, bool> selectedPositions; // 0xC0
	private Dictionary<int, bool> selectedAttributes; // 0xC8

	// Methods

	// RVA: 0x1055924 Offset: 0x1055924 VA: 0x1055924
	public void DrawAssignScoutPopup(int scoutId) { }

	// RVA: 0x1056A14 Offset: 0x1056A14 VA: 0x1056A14
	public void ChooseSearchContinent() { }

	// RVA: 0x1057A5C Offset: 0x1057A5C VA: 0x1057A5C
	public void ToggleContinentButton(GameObject modal, int contID) { }

	// RVA: 0x1057D9C Offset: 0x1057D9C VA: 0x1057D9C
	public void ConfirmSearchContinent(int continentId) { }

	// RVA: 0x1057F70 Offset: 0x1057F70 VA: 0x1057F70
	public bool CanSelectAnotherCountry() { }

	// RVA: 0x10570C0 Offset: 0x10570C0 VA: 0x10570C0
	public void ChooseSearchCountry() { }

	// RVA: 0x1058038 Offset: 0x1058038 VA: 0x1058038
	public bool IsCountrySelectable(int countryID) { }

	// RVA: 0x10580EC Offset: 0x10580EC VA: 0x10580EC
	public void ToggleSearchCountry(int countryID, GameObject button) { }

	// RVA: 0x10584B8 Offset: 0x10584B8 VA: 0x10584B8
	public void AddSelectedCountry(int countryID) { }

	// RVA: 0x1058328 Offset: 0x1058328 VA: 0x1058328
	public void RemoveSelectedCountry(int countryID) { }

	// RVA: 0x1058900 Offset: 0x1058900 VA: 0x1058900
	public bool CanSelectAnotherSquadStatus() { }

	// RVA: 0x1058A28 Offset: 0x1058A28 VA: 0x1058A28
	public void ChooseSearchSquadStatus() { }

	// RVA: 0x1058E8C Offset: 0x1058E8C VA: 0x1058E8C
	public void ToggleSearchSquadStatus(int squadStatusId, GameObject button) { }

	// RVA: 0x105918C Offset: 0x105918C VA: 0x105918C
	public void AddSelectedSquadStatus(int squadStatusId) { }

	// RVA: 0x1059064 Offset: 0x1059064 VA: 0x1059064
	public void RemoveSelectedSquadStatus(int squadStatusId) { }

	// RVA: 0x10593F8 Offset: 0x10593F8 VA: 0x10593F8
	public void ChooseSearchPosition() { }

	// RVA: 0x1059AA4 Offset: 0x1059AA4 VA: 0x1059AA4
	public void SetPitchPositionColor(bool isOn, int positionId) { }

	// RVA: 0x1059C18 Offset: 0x1059C18 VA: 0x1059C18
	public void ToggleSearchPosition(int positionId, bool forceOn = False) { }

	// RVA: 0x105A1F4 Offset: 0x105A1F4 VA: 0x105A1F4
	public void ToggleSelectAllSearchPosition() { }

	// RVA: 0x105A26C Offset: 0x105A26C VA: 0x105A26C
	public void DeselectSearchPosition() { }

	// RVA: 0x105A360 Offset: 0x105A360 VA: 0x105A360
	public void SelectAllSearchPosition() { }

	// RVA: 0x1059E28 Offset: 0x1059E28 VA: 0x1059E28
	public void AddSelectedPosition(int positionId) { }

	// RVA: 0x105A0C4 Offset: 0x105A0C4 VA: 0x105A0C4
	public void RemoveSelectedPosition(int positionId) { }

	// RVA: 0x105A778 Offset: 0x105A778 VA: 0x105A778
	public bool CanSelectAnotherAttribute() { }

	// RVA: 0x105A7E0 Offset: 0x105A7E0 VA: 0x105A7E0
	public void ChooseSearchAttribute() { }

	// RVA: 0x105ADB4 Offset: 0x105ADB4 VA: 0x105ADB4
	public void ToggleSearchAttribute(int attributeId, bool isKeeper, GameObject button) { }

	// RVA: 0x105B0A8 Offset: 0x105B0A8 VA: 0x105B0A8
	public void AddSelectedAttribute(int attributeId, bool isKeeper) { }

	// RVA: 0x105AF94 Offset: 0x105AF94 VA: 0x105AF94
	public void RemoveSelectedAttribute(int attributeId) { }

	// RVA: 0x105A484 Offset: 0x105A484 VA: 0x105A484
	public void ClearSearchAttributes() { }

	// RVA: 0x10587EC Offset: 0x10587EC VA: 0x10587EC
	public void UpdateDurationDays(int days) { }

	// RVA: 0x105B310 Offset: 0x105B310 VA: 0x105B310
	public int GetNumSelectedScoutParameter(ScoutStartAssignmentModal.ScoutAssignmentParameter param) { }

	// RVA: 0x105662C Offset: 0x105662C VA: 0x105662C
	public void UpdateSelectionCount(ScoutStartAssignmentModal.ScoutAssignmentParameter param) { }

	// RVA: 0x105B414 Offset: 0x105B414 VA: 0x105B414
	public void UpdateCreateButton() { }

	// RVA: 0x105B7DC Offset: 0x105B7DC VA: 0x105B7DC
	public List<int> GetPreviousPositions(int bin) { }

	// RVA: 0x105B8E8 Offset: 0x105B8E8 VA: 0x105B8E8
	public void RemoveAllSelected() { }

	// RVA: 0x105BA30 Offset: 0x105BA30 VA: 0x105BA30
	public void FillPreviousReport() { }

	// RVA: 0x105BF24 Offset: 0x105BF24 VA: 0x105BF24
	public void CreateScoutSearch() { }

	// RVA: 0x1057FE8 Offset: 0x1057FE8 VA: 0x1057FE8
	public Color32 GetToggleColour(bool isOn) { }

	// RVA: 0x105C0CC Offset: 0x105C0CC VA: 0x105C0CC
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4F77C Offset: 0xE4F77C VA: 0xE4F77C
	// RVA: 0x105C1A4 Offset: 0x105C1A4 VA: 0x105C1A4
	private void <DrawAssignScoutPopup>b__27_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4F78C Offset: 0xE4F78C VA: 0xE4F78C
	// RVA: 0x105C1A8 Offset: 0x105C1A8 VA: 0x105C1A8
	private void <DrawAssignScoutPopup>b__27_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4F79C Offset: 0xE4F79C VA: 0xE4F79C
	// RVA: 0x105C1AC Offset: 0x105C1AC VA: 0x105C1AC
	private void <DrawAssignScoutPopup>b__27_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4F7AC Offset: 0xE4F7AC VA: 0xE4F7AC
	// RVA: 0x105C1B0 Offset: 0x105C1B0 VA: 0x105C1B0
	private void <DrawAssignScoutPopup>b__27_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4F7BC Offset: 0xE4F7BC VA: 0xE4F7BC
	// RVA: 0x105C1B4 Offset: 0x105C1B4 VA: 0x105C1B4
	private void <DrawAssignScoutPopup>b__27_4() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4F7CC Offset: 0xE4F7CC VA: 0xE4F7CC
	// RVA: 0x105C1B8 Offset: 0x105C1B8 VA: 0x105C1B8
	private void <DrawAssignScoutPopup>b__27_5() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4F7DC Offset: 0xE4F7DC VA: 0xE4F7DC
	// RVA: 0x105C1BC Offset: 0x105C1BC VA: 0x105C1BC
	private void <ChooseSearchCountry>b__32_0() { }
}

// Namespace: 
