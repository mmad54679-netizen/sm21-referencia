// namespace: (global)
// kind: class
// source: dump.cs lines 524085-524240

public class Save : MonoBehaviour // TypeDefIndex: 10251
{
	// Fields
	public static int saveVersion; // 0x0
	public static string buildVersion; // 0x8
	public static string saveUID; // 0x10
	public static int dataPackID; // 0x18
	public static int currentSlot; // 0x1C
	private static bool showSaveAnimation; // 0x20
	private static string saveFileName; // 0x28
	private static float saveStartTime; // 0x30
	public static bool saveInProgress; // 0x34
	private static string errorMethod; // 0x38
	private static string errorMessage; // 0x40
	private static string errorStackTrace; // 0x48
	public static bool LoadGameFailure; // 0x50
	public static string LoadGameFailureError; // 0x58
	public static List<int> ChallengeSaveSlots; // 0x60

	// Methods

	// RVA: 0x174B9EC Offset: 0x174B9EC VA: 0x174B9EC
	public static void Init() { }

	// RVA: 0x174BA78 Offset: 0x174BA78 VA: 0x174BA78
	public static void SaveData() { }

	// RVA: 0x174BAE8 Offset: 0x174BAE8 VA: 0x174BAE8
	public static void SaveData(int slotNumber, bool showAnimation = True, bool firstSave = False) { }

	// RVA: 0x174BB90 Offset: 0x174BB90 VA: 0x174BB90
	public static bool SaveDataReturnResult(int slotNumber, bool showAnimation = False, bool firstSave = False) { }

	// RVA: 0x174C1D8 Offset: 0x174C1D8 VA: 0x174C1D8
	private static void WriteSaveLog(Save.SaveLog saveLog) { }

	// RVA: 0x174D948 Offset: 0x174D948 VA: 0x174D948
	private static Save.SaveLog GetSaveLog() { }

	// RVA: 0x174D85C Offset: 0x174D85C VA: 0x174D85C
	private static void DeleteSaveLog() { }

	// RVA: 0x174C328 Offset: 0x174C328 VA: 0x174C328
	private static void BackupSaveFiles() { }

	// RVA: 0x174D3C0 Offset: 0x174D3C0 VA: 0x174D3C0
	private static void DeleteBackupSaveFiles() { }

	// RVA: 0x174D52C Offset: 0x174D52C VA: 0x174D52C
	private static void HandleFailedSave(int slotNumber, Save.SaveGameState saveState) { }

	// RVA: 0x174DB20 Offset: 0x174DB20 VA: 0x174DB20
	public static void ProcessSaveRecovery() { }

	// RVA: 0x174CE94 Offset: 0x174CE94 VA: 0x174CE94
	private static void MakeSaveSnapshot(int slotNumber) { }

	// RVA: 0x174DC80 Offset: 0x174DC80 VA: 0x174DC80
	public static string GenerateUniqueID(int slot, int club) { }

	// RVA: 0x174C4B8 Offset: 0x174C4B8 VA: 0x174C4B8
	private static void SaveGame(int slotNumber, bool showAnimation = True, bool firstSave = False) { }

	// RVA: 0x174E248 Offset: 0x174E248 VA: 0x174E248
	private static bool SaveInBackgroundThread() { }

	// RVA: 0x174E67C Offset: 0x174E67C VA: 0x174E67C
	private static void SaveSuccess() { }

	// RVA: 0x174E918 Offset: 0x174E918 VA: 0x174E918
	public static void ReOpenDatabaseConnection() { }

	// RVA: 0x174E9F4 Offset: 0x174E9F4 VA: 0x174E9F4
	public static void GetCouldSaveMetadata() { }

	// RVA: 0x174EAD8 Offset: 0x174EAD8 VA: 0x174EAD8
	private static void CloudMetaDataCallback(UnityWebRequest response) { }

	// RVA: 0x174EBC0 Offset: 0x174EBC0 VA: 0x174EBC0
	public static void GetAndDrawCloudSaveSlotMetadata() { }

	// RVA: 0x174ECA4 Offset: 0x174ECA4 VA: 0x174ECA4
	private static void DrawCloudMetaDataCallback(UnityWebRequest response) { }

	// RVA: 0x174EFA0 Offset: 0x174EFA0 VA: 0x174EFA0
	public static void GetFileFromCloud(int cloudSlotNum, int localSlotNum) { }

	// RVA: 0x174F2D0 Offset: 0x174F2D0 VA: 0x174F2D0
	public static Dictionary<int, SaveMetadata> GetSaveGameSlotMetadata() { }

	// RVA: 0x174F60C Offset: 0x174F60C VA: 0x174F60C
	public static int GetNumSaveSlots() { }

	// RVA: 0x174F744 Offset: 0x174F744 VA: 0x174F744
	public static bool isSaveSlotsEmpty() { }

	// RVA: 0x174F7AC Offset: 0x174F7AC VA: 0x174F7AC
	public static bool HasChallengeSaveSlot() { }

	// RVA: 0x174FC2C Offset: 0x174FC2C VA: 0x174FC2C
	public static void DeleteFromCloud(int slotNumber) { }

	// RVA: 0x174FEA0 Offset: 0x174FEA0 VA: 0x174FEA0
	private static void DeleteFromCloudCallback(UnityWebRequest response) { }

	// RVA: 0x174FEA4 Offset: 0x174FEA4 VA: 0x174FEA4
	public static void DeleteSaveGame(int slotNumber) { }

	// RVA: 0x174E058 Offset: 0x174E058 VA: 0x174E058
	public static SaveMetadata LoadMetaData(int slotNumber) { }

	// RVA: 0x174F82C Offset: 0x174F82C VA: 0x174F82C
	public static Dictionary<int, SaveMetadata> GetSaveGameSlotChallengeMetadata() { }

	// RVA: 0x174DE68 Offset: 0x174DE68 VA: 0x174DE68
	public static SaveMetadata LoadChallengeMetaData(int slotNumber) { }

	// RVA: 0x1750344 Offset: 0x1750344 VA: 0x1750344
	public static string GetSaveUniqueID(int slotNumber) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5E780 Offset: 0xE5E780 VA: 0xE5E780
	// RVA: 0x17503B8 Offset: 0x17503B8 VA: 0x17503B8
	public static IEnumerator LoadData(int slotNumber, string customerID) { }

	// RVA: 0x1750464 Offset: 0x1750464 VA: 0x1750464
	public static void fillMissingData(bool loadingInGame) { }

	// RVA: 0x17506A8 Offset: 0x17506A8 VA: 0x17506A8
	public static KeyValuePair<int, SaveMetadata> GetMostRecentSaveFromAllModes() { }

	// RVA: 0x17509BC Offset: 0x17509BC VA: 0x17509BC
	public static int GetMostRecentSaveID(Dictionary<int, SaveMetadata> saves) { }

	// RVA: 0x1750BC4 Offset: 0x1750BC4 VA: 0x1750BC4
	public static int GetMostRecentChallengeSaveID(Dictionary<int, SaveMetadata> saves) { }

	// RVA: 0x1750DCC Offset: 0x1750DCC VA: 0x1750DCC
	public static int GetRecentSave() { }

	// RVA: 0x1751178 Offset: 0x1751178 VA: 0x1751178
	public static void SendErrorToDatabase() { }

	// RVA: 0x17514F4 Offset: 0x17514F4 VA: 0x17514F4
	private static void SendErrorCallback(UnityWebRequest response) { }

	// RVA: 0x17514F8 Offset: 0x17514F8 VA: 0x17514F8
	public static int saveVersionCompareTo(string version) { }

	// RVA: 0x17515D8 Offset: 0x17515D8 VA: 0x17515D8
	public void .ctor() { }

	// RVA: 0x17515E0 Offset: 0x17515E0 VA: 0x17515E0
	private static void .cctor() { }
}

// Namespace: 
