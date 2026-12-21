// namespace: (global)
// kind: class
// source: dump.cs lines 468576-468699

public class FacilitiesTechTree : MonoBehaviour // TypeDefIndex: 9079
{
	// Fields
	private GameObject screen; // 0x18
	private GameObject container; // 0x20
	private int facilityID; // 0x28
	public GameObject RowToRedraw; // 0x30
	public FacilityLevel ItemToRedraw; // 0x38
	public FacilityLevel PurchasedFacility; // 0x40
	public bool needToRefresh; // 0x48
	public Sprite star; // 0x50
	private bool ConfirmPanelTrans; // 0x58
	private int UpgradeCost; // 0x5C

	// Methods

	// RVA: 0x16D9A78 Offset: 0x16D9A78 VA: 0x16D9A78
	public void DrawUpgradeModal(GameObject container, int facilityID) { }

	// RVA: 0x16D9C80 Offset: 0x16D9C80 VA: 0x16D9C80
	private void InitButtons() { }

	// RVA: 0x16DB348 Offset: 0x16DB348 VA: 0x16DB348
	private void InitCreditAndVideoButton() { }

	// RVA: 0x16DAA84 Offset: 0x16DAA84 VA: 0x16DAA84
	private void SetUnlockDateText() { }

	// RVA: 0x16DA590 Offset: 0x16DA590 VA: 0x16DA590
	private void SetFullyUpgraded() { }

	// RVA: 0x16DB100 Offset: 0x16DB100 VA: 0x16DB100
	private void ToggleButtons(bool upgradeAvailable) { }

	// RVA: 0x16DAD94 Offset: 0x16DAD94 VA: 0x16DAD94
	private void InitUpgradeButton(GameObject upgradeBtn, FacilityLevel nextLevel) { }

	// RVA: 0x16D9C44 Offset: 0x16D9C44 VA: 0x16D9C44
	private void SetUpgradeCost() { }

	// RVA: 0x16DBD64 Offset: 0x16DBD64 VA: 0x16DBD64
	private int GetClubZoneUpgradeCost() { }

	// RVA: 0x16D9EA4 Offset: 0x16D9EA4 VA: 0x16D9EA4
	private void DrawNextLevelUpgrades() { }

	// RVA: 0x16DBE70 Offset: 0x16DBE70 VA: 0x16DBE70
	private bool ShowStar(int upgrade) { }

	// RVA: 0x16DBE9C Offset: 0x16DBE9C VA: 0x16DBE9C
	private void HideUnfilledRows(int start) { }

	// RVA: 0x16DB8F8 Offset: 0x16DB8F8 VA: 0x16DB8F8
	private void DeleteOldRows(GameObject container) { }

	// RVA: 0x16D9D5C Offset: 0x16D9D5C VA: 0x16D9D5C
	private void DrawNextLevel() { }

	// RVA: 0x16DBF94 Offset: 0x16DBF94 VA: 0x16DBF94
	private void FillStars(GameObject starContainer, float level) { }

	// RVA: 0x16DA878 Offset: 0x16DA878 VA: 0x16DA878
	public static void DrawCurrentLevelPanel(GameObject currentLevelPanel, int facilityID) { }

	// RVA: 0x16DC248 Offset: 0x16DC248 VA: 0x16DC248
	private static void DrawBalanceAndCredits(GameObject currencybar) { }

	// RVA: 0x16DC204 Offset: 0x16DC204 VA: 0x16DC204
	public static void DrawTopPanelLevels(GameObject currentLevelPanel, int facilityID) { }

	// RVA: 0x16DC624 Offset: 0x16DC624 VA: 0x16DC624
	private static void DrawClubZoneTopPanel(GameObject currentLevelPanel, int facilityID) { }

	// RVA: 0x16DC870 Offset: 0x16DC870 VA: 0x16DC870
	private static void DrawTrainingTopPanel(GameObject currentLevelPanel, int facilityID) { }

	// RVA: 0x16DCEA0 Offset: 0x16DCEA0 VA: 0x16DCEA0
	private static void DrawScoutingTopPanel(GameObject currentLevelPanel, int facilityID) { }

	// RVA: 0x16DD41C Offset: 0x16DD41C VA: 0x16DD41C
	private static void DrawYouthTopPanel(GameObject currentLevelPanel, int facilityID) { }

	// RVA: 0x16D3BF8 Offset: 0x16D3BF8 VA: 0x16D3BF8
	public static void FillLevel(GameObject container, int level) { }

	// RVA: 0x16DBBC4 Offset: 0x16DBBC4 VA: 0x16DBBC4
	public int GetCost(int upgradeLevel) { }

	// RVA: 0x16DD7F4 Offset: 0x16DD7F4 VA: 0x16DD7F4
	public void ShowConfirmPanel(FacilityLevel nextLevel, int facilityID) { }

	// RVA: 0x16DDCB4 Offset: 0x16DDCB4 VA: 0x16DDCB4
	public void SetUpgradeInProgress(FacilityLevel item, int facilityID) { }

	// RVA: 0x16DB6E0 Offset: 0x16DB6E0 VA: 0x16DB6E0
	public int GetUnlockCost(int facilityID) { }

	// RVA: 0x16DE2B4 Offset: 0x16DE2B4 VA: 0x16DE2B4
	public void UnlockForCredits(FacilityLevel item) { }

	// RVA: 0x16DE61C Offset: 0x16DE61C VA: 0x16DE61C
	public void FinishNowFacilityUpgradeCallback(UnityWebRequest response) { }

	// RVA: 0x16DEA78 Offset: 0x16DEA78 VA: 0x16DEA78
	private void UpdateScreenTopBars() { }

	// RVA: 0x16DEB38 Offset: 0x16DEB38 VA: 0x16DEB38
	public void WatchRewardVideo(FacilityUnlock item) { }

	// RVA: 0x16DEBDC Offset: 0x16DEBDC VA: 0x16DEBDC
	public void UpdateUnlockTimeFromRewardAd() { }

	// RVA: 0x16DED24 Offset: 0x16DED24 VA: 0x16DED24
	public void CloseOpenTraitBox(Animator traitAnim) { }

	// RVA: 0x16DEE3C Offset: 0x16DEE3C VA: 0x16DEE3C
	private void ResetConfirmPanelFlag() { }

	// RVA: 0x16DEE44 Offset: 0x16DEE44 VA: 0x16DEE44
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE39898 Offset: 0xE39898 VA: 0xE39898
