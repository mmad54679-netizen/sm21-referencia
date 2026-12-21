// namespace: (global)
// kind: class
// source: dump.cs lines 532009-532130

public class CalendarScreen : MonoBehaviour // TypeDefIndex: 10455
{
	// Fields
	public static bool CalendarHasChangedSchedule; // 0x0
	private const int NumCells = 42;
	private const int NumDaysAfterSeasonStartForLastFriendlyFixtures = 14;
	private const string DateFormat = "dd-MM-yyyy";
	private Transform container; // 0x18
	private Transform grid; // 0x20
	private Transform gridDaysOfWeek; // 0x28
	private GameObject prefabBlankDiffMonth; // 0x30
	private GameObject prefabBlankDay; // 0x38
	private GameObject prefabFriendlyCancel; // 0x40
	private GameObject prefabFriendlyCreate; // 0x48
	private GameObject prefabMatchDay; // 0x50
	private Text monthYearText; // 0x58
	private Button leftButton; // 0x60
	private Button rightButton; // 0x68
	private DateTime seasonStartDate; // 0x70
	private DateTime currentlySelectedDate; // 0x78
	private DateTime lastFixtureDate; // 0x80
	private DateTime firstFixtureAllowedDate; // 0x88
	private DateTime lastKnownGameDate; // 0x90
	private DateTime lastFriendlyAllowedDate; // 0x98
	private List<ClubScheduleInfo> schedule; // 0xA0
	private Dictionary<string, Transform> cellsPool; // 0xA8
	private Dictionary<string, Transform> injectedPrefabsPool; // 0xB0
	private Dictionary<string, Fixture> friendlyFixtures; // 0xB8
	private short managedClubId; // 0xC0
	private int clubContinentId; // 0xC4

	// Methods

	// RVA: 0x1352870 Offset: 0x1352870 VA: 0x1352870
	public void Awake() { }

	// RVA: 0x1352BA0 Offset: 0x1352BA0 VA: 0x1352BA0
	private void Translate() { }

	// RVA: 0x1352F7C Offset: 0x1352F7C VA: 0x1352F7C
	public void OnEnable() { }

	// RVA: 0x1353114 Offset: 0x1353114 VA: 0x1353114
	private void LoadScheduleData() { }

	// RVA: 0x13532F4 Offset: 0x13532F4 VA: 0x13532F4
	private void DrawNextMonth() { }

	// RVA: 0x13534B4 Offset: 0x13534B4 VA: 0x13534B4
	private void DrawPreviousMonth() { }

	// RVA: 0x1353270 Offset: 0x1353270 VA: 0x1353270
	private void DrawCurrentMonth() { }

	// RVA: 0x13534BC Offset: 0x13534BC VA: 0x13534BC
	private void DrawStartMonth() { }

	// RVA: 0x13534CC Offset: 0x13534CC VA: 0x13534CC
	private void DrawEndMonth() { }

	// RVA: 0x13532FC Offset: 0x13532FC VA: 0x13532FC
	private void DrawMonth(int monthOffset = 0) { }

	// RVA: 0x1353668 Offset: 0x1353668 VA: 0x1353668
	private void UpdateMonthYearText() { }

	// RVA: 0x1353758 Offset: 0x1353758 VA: 0x1353758
	private void DrawDays(DateTime scheduleStartDateForView) { }

	// RVA: 0x1353880 Offset: 0x1353880 VA: 0x1353880
	private void DrawFixtures(DateTime scheduleStartDateForView, DateTime scheduleEndDateForView) { }

	// RVA: 0x1354770 Offset: 0x1354770 VA: 0x1354770
	private void CancelClick(string fixtureKey) { }

	// RVA: 0x1354904 Offset: 0x1354904 VA: 0x1354904
	private void CancelFriendly(string fixtureKey) { }

	// RVA: 0x1354B40 Offset: 0x1354B40 VA: 0x1354B40
	private List<short> GetOmittedClubsForClubPicker() { }

	// RVA: 0x1354C94 Offset: 0x1354C94 VA: 0x1354C94
	private void ArrangeClick(string cellName) { }

	// RVA: 0x1354D84 Offset: 0x1354D84 VA: 0x1354D84
	private void ArrangeFriendly(short pickedClubId, string cellName) { }

	// RVA: 0x1354FD8 Offset: 0x1354FD8 VA: 0x1354FD8
	private void SendArrangeFriendlyTracking(short pickedClubId) { }

	// RVA: 0x1353A38 Offset: 0x1353A38 VA: 0x1353A38
	private void InjectCellAccordingToDate(Transform gridCell, DateTime dayDate) { }

	// RVA: 0x1353FB8 Offset: 0x1353FB8 VA: 0x1353FB8
	private void InjectCellAccordingToFixture(Transform cell, ClubScheduleInfo scheduleItem) { }

	// RVA: 0x13534F0 Offset: 0x13534F0 VA: 0x13534F0
	private void ClearMonth() { }

	// RVA: 0x13534DC Offset: 0x13534DC VA: 0x13534DC
	private int GetCellIndex(DayOfWeek dayOfWeek) { }

	// RVA: 0x13550E8 Offset: 0x13550E8 VA: 0x13550E8
	private Color GetResultBoxColour(Fixture fixture) { }

	// RVA: 0x1355254 Offset: 0x1355254 VA: 0x1355254
	private string GetScoreText(Fixture fixture) { }

	// RVA: 0x1355300 Offset: 0x1355300 VA: 0x1355300
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F594 Offset: 0xE5F594 VA: 0xE5F594
	// RVA: 0x1355308 Offset: 0x1355308 VA: 0x1355308
	private void <Awake>b__27_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5F5A4 Offset: 0xE5F5A4 VA: 0xE5F5A4
	// RVA: 0x1355310 Offset: 0x1355310 VA: 0x1355310
	private void <Awake>b__27_1() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3BC88 Offset: 0xE3BC88 VA: 0xE3BC88
