// namespace: (global)
// kind: class
// source: dump.cs lines 531215-531321

public class MatchReportScreen : MonoBehaviour // TypeDefIndex: 10428
{
	// Fields
	public Sprite goalIcon; // 0x18
	public Sprite assistIcon; // 0x20
	public Sprite yellowCardIcon; // 0x28
	public Sprite redCardIcon; // 0x30
	public Sprite injuryIcon; // 0x38
	public Sprite subIcon; // 0x40
	public bool isModal; // 0x48
	private MatchReportScreen.MatchReportTabs CurrentTab; // 0x4C
	private Fixture fixture; // 0x50
	private FixtureHelper fixtureHelper; // 0x58
	private GameObject scorePanel; // 0x60
	private GameObject homeTeamStats; // 0x68
	private GameObject awayTeamStats; // 0x70
	private GameObject lineupPlayerRow; // 0x78
	private Button continueBtn; // 0x80
	private GameObject HeaderTabs; // 0x88
	private Button homeHelperBtn; // 0x90
	private Dictionary<MatchReportScreen.MatchReportTabs, Button> TabButtons; // 0x98
	private Dictionary<MatchReportScreen.MatchReportTabs, GameObject> TabContents; // 0xA0
	private GameObject continueBtnDiabled; // 0xA8
	public GameObject gameCanvasDesktop; // 0xB0
	public GameObject overlayCanvasDesktop; // 0xB8
	private GameObject matchEventsContainer; // 0xC0
	private Dictionary<int, MatchReportPlayer> homePlayers; // 0xC8
	private Dictionary<int, MatchReportPlayer> awayPlayers; // 0xD0
	private List<int[]> matchEvents; // 0xD8
	private const int MATCH_STATS_TAB = 1;
	private const int AWAY_STATS_TAB = 2;
	private const int HOME_STATS_TAB = 3;
	private const byte numCols = 7;
	private const byte numRows = 9;
	private FixtureKitHelper fixtureKitHelper; // 0xE0
	private MatchReportSponsor matchReportSponsor; // 0xE8
	private bool ShowAd; // 0xF0
	private byte currentFormationID; // 0xF1

	// Methods

	// RVA: 0x1444550 Offset: 0x1444550 VA: 0x1444550
	public void Update() { }

	// RVA: 0x1444554 Offset: 0x1444554 VA: 0x1444554
	public void InitMatchReportScreen(bool modal = False) { }

	// RVA: 0x1444DEC Offset: 0x1444DEC VA: 0x1444DEC
	private void DrawScorePanel(Fixture fix) { }

	// RVA: 0x1445DA0 Offset: 0x1445DA0 VA: 0x1445DA0
	private void DrawCompDetailsPanel(Fixture fix) { }

	// RVA: 0x1446340 Offset: 0x1446340 VA: 0x1446340
	public void DrawMatchReport(Fixture fix) { }

	// RVA: 0x14477C8 Offset: 0x14477C8 VA: 0x14477C8
	private void DrawHomeLineup() { }

	// RVA: 0x1448784 Offset: 0x1448784 VA: 0x1448784
	private void DrawAwayLineup() { }

	// RVA: 0x1449728 Offset: 0x1449728 VA: 0x1449728
	private void DrawSubs(GameObject container, FixturePlayer[] _Lineup, MatchReportScreen.MatchReportTeam team) { }

	// RVA: 0x1445824 Offset: 0x1445824 VA: 0x1445824
	private void DrawAggPenPanel() { }

	// RVA: 0x144A274 Offset: 0x144A274 VA: 0x144A274
	private void DrawManOfMatch() { }

	// RVA: 0x144A5EC Offset: 0x144A5EC VA: 0x144A5EC
	private void DrawMatchEventsTimeline() { }

	// RVA: 0x1447684 Offset: 0x1447684 VA: 0x1447684
	private void DrawOverviewTab() { }

	// RVA: 0x144BDD8 Offset: 0x144BDD8 VA: 0x144BDD8
	private void DrawMatchStats() { }

	// RVA: 0x144B314 Offset: 0x144B314 VA: 0x144B314
	private void DrawMatchEvents() { }

	// RVA: 0x144CEE4 Offset: 0x144CEE4 VA: 0x144CEE4
	private void SwitchTabs(MatchReportScreen.MatchReportTabs selectedTab) { }

	// RVA: 0x1446934 Offset: 0x1446934 VA: 0x1446934
	private void FillFixtureData() { }

	// RVA: 0x14476B8 Offset: 0x14476B8 VA: 0x14476B8
	private void DrawPlayerRatings() { }

	// RVA: 0x144D23C Offset: 0x144D23C VA: 0x144D23C
	private void DrawTeamsRatings(MatchReportScreen.MatchReportTeam team, GameObject container) { }

	// RVA: 0x144970C Offset: 0x144970C VA: 0x144970C
	private int SwitchPosXFormationData(int posX) { }

	// RVA: 0x144EA8C Offset: 0x144EA8C VA: 0x144EA8C
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F564 Offset: 0xE5F564 VA: 0xE5F564
	// RVA: 0x144EA9C Offset: 0x144EA9C VA: 0x144EA9C
	private void <DrawMatchReport>b__41_0() { }
}

// Namespace: 
