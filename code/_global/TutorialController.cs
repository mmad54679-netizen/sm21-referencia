// namespace: (global)
// kind: class
// source: dump.cs lines 540291-540476

public class TutorialController : MonoBehaviour // TypeDefIndex: 10647
{
	// Fields
	private static TutorialController instance; // 0x0
	public static bool DevelopmentTesting; // 0x8
	private List<int> forcedScreenTutorials; // 0x18
	private const string PrefLookupPrependKey = "TutorialShownForScreen";

	// Methods

	// RVA: 0x123BBB0 Offset: 0x123BBB0 VA: 0x123BBB0
	public void Awake() { }

	// RVA: 0x123BDF8 Offset: 0x123BDF8 VA: 0x123BDF8
	public static TutorialController GetInstance() { }

	// RVA: 0x123BEAC Offset: 0x123BEAC VA: 0x123BEAC
	private void ShowOverviewTutorial() { }

	// RVA: 0x123C2D8 Offset: 0x123C2D8 VA: 0x123C2D8
	private void ShowWorldNewsTutorial() { }

	// RVA: 0x123C48C Offset: 0x123C48C VA: 0x123C48C
	private void ShowInboxTutorial() { }

	// RVA: 0x123C640 Offset: 0x123C640 VA: 0x123C640
	private void ShowSquadTutorial() { }

	// RVA: 0x123C8D0 Offset: 0x123C8D0 VA: 0x123C8D0
	private void ShowSquadReportsTutorial() { }

	// RVA: 0x123CA30 Offset: 0x123CA30 VA: 0x123CA30
	private void ShowSquadStatsTutorial() { }

	// RVA: 0x123CB90 Offset: 0x123CB90 VA: 0x123CB90
	private void ShowTacticsTutorial() { }

	// RVA: 0x123D050 Offset: 0x123D050 VA: 0x123D050
	private void ShowTacticsInstructionsTutorial() { }

	// RVA: 0x123D54C Offset: 0x123D54C VA: 0x123D54C
	private void ShowTacticsNextFixtureTutorial() { }

	// RVA: 0x123D6AC Offset: 0x123D6AC VA: 0x123D6AC
	private void ShowScheduleTutorial() { }

	// RVA: 0x123D8F4 Offset: 0x123D8F4 VA: 0x123D8F4
	private void ShowScheduleCalendarTutorial() { }

	// RVA: 0x123DA54 Offset: 0x123DA54 VA: 0x123DA54
	private void ShowFinanceOverviewTutorial() { }

	// RVA: 0x123DD24 Offset: 0x123DD24 VA: 0x123DD24
	private void ShowFinanceGraphsTutorial() { }

	// RVA: 0x123DF78 Offset: 0x123DF78 VA: 0x123DF78
	private void ShowTransfersTutorial() { }

	// RVA: 0x123E130 Offset: 0x123E130 VA: 0x123E130
	private void ShowClubTransfersTutorial() { }

	// RVA: 0x123E2E8 Offset: 0x123E2E8 VA: 0x123E2E8
	private void ShowTransfersSearchTutorial() { }

	// RVA: 0x123E448 Offset: 0x123E448 VA: 0x123E448
	private void ShowTransfersWorldTutorial() { }

	// RVA: 0x123E5A8 Offset: 0x123E5A8 VA: 0x123E5A8
	private void ShowManagerTutorial() { }

	// RVA: 0x123E8A8 Offset: 0x123E8A8 VA: 0x123E8A8
	private void ShowManagerStatsTutorial() { }

	// RVA: 0x123EA08 Offset: 0x123EA08 VA: 0x123EA08
	private void ShowManagerBoardTutorial() { }

	// RVA: 0x123EC50 Offset: 0x123EC50 VA: 0x123EC50
	private void ShowCityOverviewTutorial() { }

	// RVA: 0x123EDB0 Offset: 0x123EDB0 VA: 0x123EDB0
	private void ShowStadiumTutorial() { }

	// RVA: 0x123EF68 Offset: 0x123EF68 VA: 0x123EF68
	private void ShowCompetitionScheduleTutorial() { }

	// RVA: 0x123F0C8 Offset: 0x123F0C8 VA: 0x123F0C8
	private void ShowCompetitionTableTutorial() { }

	// RVA: 0x123F310 Offset: 0x123F310 VA: 0x123F310
	private void ShowCompetitionResultsTutorial() { }

	// RVA: 0x123F558 Offset: 0x123F558 VA: 0x123F558
	private void ShowCompetitionHistoryTutorial() { }

	// RVA: 0x123F6B8 Offset: 0x123F6B8 VA: 0x123F6B8
	private void ShowCompetitionStatsTutorial() { }

	// RVA: 0x123F818 Offset: 0x123F818 VA: 0x123F818
	private void ShowTrainingTutorial() { }

	// RVA: 0x123FAA8 Offset: 0x123FAA8 VA: 0x123FAA8
	private void ShowTrainingReportsTutorial() { }

	// RVA: 0x123FC60 Offset: 0x123FC60 VA: 0x123FC60
	private void ShowTrainingDrillsTutorial() { }

	// RVA: 0x123FE18 Offset: 0x123FE18 VA: 0x123FE18
	private void ShowScoutTutorial() { }

	// RVA: 0x1240060 Offset: 0x1240060 VA: 0x1240060
	private void ShowScoutAssignmentsTutorial() { }

	// RVA: 0x1240260 Offset: 0x1240260 VA: 0x1240260
	private void ShowScoutReportsTutorial() { }

	// RVA: 0x12403C0 Offset: 0x12403C0 VA: 0x12403C0
	private void ShowClubZoneTutorial() { }

	// RVA: 0x1240650 Offset: 0x1240650 VA: 0x1240650
	private void ShowClubZoneFinancesTutorial() { }

	// RVA: 0x1240808 Offset: 0x1240808 VA: 0x1240808
	private void ShowClubZoneSponsorTutorial() { }

	// RVA: 0x12409C0 Offset: 0x12409C0 VA: 0x12409C0
	private void ShowYouthTutorial() { }

	// RVA: 0x1240C08 Offset: 0x1240C08 VA: 0x1240C08
	private void ShowYouthPlayersTutorial() { }

	// RVA: 0x1240DC0 Offset: 0x1240DC0 VA: 0x1240DC0
	private void ShowYouthReportsTutorial() { }

	// RVA: 0x1240F20 Offset: 0x1240F20 VA: 0x1240F20
	private void ShowClubPickerTutorial() { }

	// RVA: 0x12410D8 Offset: 0x12410D8 VA: 0x12410D8
	private void ShowSearchTutorial() { }

	// RVA: 0x1241238 Offset: 0x1241238 VA: 0x1241238
	private void ShowClubSearchTutorial() { }

	// RVA: 0x1241398 Offset: 0x1241398 VA: 0x1241398
	private void ShowWorldSearchTutorial() { }

	// RVA: 0x12414F8 Offset: 0x12414F8 VA: 0x12414F8
	public void ShowPlayerProfileTutorial() { }

	// RVA: 0x12416F8 Offset: 0x12416F8 VA: 0x12416F8
	private void ShowShopTutorial() { }

	// RVA: 0x1241980 Offset: 0x1241980 VA: 0x1241980
	private void ShowShopBundlesTutorial() { }

	// RVA: 0x1241B38 Offset: 0x1241B38 VA: 0x1241B38
	private void ShowShopCreditsTutorial() { }

	// RVA: 0x1241CF0 Offset: 0x1241CF0 VA: 0x1241CF0
	private void ShowShopCashTutorial() { }

	// RVA: 0x1241EA8 Offset: 0x1241EA8 VA: 0x1241EA8
	private void ShowShopSpotlightTutorial() { }

	// RVA: 0x124209C Offset: 0x124209C VA: 0x124209C
	private void ShowShopBoostsTutorial() { }

	// RVA: 0x1242254 Offset: 0x1242254 VA: 0x1242254
	public void ClearTutorialHistory() { }

	// RVA: 0x1242328 Offset: 0x1242328 VA: 0x1242328
	public void ClearTutorialHistoryForScreen(int screenID) { }

	// RVA: 0x12423AC Offset: 0x12423AC VA: 0x12423AC
	private bool ShowRequiredForAutomaticExecute(int screenID) { }

	// RVA: 0x1242498 Offset: 0x1242498 VA: 0x1242498
	public void ShowTutorialForScreen(int screenID, bool automaticallyExecuted) { }

	// RVA: 0x12424D4 Offset: 0x12424D4 VA: 0x12424D4
	private void ShowTutorial(int screenID) { }

	// RVA: 0x123BEA4 Offset: 0x123BEA4 VA: 0x123BEA4
	public void .ctor() { }
}

// Namespace: 
