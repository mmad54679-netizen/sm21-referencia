// namespace: (global)
// kind: class
// source: dump.cs lines 467418-467604

public class DebugTools : MonoBehaviour // TypeDefIndex: 9041
{
	// Fields
	public static Game game; // 0x0
	private static DebugTools.CheckpointType SaveCheckpointType; // 0x8
	private static bool UseSaveCheckpoints; // 0xC
	private static DateTime DateLastSaved; // 0x10
	private static int LastSaveMonth; // 0x18
	private static bool SavedThisSeason; // 0x1C
	private DateTime theDate; // 0x18

	// Methods

	// RVA: 0x1280AF8 Offset: 0x1280AF8 VA: 0x1280AF8
	public void Update() { }

	// RVA: 0x1280DB8 Offset: 0x1280DB8 VA: 0x1280DB8
	public static void DrawDebugTools() { }

	// RVA: 0x1283880 Offset: 0x1283880 VA: 0x1283880
	private static void ToggleDailyLoginEnabled(Transform button) { }

	// RVA: 0x1283998 Offset: 0x1283998 VA: 0x1283998
	private static void ToggleTutorialModeEnabled(Transform button) { }

	// RVA: 0x1283AB0 Offset: 0x1283AB0 VA: 0x1283AB0
	private static void TutorialClearHistory() { }

	// RVA: 0x1282DBC Offset: 0x1282DBC VA: 0x1282DBC
	public static void ChangeTab(DebugTools.TabType tabType) { }

	// RVA: 0x1285378 Offset: 0x1285378 VA: 0x1285378
	private static void ToggleSaveCheckpoints() { }

	// RVA: 0x128559C Offset: 0x128559C VA: 0x128559C
	private static void SelectCheckpointType(DebugTools.CheckpointType selected) { }

	// RVA: 0x12853E8 Offset: 0x12853E8 VA: 0x12853E8
	private static void UpdateSaveCheckpointUI() { }

	// RVA: 0x128561C Offset: 0x128561C VA: 0x128561C
	private static void UpdateCheckpointOptionsUI() { }

	// RVA: 0x12858A0 Offset: 0x12858A0 VA: 0x12858A0
	public static void DrawScheduleDebug() { }

	// RVA: 0x12831C0 Offset: 0x12831C0 VA: 0x12831C0
	public static void DrawMainDebug() { }

	// RVA: 0x128594C Offset: 0x128594C VA: 0x128594C
	private static void DebugAddCreditCallback(UnityWebRequest response) { }

	// RVA: 0x1285A9C Offset: 0x1285A9C VA: 0x1285A9C
	public static void RefreshScheduleDebug() { }

	// RVA: 0x1283B14 Offset: 0x1283B14 VA: 0x1283B14
	public static void DrawRespawnDebug() { }

	// RVA: 0x12868A4 Offset: 0x12868A4 VA: 0x12868A4
	public static void ChangeRespawnTab(DebugTools.RespawnTabType tabType) { }

	// RVA: 0x1286A00 Offset: 0x1286A00 VA: 0x1286A00
	public static void AddRespawnLogMessage(string log) { }

	// RVA: 0x1286A04 Offset: 0x1286A04 VA: 0x1286A04
	public static void DrawRespawnLog() { }

	// RVA: 0x1287134 Offset: 0x1287134 VA: 0x1287134
	public static void RunRespawnUnitTests() { }

	// RVA: 0x1284078 Offset: 0x1284078 VA: 0x1284078
	public static void DrawPlayerRatingsDebug() { }

	// RVA: 0x12890CC Offset: 0x12890CC VA: 0x12890CC
	public static void ChangePlayerRatingsTab(DebugTools.PlayerRatingsTabType tabType) { }

	// RVA: 0x1289360 Offset: 0x1289360 VA: 0x1289360
	public static void DrawClubPlayerRatings() { }

	// RVA: 0x128A120 Offset: 0x128A120 VA: 0x128A120
	public static void DrawPlayerPotential() { }

	// RVA: 0x128B234 Offset: 0x128B234 VA: 0x128B234
	public static void FilterPlayerPotentialList(string filterAge) { }

	// RVA: 0x128A568 Offset: 0x128A568 VA: 0x128A568
	private static void DrawPlayerAttributes() { }

	// RVA: 0x128A880 Offset: 0x128A880 VA: 0x128A880
	public static void DrawTraining() { }

	// RVA: 0x128BFFC Offset: 0x128BFFC VA: 0x128BFFC
	public static void SetNewTrainingValues(GameObject trainingPanel) { }

	// RVA: 0x128C4F8 Offset: 0x128C4F8 VA: 0x128C4F8
	public static void ResetTrainingValues(GameObject trainingPanel) { }

	// RVA: 0x128CB10 Offset: 0x128CB10 VA: 0x128CB10
	public static void RunTraining() { }

	// RVA: 0x128CB14 Offset: 0x128CB14 VA: 0x128CB14
	private static void SearchPlayerAttributes(int playerDataId, bool refresh = False) { }

	// RVA: 0x128D910 Offset: 0x128D910 VA: 0x128D910
	private static void DrawScoutAttributeRecommendations(int playerId, PlayerAttributes playerAttributes) { }

	// RVA: 0x128D648 Offset: 0x128D648 VA: 0x128D648
	private static void FillPlayerAttributeRow(GameObject row, int attrId, float attrValue, bool isKeeper, float increaseAttrValue = 0) { }

	// RVA: 0x1284CC4 Offset: 0x1284CC4 VA: 0x1284CC4
	public static void DrawPlayerDebug() { }

	// RVA: 0x128E1E4 Offset: 0x128E1E4 VA: 0x128E1E4
	private static void PopulatePlayerDropdown(Dropdown dropdown) { }

	// RVA: 0x128E448 Offset: 0x128E448 VA: 0x128E448
	private static int GetPlayerIDFromIndex(short clubid, int index) { }

	// RVA: 0x1284BD4 Offset: 0x1284BD4 VA: 0x1284BD4
	public static void DrawDataTool() { }

	// RVA: 0x12845DC Offset: 0x12845DC VA: 0x12845DC
	public static void DrawFacilitiesDebug() { }

	// RVA: 0x1287738 Offset: 0x1287738 VA: 0x1287738
	private static void ClearChildObjects(GameObject parent, int leaveRows = 1) { }

	// RVA: 0x128501C Offset: 0x128501C VA: 0x128501C
	public static void DrawTrainingTab() { }

	// RVA: 0x128E4BC Offset: 0x128E4BC VA: 0x128E4BC
	public static void RunDebugTraining(int weeks) { }

	// RVA: 0x128E5C0 Offset: 0x128E5C0 VA: 0x128E5C0
	public static bool GetSaveCheckpointsEnabled() { }

	// RVA: 0x128E628 Offset: 0x128E628 VA: 0x128E628
	public static void SetDate(DateTime date) { }

	[IteratorStateMachineAttribute] // RVA: 0xE4F6E8 Offset: 0xE4F6E8 VA: 0xE4F6E8
	// RVA: 0x128E844 Offset: 0x128E844 VA: 0x128E844
	public static IEnumerator ContinueAfterMatchEngine() { }

	// RVA: 0x128E8A4 Offset: 0x128E8A4 VA: 0x128E8A4
	private static void SetSkipToDate(DateTime date) { }

	// RVA: 0x128EA7C Offset: 0x128EA7C VA: 0x128EA7C
	private static void AdvanceSkipToDate(int amount, DebugTools.AdvanceUnit unit) { }

	// RVA: 0x128ED74 Offset: 0x128ED74 VA: 0x128ED74
	public static void DoContinue() { }

	// RVA: 0x128F4B8 Offset: 0x128F4B8 VA: 0x128F4B8
	private static void DoSaveCheckpoints() { }

	// RVA: 0x128F9D8 Offset: 0x128F9D8 VA: 0x128F9D8
	public static void InjurePlayer(int playerID, int days) { }

	// RVA: 0x128FAA0 Offset: 0x128FAA0 VA: 0x128FAA0
	public static void SuspendPlayerFromLeagueDebug(int playerID, int matches) { }

	// RVA: 0x1279C64 Offset: 0x1279C64 VA: 0x1279C64
	public static void CreateMostExpensivePlayersTSVForGoalDotCom() { }

	// RVA: 0x1286358 Offset: 0x1286358 VA: 0x1286358
	public static string TEST_IllegalUnplayedGames() { }

	// RVA: 0x1285F00 Offset: 0x1285F00 VA: 0x1285F00
	public static string TEST_FixtureTimesValid() { }

	// RVA: 0x12879E8 Offset: 0x12879E8 VA: 0x12879E8
	public static string TEST_PlayerAges(int maxPlayerAge) { }

	// RVA: 0x1287FC0 Offset: 0x1287FC0 VA: 0x1287FC0
	public static string TEST_PlayerRespawnDistribution(float diff) { }

	// RVA: 0x12889D4 Offset: 0x12889D4 VA: 0x12889D4
	public static string TEST_PlayerPotential() { }

	// RVA: 0x128FBA4 Offset: 0x128FBA4 VA: 0x128FBA4
	public void .ctor() { }

	// RVA: 0x128FBAC Offset: 0x128FBAC VA: 0x128FBAC
	private static void .cctor() { }
}

// Namespace: 
