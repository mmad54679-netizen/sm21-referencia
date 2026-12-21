// namespace: (global)
// kind: class
// source: dump.cs lines 513567-513999

public class PlayerProfileScreen : MonoBehaviour // TypeDefIndex: 10007
{
	// Fields
	[HeaderAttribute] // RVA: 0xE46458 Offset: 0xE46458 VA: 0xE46458
	public Text Att1Value; // 0x18
	public Text Att2Value; // 0x20
	public Text Att3Value; // 0x28
	public Text Att4Value; // 0x30
	public Text Att5Value; // 0x38
	public Text Att1Text; // 0x40
	public Text Att2Text; // 0x48
	public Text Att3Text; // 0x50
	public Text Att4Text; // 0x58
	public Text Att5Text; // 0x60
	[HeaderAttribute] // RVA: 0xE46490 Offset: 0xE46490 VA: 0xE46490
	public Text fitHeader; // 0x68
	[HeaderAttribute] // RVA: 0xE464C8 Offset: 0xE464C8 VA: 0xE464C8
	public Text actionsButtonText; // 0x70
	public Button actionsButton; // 0x78
	public static GameObject PlayerCardDetails; // 0x0
	public Sprite goldStarImg; // 0x80
	public Sprite halfGoldStarImg; // 0x88
	public Sprite noStarImg; // 0x90
	private GameObject playerInfoContainer; // 0x98
	private GameObject playerProfileNavBar; // 0xA0
	private GameObject playerProfileContent; // 0xA8
	private Dictionary<PlayerProfileScreen.PlayerTabs, GameObject> tabButtons; // 0xB0
	private static Dictionary<PlayerProfileScreen.PlayerTabs, GameObject> tabContent; // 0x8
	private Dictionary<PlayerProfileScreen.PlayerActions, GameObject> playerActions; // 0xB8
	private PlayerProfileScreen.PlayerTabs currentTab; // 0xC0
	private GameObject actionsTabs; // 0xC8
	private static PlayerProfileContractScreen contractScreen; // 0x10
	private static Dictionary<PlayerProfileScreen.BonusActions, GameObject> bonusActions; // 0x18
	private SquadList squadList; // 0xD0
	private GameObject awardPanel; // 0xD8
	private GameObject prevButton; // 0xE0
	private GameObject nextButton; // 0xE8
	private static bool ownPlayer; // 0x20
	private static bool isOutOnLoan; // 0x21
	public static int playerID; // 0x24
	private static short clubID; // 0x28
	private static short parentClubID; // 0x2A
	private static short loanClubID; // 0x2C
	private int SelectedSeasonIx; // 0xF0
	private List<string> AllStatsSeasons; // 0xF8
	private List<PlayerProfileScreen.PlayerTabs> DrawnTabs; // 0x100
	public static bool skipAnimation; // 0x2E
	public static bool skipParticles; // 0x2F
	public static GameObject ParticleObject; // 0x30

	// Methods

	// RVA: 0x10E0F08 Offset: 0x10E0F08 VA: 0x10E0F08
	public void InitPlayerProfileScreenCard(bool isOwnPlayer, int playerid, short clubid) { }

	// RVA: 0x10E0FC0 Offset: 0x10E0FC0 VA: 0x10E0FC0
	public void OpenModal(Animator anim) { }

	// RVA: 0x10E1040 Offset: 0x10E1040 VA: 0x10E1040
	public void DisplayMatchOnlyView() { }

	// RVA: 0x10E12D0 Offset: 0x10E12D0 VA: 0x10E12D0
	public void InitPlayerProfileScreen(bool isOwnPlayer, int playerid, short clubid) { }

	// RVA: 0x10E70B0 Offset: 0x10E70B0 VA: 0x10E70B0
	private void TranslatenavBar(GameObject navBar) { }

	// RVA: 0x10E70B4 Offset: 0x10E70B4 VA: 0x10E70B4
	private void InitNavBarDesktop() { }

	// RVA: 0x10E1A80 Offset: 0x10E1A80 VA: 0x10E1A80
	private void InitNavBar() { }

	// RVA: 0x10E7038 Offset: 0x10E7038 VA: 0x10E7038
	private void InitScreens() { }

	// RVA: 0x10E2E78 Offset: 0x10E2E78 VA: 0x10E2E78
	private void InitActionsMenu() { }

	// RVA: 0x10E7D98 Offset: 0x10E7D98 VA: 0x10E7D98
	private void GetNewCoachReport() { }

	// RVA: 0x10E7F64 Offset: 0x10E7F64 VA: 0x10E7F64
	private CoachReport GenerateCoachReport() { }

	// RVA: 0x10E92D0 Offset: 0x10E92D0 VA: 0x10E92D0
	private void InitCoachReport() { }

	// RVA: 0x10E9520 Offset: 0x10E9520 VA: 0x10E9520
	private void TranslateCoachReport() { }

	// RVA: 0x10E9524 Offset: 0x10E9524 VA: 0x10E9524
	private void TranslatePlayerProfile() { }

	// RVA: 0x10E9528 Offset: 0x10E9528 VA: 0x10E9528
	private void TranslateProfileContent() { }

	// RVA: 0x10E952C Offset: 0x10E952C VA: 0x10E952C
	private void TranslateScoutReportContent() { }

	// RVA: 0x10E9530 Offset: 0x10E9530 VA: 0x10E9530
	private void RequestCoachReport(int playerID) { }

	// RVA: 0x10E96CC Offset: 0x10E96CC VA: 0x10E96CC
	private void CompleteReport(int PlayerID) { }

	// RVA: 0x10E99E8 Offset: 0x10E99E8 VA: 0x10E99E8
	private void CompleteCoachReportCallback(UnityWebRequest response) { }

	// RVA: 0x10E9820 Offset: 0x10E9820 VA: 0x10E9820
	private int GetCompleteCoachReportCost() { }

	// RVA: 0x10E9E04 Offset: 0x10E9E04 VA: 0x10E9E04
	private int getPlayerCreditValue(int playerid) { }

	// RVA: 0x10E5A94 Offset: 0x10E5A94 VA: 0x10E5A94
	public static void InitBonusActionsMenu() { }

	// RVA: 0x10ECA60 Offset: 0x10ECA60 VA: 0x10ECA60
	public static void DrawSuspensionsPanel() { }

	// RVA: 0x10EA314 Offset: 0x10EA314 VA: 0x10EA314
	public static void DrawMoralePanel() { }

	// RVA: 0x10ED7B8 Offset: 0x10ED7B8 VA: 0x10ED7B8
	public static void DrawChemistryPanel() { }

	// RVA: 0x10EAE2C Offset: 0x10EAE2C VA: 0x10EAE2C
	public static void DrawFitnessPanel() { }

	// RVA: 0x10F0B90 Offset: 0x10F0B90 VA: 0x10F0B90
	public static void RefreshBoostAmountPanel(GameObject modal, string type, int playerID, int boostAmount) { }

	// RVA: 0x10EF274 Offset: 0x10EF274 VA: 0x10EF274
	private static void DrawPlayerStats() { }

	// RVA: 0x10EED30 Offset: 0x10EED30 VA: 0x10EED30
	private static void DrawPlayerConcerns() { }

	// RVA: 0x10F1628 Offset: 0x10F1628 VA: 0x10F1628
	public static void InitFitnessMoraleOtherTeamPlayer() { }

	// RVA: 0x10F1CAC Offset: 0x10F1CAC VA: 0x10F1CAC
	public void ShowPlayer(int id, bool isOwnPlayer) { }

	// RVA: 0x10F32A0 Offset: 0x10F32A0 VA: 0x10F32A0
	private void SetupToolTipHandler() { }

	// RVA: 0x10F1F48 Offset: 0x10F1F48 VA: 0x10F1F48
	private void DrawTransferStatus() { }

	// RVA: 0x10EA22C Offset: 0x10EA22C VA: 0x10EA22C
	public static void DrawPlayerBasicInfo() { }

	// RVA: 0x10F33D8 Offset: 0x10F33D8 VA: 0x10F33D8
	private static List<double> GetPlayerHistoryData(int playerID) { }

	// RVA: 0x10F23D0 Offset: 0x10F23D0 VA: 0x10F23D0
	private static void DrawProfileContent(int playerID) { }

	// RVA: 0x10F352C Offset: 0x10F352C VA: 0x10F352C
	private void DrawDesktopReportPanel(int playerID) { }

	// RVA: 0x10F4604 Offset: 0x10F4604 VA: 0x10F4604
	private void DrawPitchPositions() { }

	// RVA: 0x10F4C98 Offset: 0x10F4C98 VA: 0x10F4C98
	private int SwitchPosXFormationData(int posX) { }

	// RVA: 0x10F4CB4 Offset: 0x10F4CB4 VA: 0x10F4CB4
	private void DrawHistoryContent() { }

	// RVA: 0x10F9948 Offset: 0x10F9948 VA: 0x10F9948
	private int DrawPlayersTransfer(IEnumerable<Transfer> transferList, GameObject statsPanel) { }

	// RVA: 0x10F9C34 Offset: 0x10F9C34 VA: 0x10F9C34
	private void drawTransferPlayerRow(GameObject statsPanel, int playerID, short OldclubID, short NewclubID, int amount, DateTime date) { }

	// RVA: 0x10FA01C Offset: 0x10FA01C VA: 0x10FA01C
	private void PrevSeasonBtnHandler() { }

	// RVA: 0x10FA2B4 Offset: 0x10FA2B4 VA: 0x10FA2B4
	private void NextSeasonBtnHandler() { }

	// RVA: 0x10F7808 Offset: 0x10F7808 VA: 0x10F7808
	private int DrawStatsRows(PlayerCareerStats AllStats, GameObject statsRow, GameObject statsPanel, string SeasonToShow) { }

	// RVA: 0x10F930C Offset: 0x10F930C VA: 0x10F930C
	private void DrawSeasonAwards(string seasonID) { }

	// RVA: 0x10FAEEC Offset: 0x10FAEEC VA: 0x10FAEEC
	private void SwitchHistoryTabs(PlayerProfileScreen.StatsTabs selectedTab) { }

	// RVA: 0x10FA570 Offset: 0x10FA570 VA: 0x10FA570
	private void DrawAwardRows(List<PlayerAwardContainer> awards, GameObject awardRow, GameObject awardPanel) { }

	// RVA: 0x10FBB2C Offset: 0x10FBB2C VA: 0x10FBB2C
	private void DrawAttributesContent(int playerID, bool isOwnPlayer) { }

	// RVA: 0x10FD098 Offset: 0x10FD098 VA: 0x10FD098
	private void drawAttributeRows(GameObject helper, GameObject parent, Dictionary<int, KeyValuePair<string, float>> data, bool isOwnPlayer) { }

	// RVA: 0x10FE2D8 Offset: 0x10FE2D8 VA: 0x10FE2D8
	private void DrawRadarChart() { }

	// RVA: 0x10FE580 Offset: 0x10FE580 VA: 0x10FE580
	private void DrawScoutReportContent(int playerId) { }

	// RVA: 0x11016D8 Offset: 0x11016D8 VA: 0x11016D8
	private void showLoanedPlayerActionTabs(int playerID) { }

	// RVA: 0x10F2E68 Offset: 0x10F2E68 VA: 0x10F2E68
	private void ShowOwnPlayerActionTabs(int playerID) { }

	// RVA: 0x10DF164 Offset: 0x10DF164 VA: 0x10DF164
	public void ShowOtherPlayerActionTabs() { }

	// RVA: 0x10DD33C Offset: 0x10DD33C VA: 0x10DD33C
	public void RefreshActionTabButtons() { }

	// RVA: 0x10DFA1C Offset: 0x10DFA1C VA: 0x10DFA1C
	public void HideOfferContractBtn() { }

	// RVA: 0x11017E0 Offset: 0x11017E0 VA: 0x11017E0
	public void ShowContractNegotiations() { }

	// RVA: 0x1101864 Offset: 0x1101864 VA: 0x1101864
	public void ShowTransferRespondOffers() { }

	// RVA: 0x11018E8 Offset: 0x11018E8 VA: 0x11018E8
	private void ScoutPlayer() { }

	// RVA: 0x1101BB4 Offset: 0x1101BB4 VA: 0x1101BB4
	private void AddToTransferList() { }

	// RVA: 0x1101FE8 Offset: 0x1101FE8 VA: 0x1101FE8
	private void RemoveFromTransferList() { }

	// RVA: 0x11022DC Offset: 0x11022DC VA: 0x11022DC
	private void AddToLoanList() { }

	// RVA: 0x11025C4 Offset: 0x11025C4 VA: 0x11025C4
	private void RemoveFromLoanList() { }

	// RVA: 0x11027F8 Offset: 0x11027F8 VA: 0x11027F8
	private void AddToShortlist() { }

	// RVA: 0x110293C Offset: 0x110293C VA: 0x110293C
	private void RemoveFromShortlist() { }

	// RVA: 0x1102A7C Offset: 0x1102A7C VA: 0x1102A7C
	private void LifeContract() { }

	// RVA: 0x1102BC4 Offset: 0x1102BC4 VA: 0x1102BC4
	private void LifeContractCallback(UnityWebRequest response) { }

	// RVA: 0x1102DC4 Offset: 0x1102DC4 VA: 0x1102DC4
	private void MoveToFirstTeam() { }

	// RVA: 0x1103134 Offset: 0x1103134 VA: 0x1103134
	private void MoveToReserveTeam() { }

	// RVA: 0x1103498 Offset: 0x1103498 VA: 0x1103498
	private void InitSelectSquad() { }

	// RVA: 0x110387C Offset: 0x110387C VA: 0x110387C
	public void ComparePlayer(int player2) { }

	// RVA: 0x1103B8C Offset: 0x1103B8C VA: 0x1103B8C
	private void DrawStatBars(int playerID1, int playerID2) { }

	// RVA: 0x110407C Offset: 0x110407C VA: 0x110407C
	private void SetupStatTitles(bool isKeeper) { }

	// RVA: 0x110475C Offset: 0x110475C VA: 0x110475C
	private float GetPercentageDiff(float num1, float num2) { }

	// RVA: 0x11045B0 Offset: 0x11045B0 VA: 0x11045B0
	private void updateStatsBarWidth(GameObject statBar, float player1Val, float player2Val) { }

	// RVA: 0x1104808 Offset: 0x1104808 VA: 0x1104808
	public static void HealPlayer(int amount, bool ShouldSkip = False, bool ShouldSkipParticles = False) { }

	// RVA: 0x1104988 Offset: 0x1104988 VA: 0x1104988
	private static void HealPlayerCallback(UnityWebRequest response) { }

	// RVA: 0x11053E8 Offset: 0x11053E8 VA: 0x11053E8
	public static void ChemistryBoostPlayer(int amount, bool ShouldSkip = False, bool ShouldSkipParticles = False) { }

	// RVA: 0x1105568 Offset: 0x1105568 VA: 0x1105568
	private static void ChemistryBoostPlayerCallback(UnityWebRequest response) { }

	// RVA: 0x10E9858 Offset: 0x10E9858 VA: 0x10E9858
	private static void ShowNotEnoughCreditsModal() { }

	// RVA: 0x1105FDC Offset: 0x1105FDC VA: 0x1105FDC
	public static void ReduceSuspension(int amount, bool ShouldSkip = False) { }

	// RVA: 0x110610C Offset: 0x110610C VA: 0x110610C
	private static void ReduceSuspensionCallback(UnityWebRequest response) { }

	// RVA: 0x1106C6C Offset: 0x1106C6C VA: 0x1106C6C
	public static void BoostMoral(int amount, bool ShouldSkip = False) { }

	// RVA: 0x1106DD4 Offset: 0x1106DD4 VA: 0x1106DD4
	private static void BoostMoralCallback(UnityWebRequest response) { }

	// RVA: 0x1107384 Offset: 0x1107384 VA: 0x1107384
	public static void BoostFitness(int amount, bool ShouldSkip = False) { }

	// RVA: 0x11074E8 Offset: 0x11074E8 VA: 0x11074E8
	private static void BoostFitnessCallback(UnityWebRequest response) { }

	// RVA: 0x1107B6C Offset: 0x1107B6C VA: 0x1107B6C
	private void RecallFromLoan() { }

	// RVA: 0x1107D64 Offset: 0x1107D64 VA: 0x1107D64
	public void RedrawRadarChart() { }

	// RVA: 0x10F252C Offset: 0x10F252C VA: 0x10F252C
	public void SwitchTab(PlayerProfileScreen.PlayerTabs selectedTab) { }

	// RVA: 0x1107E18 Offset: 0x1107E18 VA: 0x1107E18
	public void DrawContractTabContent() { }

	// RVA: 0x1108B20 Offset: 0x1108B20 VA: 0x1108B20
	private void DrawSquadStatus() { }

	// RVA: 0x1108D94 Offset: 0x1108D94 VA: 0x1108D94
	private void DrawChangeSquadStatus(bool ownClub) { }

	// RVA: 0x10E7FF8 Offset: 0x10E7FF8 VA: 0x10E7FF8
	public void DrawCoachreport() { }

	// RVA: 0x110916C Offset: 0x110916C VA: 0x110916C
	private void DrawCoachReportInProgressContent() { }

	// RVA: 0x10E9CDC Offset: 0x10E9CDC VA: 0x10E9CDC
	private int GetDaysRemainingUntilCoachReportComplete() { }

	// RVA: 0x1109170 Offset: 0x1109170 VA: 0x1109170
	private void DrawCoachReportStarRating(CoachReport report) { }

	// RVA: 0x1109174 Offset: 0x1109174 VA: 0x1109174
	private void DrawCoachReportSimilarPlayers(CoachReport report) { }

	// RVA: 0x10E93A0 Offset: 0x10E93A0 VA: 0x10E93A0
	private PlayerProfileScreen.CoachReportStatus GetReportStatus() { }

	// RVA: 0x1109178 Offset: 0x1109178 VA: 0x1109178
	public void .ctor() { }

	// RVA: 0x1109210 Offset: 0x1109210 VA: 0x1109210
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BDB0 Offset: 0xE5BDB0 VA: 0xE5BDB0
	// RVA: 0x1109214 Offset: 0x1109214 VA: 0x1109214
	private void <InitNavBar>b__51_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BDC0 Offset: 0xE5BDC0 VA: 0xE5BDC0
	// RVA: 0x110921C Offset: 0x110921C VA: 0x110921C
	private void <InitNavBar>b__51_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BDD0 Offset: 0xE5BDD0 VA: 0xE5BDD0
	// RVA: 0x1109224 Offset: 0x1109224 VA: 0x1109224
	private void <InitNavBar>b__51_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BDE0 Offset: 0xE5BDE0 VA: 0xE5BDE0
	// RVA: 0x1109228 Offset: 0x1109228 VA: 0x1109228
	private void <InitNavBar>b__51_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BDF0 Offset: 0xE5BDF0 VA: 0xE5BDF0
	// RVA: 0x1109230 Offset: 0x1109230 VA: 0x1109230
	private void <InitNavBar>b__51_4() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BE00 Offset: 0xE5BE00 VA: 0xE5BE00
	// RVA: 0x1109238 Offset: 0x1109238 VA: 0x1109238
	private void <InitNavBar>b__51_5() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BE10 Offset: 0xE5BE10 VA: 0xE5BE10
	// RVA: 0x110923C Offset: 0x110923C VA: 0x110923C
	private void <InitNavBar>b__51_6() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BE20 Offset: 0xE5BE20 VA: 0xE5BE20
	// RVA: 0x1109244 Offset: 0x1109244 VA: 0x1109244
	private void <InitNavBar>b__51_7() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BE30 Offset: 0xE5BE30 VA: 0xE5BE30
	// RVA: 0x110924C Offset: 0x110924C VA: 0x110924C
	private void <DrawHistoryContent>b__84_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BE40 Offset: 0xE5BE40 VA: 0xE5BE40
	// RVA: 0x1109250 Offset: 0x1109250 VA: 0x1109250
	private void <DrawHistoryContent>b__84_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BE50 Offset: 0xE5BE50 VA: 0xE5BE50
	// RVA: 0x1109254 Offset: 0x1109254 VA: 0x1109254
	private void <DrawHistoryContent>b__84_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BE60 Offset: 0xE5BE60 VA: 0xE5BE60
	// RVA: 0x110925C Offset: 0x110925C VA: 0x110925C
	private void <DrawHistoryContent>b__84_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BE70 Offset: 0xE5BE70 VA: 0xE5BE70
	// RVA: 0x1109264 Offset: 0x1109264 VA: 0x1109264
	private void <DrawHistoryContent>b__84_4() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BE80 Offset: 0xE5BE80 VA: 0xE5BE80
	// RVA: 0x110926C Offset: 0x110926C VA: 0x110926C
	private void <DrawHistoryContent>b__84_5() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BE90 Offset: 0xE5BE90 VA: 0xE5BE90
	// RVA: 0x1109274 Offset: 0x1109274 VA: 0x1109274
	private void <DrawHistoryContent>b__84_6() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BEA0 Offset: 0xE5BEA0 VA: 0xE5BEA0
	// RVA: 0x110927C Offset: 0x110927C VA: 0x110927C
	private void <ComparePlayer>b__116_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BEB0 Offset: 0xE5BEB0 VA: 0xE5BEB0
	// RVA: 0x1109280 Offset: 0x1109280 VA: 0x1109280
	private void <DrawChangeSquadStatus>b__140_0(ePlayerSquadStatus newSquadStatus) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BEC0 Offset: 0xE5BEC0 VA: 0xE5BEC0
	// RVA: 0x11093B8 Offset: 0x11093B8 VA: 0x11093B8
	private void <DrawCoachreport>b__141_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5BED0 Offset: 0xE5BED0 VA: 0xE5BED0
	// RVA: 0x11093DC Offset: 0x11093DC VA: 0x11093DC
	private void <DrawCoachreport>b__141_2() { }
}

// Namespace: 
