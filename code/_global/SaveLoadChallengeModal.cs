// namespace: (global)
// kind: class
// source: dump.cs lines 514756-514914

public class SaveLoadChallengeModal : MonoBehaviour // TypeDefIndex: 10037
{
	// Fields
	[HeaderAttribute] // RVA: 0xE46540 Offset: 0xE46540 VA: 0xE46540
	public Text VIPTitle; // 0x18
	public Text VIPAdfree; // 0x20
	public Text VIPExtraSlot; // 0x28
	public Text VIPDoubleRewards; // 0x30
	public Button VIPBtn; // 0x38
	public Text VIPBtnPrice; // 0x40
	[HeaderAttribute] // RVA: 0xE46578 Offset: 0xE46578 VA: 0xE46578
	public Text VIPplusTitle; // 0x48
	public Text VIPplusAdfree; // 0x50
	public Text VIPplusExtraSlot; // 0x58
	public Text VIPplusDoubleRewards; // 0x60
	public Text VIPplusCredits; // 0x68
	public Text VIPplusManagerPoint; // 0x70
	public Button VIPplusBtn; // 0x78
	public Text VIPplusBtnPrice; // 0x80
	public static SaveLoadChallengeModal instance; // 0x0
	private static GameObject ModalPanel; // 0x8
	private static GameObject screen; // 0x10
	private static GameObject CloudSlotContainer; // 0x18
	private static GameObject SaveSlotContainer; // 0x20
	private static GameObject overwritePanel; // 0x28
	private static GameObject NavBar; // 0x30
	private static bool isNewGame; // 0x38
	private static bool isLoadGame; // 0x39
	private SaveLoadChallengeModal.Tabs currentTab; // 0x88
	private int CloudSaveCount; // 0x8C

	// Methods

	// RVA: 0x18EBDC8 Offset: 0x18EBDC8 VA: 0x18EBDC8
	private void Awake() { }

	// RVA: 0x18EBEDC Offset: 0x18EBEDC VA: 0x18EBEDC
	public void init(bool newGame, bool loadGame) { }

	// RVA: 0x18EC39C Offset: 0x18EC39C VA: 0x18EC39C
	public void drawSaveSlots() { }

	// RVA: 0x18EDE24 Offset: 0x18EDE24 VA: 0x18EDE24
	private void HandleNewSaveButton() { }

	// RVA: 0x18EDE28 Offset: 0x18EDE28 VA: 0x18EDE28
	private void NewChallengePicker() { }

	// RVA: 0x18EDF64 Offset: 0x18EDF64 VA: 0x18EDF64
	private void TranslateVIPElemets() { }

	// RVA: 0x18EE1EC Offset: 0x18EE1EC VA: 0x18EE1EC
	private void SetVIPOnClickAndPrices() { }

	// RVA: 0x18EDBCC Offset: 0x18EDBCC VA: 0x18EDBCC
	private void SetupNavBar() { }

	// RVA: 0x18EE3C4 Offset: 0x18EE3C4 VA: 0x18EE3C4
	private void SwitchTabs(SaveLoadChallengeModal.Tabs SelectedTab) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5BEF0 Offset: 0xE5BEF0 VA: 0xE5BEF0
	// RVA: 0x18EDDC4 Offset: 0x18EDDC4 VA: 0x18EDDC4
	private IEnumerator RepositionSaveSlotsToTop() { }

	// RVA: 0x18EE488 Offset: 0x18EE488 VA: 0x18EE488
	private void StartNewChallenge(int selectedSlot) { }

	// RVA: 0x18EE5C0 Offset: 0x18EE5C0 VA: 0x18EE5C0
	private void TakeUserBackToStartScreen() { }

	// RVA: 0x18EE4A0 Offset: 0x18EE4A0 VA: 0x18EE4A0
	private static void SelectSlot(int selectedSlot) { }

	// RVA: 0x18EE520 Offset: 0x18EE520 VA: 0x18EE520
	private static void LaunchNewChallenge() { }

	// RVA: 0x18EE690 Offset: 0x18EE690 VA: 0x18EE690
	private static void LaunchNewCareer() { }

	// RVA: 0x18EE780 Offset: 0x18EE780 VA: 0x18EE780
	public static void SelectSlotAndStartNewGame(int selectedSlot) { }

	// RVA: 0x18EC9C4 Offset: 0x18EC9C4 VA: 0x18EC9C4
	private static void removeOldRows(GameObject Container) { }

	// RVA: 0x18ECAAC Offset: 0x18ECAAC VA: 0x18ECAAC
	public void DrawFilledSlotMetaData19(int slotNum, Dictionary<int, SaveMetadata> metaData, GameObject saveClonePanel) { }

	// RVA: 0x18EE8BC Offset: 0x18EE8BC VA: 0x18EE8BC
	private static void LoadUsersSaveFile(int slotNum) { }

	// RVA: 0x18ED78C Offset: 0x18ED78C VA: 0x18ED78C
	public static void drawEmptyMetaData(GameObject Panel, int slotNum) { }

	// RVA: 0x18EE970 Offset: 0x18EE970 VA: 0x18EE970
	public static void DrawEmptySlotForChina(GameObject Panel, int slotNum) { }

	// RVA: 0x18EEB6C Offset: 0x18EEB6C VA: 0x18EEB6C
	private static void setButtonsActive(bool active, Dictionary<int, SaveMetadata> metaData) { }

	// RVA: 0x18EEED0 Offset: 0x18EEED0 VA: 0x18EEED0
	private static void deleteSave19(int id, Dictionary<int, SaveMetadata> metaData, GameObject Panel) { }

	// RVA: 0x18EF26C Offset: 0x18EF26C VA: 0x18EF26C
	private static void resetSaveGameSlotAfterDelete(GameObject Slot, int SlotNum) { }

	// RVA: 0x18EF610 Offset: 0x18EF610 VA: 0x18EF610
	public void DrawSlotSelectForRepairedSave() { }

	// RVA: 0x18EF9AC Offset: 0x18EF9AC VA: 0x18EF9AC
	public void DrawFilledSlotMetaDataForRepairedSave(int slotNum, Dictionary<int, SaveMetadata> metaData, GameObject saveClonePanel) { }

	// RVA: 0x18F03D0 Offset: 0x18F03D0 VA: 0x18F03D0
	public void drawEmptyMetaDataForRepairedSave(GameObject Panel, int slotNum) { }

	// RVA: 0x18F0744 Offset: 0x18F0744 VA: 0x18F0744
	public void DrawCloudSaveSlots(Dictionary<int, SaveMetadata> metaData) { }

	// RVA: 0x18F0BC0 Offset: 0x18F0BC0 VA: 0x18F0BC0
	public void DrawCloudMetaData(int slotNum, SaveMetadata metaData, GameObject saveClonePanel, GameObject saveLoadScreen) { }

	// RVA: 0x18F13E0 Offset: 0x18F13E0 VA: 0x18F13E0
	public void drawEmptyCloudMetaData(GameObject saveClonePanel, int slotNum) { }

	// RVA: 0x18F17C0 Offset: 0x18F17C0 VA: 0x18F17C0
	public void deleteCloudSave(int id, GameObject Panel) { }

	// RVA: 0x18F1B50 Offset: 0x18F1B50 VA: 0x18F1B50
	public void ShowLocalSlotsForCloudDownload(int cloudSlotNum) { }

	// RVA: 0x18F1F2C Offset: 0x18F1F2C VA: 0x18F1F2C
	private void resetCloudSlotAfterDelete(GameObject Panel, int slotNum) { }

	// RVA: 0x18F237C Offset: 0x18F237C VA: 0x18F237C
	private void SelectCloudSlot4LocalSave(int slotNum) { }

	// RVA: 0x18F275C Offset: 0x18F275C VA: 0x18F275C
	private void StartFileUpload(int slotNum, int cloudSlotNum) { }

	// RVA: 0x18F2920 Offset: 0x18F2920 VA: 0x18F2920
	public static void FinaliseFileUpload() { }

	// RVA: 0x18F29D8 Offset: 0x18F29D8 VA: 0x18F29D8
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BF54 Offset: 0xE5BF54 VA: 0xE5BF54
	// RVA: 0x18F29E0 Offset: 0x18F29E0 VA: 0x18F29E0
	private void <init>b__26_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BF64 Offset: 0xE5BF64 VA: 0xE5BF64
	// RVA: 0x18F29E4 Offset: 0x18F29E4 VA: 0x18F29E4
	private void <SetVIPOnClickAndPrices>b__31_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BF74 Offset: 0xE5BF74 VA: 0xE5BF74
	// RVA: 0x18F2A7C Offset: 0x18F2A7C VA: 0x18F2A7C
	private void <SetVIPOnClickAndPrices>b__31_1() { }
}

// Namespace: 
