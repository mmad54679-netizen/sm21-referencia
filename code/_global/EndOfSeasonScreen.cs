// namespace: (global)
// kind: class
// source: dump.cs lines 528433-528577

public class EndOfSeasonScreen : MonoBehaviour // TypeDefIndex: 10355
{
	// Fields
	private Button teamStatsTab; // 0x18
	private Button boardTab; // 0x20
	private Button financesTab; // 0x28
	private Button compWinnersTab; // 0x30
	private Button teamSeasonTab; // 0x38
	private Transform teamStats; // 0x40
	private Transform board; // 0x48
	private Transform finances; // 0x50
	private Transform compWinners; // 0x58
	private Transform teamOfSeason; // 0x60
	private Transform teamStatsSquadSection; // 0x68
	private Transform teamStatsRecordsSection; // 0x70
	private Transform teamPlayerOfSeason; // 0x78
	private Transform teamSeasonPitch; // 0x80
	private Dropdown countryDropdownTeam; // 0x88
	private Dropdown leagueDropdownTeam; // 0x90
	private Dropdown countryDropdownComp; // 0x98
	private Transform compHistoryContainer; // 0xA0
	private GameObject compHistoryRow; // 0xA8
	private ChosenLeague leagueToShow; // 0xB0
	private LeagueData leagueDataToShow; // 0xB8
	private List<ChosenLeague> loadedLeagues; // 0xC0
	private Button continueBtn; // 0xC8
	public Sprite fullStar; // 0xD0
	public Sprite halfStar; // 0xD8
	public Sprite emptyStar; // 0xE0

	// Methods

	// RVA: 0x14E4AF8 Offset: 0x14E4AF8 VA: 0x14E4AF8
	private void Awake() { }

	// RVA: 0x14E5384 Offset: 0x14E5384 VA: 0x14E5384
	private void Update() { }

	// RVA: 0x14E5388 Offset: 0x14E5388 VA: 0x14E5388
	private void OnEnable() { }

	// RVA: 0x14E554C Offset: 0x14E554C VA: 0x14E554C
	private void InitTranslations() { }

	// RVA: 0x14E4AFC Offset: 0x14E4AFC VA: 0x14E4AFC
	private void Init() { }

	// RVA: 0x14E6064 Offset: 0x14E6064 VA: 0x14E6064
	private void InitialiseCountryFilter() { }

	// RVA: 0x14E6438 Offset: 0x14E6438 VA: 0x14E6438
	private void UpdateCountryFilterTeam(int value) { }

	// RVA: 0x14E6644 Offset: 0x14E6644 VA: 0x14E6644
	private void UpdateCountryFilterComp(int value) { }

	// RVA: 0x14E6850 Offset: 0x14E6850 VA: 0x14E6850
	private void InitialiseLeagueFilter() { }

	// RVA: 0x14E5FAC Offset: 0x14E5FAC VA: 0x14E5FAC
	private void ChangeLeague(int leagueId = 0) { }

	// RVA: 0x14E7DE4 Offset: 0x14E7DE4 VA: 0x14E7DE4
	private void UpdateLeagueFilter(int value) { }

	// RVA: 0x14E7F1C Offset: 0x14E7F1C VA: 0x14E7F1C
	private void DrawTeamOfTheSeason() { }

	// RVA: 0x14E7FCC Offset: 0x14E7FCC VA: 0x14E7FCC
	private void DrawTeam(PlayerForBestTeamList team) { }

	// RVA: 0x14E8574 Offset: 0x14E8574 VA: 0x14E8574
	private void ClearCompHistory() { }

	// RVA: 0x14E6BA8 Offset: 0x14E6BA8 VA: 0x14E6BA8
	private void DrawCompWinners() { }

	// RVA: 0x14E8644 Offset: 0x14E8644 VA: 0x14E8644
	private void ChangeView(EndOfSeasonScreen.Tabs tab) { }

	// RVA: 0x14E538C Offset: 0x14E538C VA: 0x14E538C
	private void DrawTeamStats() { }

	// RVA: 0x14E8718 Offset: 0x14E8718 VA: 0x14E8718
	private void DrawSquadStats() { }

	// RVA: 0x14E89DC Offset: 0x14E89DC VA: 0x14E89DC
	private void DrawTeamRecords() { }

	// RVA: 0x14E8FDC Offset: 0x14E8FDC VA: 0x14E8FDC
	private void DrawPlayerOfSeason() { }

	// RVA: 0x14E927C Offset: 0x14E927C VA: 0x14E927C
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EF38 Offset: 0xE5EF38 VA: 0xE5EF38
	// RVA: 0x14E9284 Offset: 0x14E9284 VA: 0x14E9284
	private void <Init>b__31_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EF48 Offset: 0xE5EF48 VA: 0xE5EF48
	// RVA: 0x14E9360 Offset: 0x14E9360 VA: 0x14E9360
	private void <Init>b__31_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EF58 Offset: 0xE5EF58 VA: 0xE5EF58
	// RVA: 0x14E9368 Offset: 0x14E9368 VA: 0x14E9368
	private void <Init>b__31_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EF68 Offset: 0xE5EF68 VA: 0xE5EF68
	// RVA: 0x14E9370 Offset: 0x14E9370 VA: 0x14E9370
	private void <Init>b__31_3() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EF78 Offset: 0xE5EF78 VA: 0xE5EF78
	// RVA: 0x14E9378 Offset: 0x14E9378 VA: 0x14E9378
	private void <Init>b__31_4() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EF88 Offset: 0xE5EF88 VA: 0xE5EF88
	// RVA: 0x14E9380 Offset: 0x14E9380 VA: 0x14E9380
	private void <Init>b__31_5() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EF98 Offset: 0xE5EF98 VA: 0xE5EF98
	// RVA: 0x14E9388 Offset: 0x14E9388 VA: 0x14E9388
	private void <Init>b__31_6(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EFA8 Offset: 0xE5EFA8 VA: 0xE5EFA8
	// RVA: 0x14E938C Offset: 0x14E938C VA: 0x14E938C
	private void <Init>b__31_7() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EFB8 Offset: 0xE5EFB8 VA: 0xE5EFB8
	// RVA: 0x14E94C4 Offset: 0x14E94C4 VA: 0x14E94C4
	private void <Init>b__31_8(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EFC8 Offset: 0xE5EFC8 VA: 0xE5EFC8
	// RVA: 0x14E94C8 Offset: 0x14E94C8 VA: 0x14E94C8
	private void <Init>b__31_9() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EFD8 Offset: 0xE5EFD8 VA: 0xE5EFD8
	// RVA: 0x14E9600 Offset: 0x14E9600 VA: 0x14E9600
	private void <Init>b__31_10(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5EFE8 Offset: 0xE5EFE8 VA: 0xE5EFE8
	// RVA: 0x14E9604 Offset: 0x14E9604 VA: 0x14E9604
	private void <Init>b__31_11() { }
}

// Namespace: 
