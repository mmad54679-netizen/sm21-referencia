// namespace: (global)
// kind: class
// source: dump.cs lines 536404-536503

public class WorldNewsScreen : MonoBehaviour // TypeDefIndex: 10544
{
	// Fields
	private WorldNewsScreen.NewsFeedTabs currentlySelectedTab; // 0x18
	private Dictionary<WorldNewsScreen.NewsFeedTabs, Transform> tabButtons; // 0x20
	private Dictionary<WorldNewsScreen.NewsFeedTabs, Transform> tabContents; // 0x28
	private Dictionary<int, StatContainer> topGoalScorers; // 0x30
	private Dictionary<int, StatContainer> topAssistPlayers; // 0x38
	private List<Transfer> transferStats; // 0x40
	private Nullable<DateTime> lastStatisticsDataLoadTime; // 0x48
	private Nullable<DateTime> lastTransfersDataLoadTime; // 0x58

	// Methods

	// RVA: 0x15906CC Offset: 0x15906CC VA: 0x15906CC
	public void Awake() { }

	// RVA: 0x1590CBC Offset: 0x1590CBC VA: 0x1590CBC
	private static void DeleteAtIndex(int index) { }

	// RVA: 0x1590D54 Offset: 0x1590D54 VA: 0x1590D54
	public static void DeleteAllMessages() { }

	// RVA: 0x1590788 Offset: 0x1590788 VA: 0x1590788
	private void InitialiseTabs() { }

	// RVA: 0x1590DF4 Offset: 0x1590DF4 VA: 0x1590DF4
	private void SwitchTabs(WorldNewsScreen.NewsFeedTabs selectedTab) { }

	// RVA: 0x15913AC Offset: 0x15913AC VA: 0x15913AC
	public static void Refresh() { }

	// RVA: 0x1591470 Offset: 0x1591470 VA: 0x1591470
	public void DrawNewsScreen(bool updateReadCount = False) { }

	// RVA: 0x1591A04 Offset: 0x1591A04 VA: 0x1591A04
	private void DisplayMessage(Message msg, Transform parent, int index, bool updateRead) { }

	// RVA: 0x15922C0 Offset: 0x15922C0 VA: 0x15922C0
	private bool CheckIfAwardMessage(MessageID ID) { }

	// RVA: 0x1591AB4 Offset: 0x1591AB4 VA: 0x1591AB4
	public void UpdateOverviewBlob() { }

	// RVA: 0x1592EDC Offset: 0x1592EDC VA: 0x1592EDC
	private void UpdateMessagesBlob(bool unopenedMessage, GameObject messageBlob) { }

	// RVA: 0x1591CE8 Offset: 0x1591CE8 VA: 0x1591CE8
	private void DrawPlayerHeadline(Message msg, Transform parent, int index) { }

	// RVA: 0x15929EC Offset: 0x15929EC VA: 0x15929EC
	private void DrawCompetitionHeadline(Message msg, Transform parent, int index) { }

	// RVA: 0x159244C Offset: 0x159244C VA: 0x159244C
	private void DrawAwardHeadline(Message msg, Transform parent, int index) { }

	// RVA: 0x1593484 Offset: 0x1593484 VA: 0x1593484
	private void SetButton(GameObject button, Message msg) { }

	// RVA: 0x1592FBC Offset: 0x1592FBC VA: 0x1592FBC
	private void DrawClubs(short clubID1, short clubID2, GameObject row) { }

	// RVA: 0x1593A6C Offset: 0x1593A6C VA: 0x1593A6C
	private void LoadStatisticsDataIfRequired() { }

	// RVA: 0x15941F0 Offset: 0x15941F0 VA: 0x15941F0
	private void LoadTransfersDataIfRequired() { }

	// RVA: 0x1591384 Offset: 0x1591384 VA: 0x1591384
	public void DrawStatsPageIfSelectedTab() { }

	// RVA: 0x1594360 Offset: 0x1594360 VA: 0x1594360
	private void DrawStatsPage() { }

	// RVA: 0x1591398 Offset: 0x1591398 VA: 0x1591398
	public void DrawTransfersPageIfSelectedTab() { }

	// RVA: 0x1594554 Offset: 0x1594554 VA: 0x1594554
	private void DrawTransfersPage() { }

	// RVA: 0x15945DC Offset: 0x15945DC VA: 0x15945DC
	private void PopulateTopTransfersPanel(Transform panel, List<Transfer> transfers) { }

	// RVA: 0x1594EB8 Offset: 0x1594EB8 VA: 0x1594EB8
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60370 Offset: 0xE60370 VA: 0xE60370
	// RVA: 0x1594EC0 Offset: 0x1594EC0 VA: 0x1594EC0
	private void <InitialiseTabs>b__12_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60380 Offset: 0xE60380 VA: 0xE60380
	// RVA: 0x1594EC8 Offset: 0x1594EC8 VA: 0x1594EC8
	private void <InitialiseTabs>b__12_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60390 Offset: 0xE60390 VA: 0xE60390
	// RVA: 0x1594ED0 Offset: 0x1594ED0 VA: 0x1594ED0
	private void <InitialiseTabs>b__12_2() { }
}

// Namespace: 
