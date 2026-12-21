// namespace: (global)
// kind: class
// source: dump.cs lines 515199-515350

public class SaveLoadScreen : MonoBehaviour // TypeDefIndex: 10052
{
	// Fields
	[HeaderAttribute] // RVA: 0xE465B0 Offset: 0xE465B0 VA: 0xE465B0
	public Text VIPTitle; // 0x18
	public Text VIPAdfree; // 0x20
	public Text VIPExtraSlot; // 0x28
	public Text VIPDoubleRewards; // 0x30
	public Button VIPBtn; // 0x38
	public Text VIPBtnPrice; // 0x40
	[HeaderAttribute] // RVA: 0xE465E8 Offset: 0xE465E8 VA: 0xE465E8
	public Text VIPplusTitle; // 0x48
	public Text VIPplusAdfree; // 0x50
	public Text VIPplusExtraSlot; // 0x58
	public Text VIPplusDoubleRewards; // 0x60
	public Text VIPplusCredits; // 0x68
	public Text VIPplusManagerPoint; // 0x70
	public Button VIPplusBtn; // 0x78
	public Text VIPplusBtnPrice; // 0x80
	public static SaveLoadScreen instance; // 0x0
	private static GameObject ModalPanel; // 0x8
	private static GameObject screen; // 0x10
	private static GameObject CloudSlotContainer; // 0x18
	private static GameObject SaveSlotContainer; // 0x20
	private static GameObject overwritePanel; // 0x28
	private static GameObject NavBar; // 0x30
	private static bool isNewGame; // 0x38
	private static bool isLoadGame; // 0x39
	private SaveLoadScreen.Tabs currentTab; // 0x88
	private int CloudSaveCount; // 0x8C

	// Methods

	// RVA: 0x18F3924 Offset: 0x18F3924 VA: 0x18F3924
	private void Awake() { }

	// RVA: 0x18F3A38 Offset: 0x18F3A38 VA: 0x18F3A38
	public static void init(bool newGame, bool loadGame) { }

	// RVA: 0x18F3F54 Offset: 0x18F3F54 VA: 0x18F3F54
	public void drawSaveSlots() { }

	// RVA: 0x18F5918 Offset: 0x18F5918 VA: 0x18F5918
	private void HandleNewSaveButton() { }

	// RVA: 0x18F591C Offset: 0x18F591C VA: 0x18F591C
	private void NewCareerPicker() { }

	// RVA: 0x18F5AA8 Offset: 0x18F5AA8 VA: 0x18F5AA8
	private void TranslateVIPElemets() { }

	// RVA: 0x18F5D30 Offset: 0x18F5D30 VA: 0x18F5D30
	private void SetVIPOnClickAndPrices() { }

	// RVA: 0x18F56C0 Offset: 0x18F56C0 VA: 0x18F56C0
	private void SetupNavBar() { }

	// RVA: 0x18F5F08 Offset: 0x18F5F08 VA: 0x18F5F08
	private void SwitchTabs(SaveLoadScreen.Tabs SelectedTab) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5BF84 Offset: 0xE5BF84 VA: 0xE5BF84
	// RVA: 0x18F58B8 Offset: 0x18F58B8 VA: 0x18F58B8
	private IEnumerator RepositionSaveSlotsToTop() { }

	// RVA: 0x18F5FCC Offset: 0x18F5FCC VA: 0x18F5FCC
	private void StartNewCareer(int selectedSlot) { }

	// RVA: 0x18F6154 Offset: 0x18F6154 VA: 0x18F6154
	private void TakeUserBackToStartScreen() { }

	// RVA: 0x18F5FE4 Offset: 0x18F5FE4 VA: 0x18F5FE4
	private static void SelectSlot(int selectedSlot) { }

	// RVA: 0x18F6064 Offset: 0x18F6064 VA: 0x18F6064
	private static void LaunchNewCareer() { }

	// RVA: 0x18F6224 Offset: 0x18F6224 VA: 0x18F6224
	public static void SelectSlotAndStartNewGame(int selectedSlot) { }

	// RVA: 0x18F44B8 Offset: 0x18F44B8 VA: 0x18F44B8
	private static void removeOldRows(GameObject Container) { }

	// RVA: 0x18F45A0 Offset: 0x18F45A0 VA: 0x18F45A0
	public void DrawFilledSlotMetaData19(int slotNum, Dictionary<int, SaveMetadata> metaData, GameObject saveClonePanel) { }

	// RVA: 0x18F6360 Offset: 0x18F6360 VA: 0x18F6360
	private static void LoadUsersSaveFile(int slotNum) { }

	// RVA: 0x18F5280 Offset: 0x18F5280 VA: 0x18F5280
	public static void drawEmptyMetaData(GameObject Panel, int slotNum) { }

	// RVA: 0x18F6414 Offset: 0x18F6414 VA: 0x18F6414
	public static void DrawEmptySlotForChina(GameObject Panel, int slotNum) { }

	// RVA: 0x18F6610 Offset: 0x18F6610 VA: 0x18F6610
	private static void setButtonsActive(bool active, Dictionary<int, SaveMetadata> metaData) { }

	// RVA: 0x18F6974 Offset: 0x18F6974 VA: 0x18F6974
	private static void deleteSave19(int id, Dictionary<int, SaveMetadata> metaData, GameObject Panel) { }

	// RVA: 0x18F6D10 Offset: 0x18F6D10 VA: 0x18F6D10
	private static void resetSaveGameSlotAfterDelete(GameObject Slot, int SlotNum) { }

	// RVA: 0x18F70B4 Offset: 0x18F70B4 VA: 0x18F70B4
	public void DrawSlotSelectForRepairedSave() { }

	// RVA: 0x18F7450 Offset: 0x18F7450 VA: 0x18F7450
	public void DrawFilledSlotMetaDataForRepairedSave(int slotNum, Dictionary<int, SaveMetadata> metaData, GameObject saveClonePanel) { }

	// RVA: 0x18F7E74 Offset: 0x18F7E74 VA: 0x18F7E74
	public void drawEmptyMetaDataForRepairedSave(GameObject Panel, int slotNum) { }

	// RVA: 0x18F81E8 Offset: 0x18F81E8 VA: 0x18F81E8
	public void DrawCloudSaveSlots(Dictionary<int, SaveMetadata> metaData) { }

	// RVA: 0x18F8664 Offset: 0x18F8664 VA: 0x18F8664
	public void DrawCloudMetaData(int slotNum, SaveMetadata metaData, GameObject saveClonePanel, GameObject saveLoadScreen) { }

	// RVA: 0x18F8E84 Offset: 0x18F8E84 VA: 0x18F8E84
	public void drawEmptyCloudMetaData(GameObject saveClonePanel, int slotNum) { }

	// RVA: 0x18F9264 Offset: 0x18F9264 VA: 0x18F9264
	public void deleteCloudSave(int id, GameObject Panel) { }

	// RVA: 0x18F95F4 Offset: 0x18F95F4 VA: 0x18F95F4
	public void ShowLocalSlotsForCloudDownload(int cloudSlotNum) { }

	// RVA: 0x18F99D0 Offset: 0x18F99D0 VA: 0x18F99D0
	private void resetCloudSlotAfterDelete(GameObject Panel, int slotNum) { }

	// RVA: 0x18F9E20 Offset: 0x18F9E20 VA: 0x18F9E20
	private void SelectCloudSlot4LocalSave(int slotNum) { }

	// RVA: 0x18FA200 Offset: 0x18FA200 VA: 0x18FA200
	private void StartFileUpload(int slotNum, int cloudSlotNum) { }

	// RVA: 0x18FA3C4 Offset: 0x18FA3C4 VA: 0x18FA3C4
	public static void FinaliseFileUpload() { }

	// RVA: 0x18FA47C Offset: 0x18FA47C VA: 0x18FA47C
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BFE8 Offset: 0xE5BFE8 VA: 0xE5BFE8
	// RVA: 0x18FA484 Offset: 0x18FA484 VA: 0x18FA484
	private void <SetVIPOnClickAndPrices>b__31_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BFF8 Offset: 0xE5BFF8 VA: 0xE5BFF8
	// RVA: 0x18FA51C Offset: 0x18FA51C VA: 0x18FA51C
	private void <SetVIPOnClickAndPrices>b__31_1() { }
}

// Namespace: 
