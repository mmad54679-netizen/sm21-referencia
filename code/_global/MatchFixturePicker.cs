// namespace: (global)
// kind: class
// source: dump.cs lines 445269-445382

public class MatchFixturePicker : MonoBehaviour // TypeDefIndex: 8497
{
	// Fields
	public GameObject clubSelectScreen; // 0x18
	public GameObject tacticsSelectScreen; // 0x20
	[SpaceAttribute] // RVA: 0xE3E1A0 Offset: 0xE3E1A0 VA: 0xE3E1A0
	public RectTransform homeCountryScrollview; // 0x28
	public RectTransform awayCountryScrollview; // 0x30
	public RectTransform homeLeagueScrollview; // 0x38
	public RectTransform awayLeagueScrollview; // 0x40
	public RectTransform homeClubScrollview; // 0x48
	public RectTransform awayClubScrollview; // 0x50
	[SpaceAttribute] // RVA: 0xE3E1B0 Offset: 0xE3E1B0 VA: 0xE3E1B0
	public Button next1Button; // 0x58
	public Button next2Button; // 0x60
	public Button backButton; // 0x68
	public Button changeViewButton; // 0x70
	[SpaceAttribute] // RVA: 0xE3E1C0 Offset: 0xE3E1C0 VA: 0xE3E1C0
	public InputField customPlayerInput; // 0x78
	[SpaceAttribute] // RVA: 0xE3E1D0 Offset: 0xE3E1D0 VA: 0xE3E1D0
	private cTactics homeTacticsObject; // 0x80
	private cTactics awayTacticsObject; // 0x88
	private int homeCountryID; // 0x90
	private int awayCountryID; // 0x94
	private int homeLeagueID; // 0x98
	private int awayLeagueID; // 0x9C
	private short homeClubID; // 0xA0
	private short awayClubID; // 0xA2
	public Game fakeGame; // 0xA8
	public UI UIRef; // 0xB0
	public Fixture fakeFixture; // 0xB8
	private bool homeTacticsShown; // 0xC0

	// Methods

	// RVA: 0x143C9F4 Offset: 0x143C9F4 VA: 0x143C9F4
	private void Awake() { }

	// RVA: 0x143CA78 Offset: 0x143CA78 VA: 0x143CA78
	private void Start() { }

	[IteratorStateMachineAttribute] // RVA: 0xE4CCEC Offset: 0xE4CCEC VA: 0xE4CCEC
	// RVA: 0x143CC5C Offset: 0x143CC5C VA: 0x143CC5C
	private IEnumerator Init() { }

	// RVA: 0x143CCF8 Offset: 0x143CCF8 VA: 0x143CCF8
	private void Update() { }

	// RVA: 0x143CD44 Offset: 0x143CD44 VA: 0x143CD44
	private void DrawCountries() { }

	// RVA: 0x143D324 Offset: 0x143D324 VA: 0x143D324
	private void DrawLeague(bool home) { }

	// RVA: 0x143DBD8 Offset: 0x143DBD8 VA: 0x143DBD8
	private void DrawClubs(bool home) { }

	// RVA: 0x143CD74 Offset: 0x143CD74 VA: 0x143CD74
	private void DestroyNonTemplateRows(RectTransform parent) { }

	// RVA: 0x143CE38 Offset: 0x143CE38 VA: 0x143CE38
	private void GenerateCountryRows() { }

	// RVA: 0x143D368 Offset: 0x143D368 VA: 0x143D368
	private void GenerateHomeLeagueRows() { }

	// RVA: 0x143D7A0 Offset: 0x143D7A0 VA: 0x143D7A0
	private void GenerateAwayLeagueRows() { }

	// RVA: 0x143DC1C Offset: 0x143DC1C VA: 0x143DC1C
	private void GenerateHomeClubRows() { }

	// RVA: 0x143E058 Offset: 0x143E058 VA: 0x143E058
	private void GenerateAwayClubRows() { }

	// RVA: 0x143E4BC Offset: 0x143E4BC VA: 0x143E4BC
	private void CreateFakeGame() { }

	// RVA: 0x143EB98 Offset: 0x143EB98 VA: 0x143EB98
	private void OpenTactics() { }

	// RVA: 0x143EBF8 Offset: 0x143EBF8 VA: 0x143EBF8
	public cTactics GetTeamTactics(bool home) { }

	// RVA: 0x143CBC4 Offset: 0x143CBC4 VA: 0x143CBC4
	private void SwapTacticsView() { }

	// RVA: 0x143EE60 Offset: 0x143EE60 VA: 0x143EE60
	private int SearchForPlayer(string searchString) { }

	// RVA: 0x143F56C Offset: 0x143F56C VA: 0x143F56C
	private void LoadIntoMatch() { }

	// RVA: 0x143F774 Offset: 0x143F774 VA: 0x143F774
	private Team TacticsToTeam(cTactics tacticsIn, Team teamOut) { }

	// RVA: 0x143FA94 Offset: 0x143FA94 VA: 0x143FA94
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CD50 Offset: 0xE4CD50 VA: 0xE4CD50
	// RVA: 0x143FAAC Offset: 0x143FAAC VA: 0x143FAAC
	private void <Start>b__26_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CD60 Offset: 0xE4CD60 VA: 0xE4CD60
	// RVA: 0x143FAD0 Offset: 0x143FAD0 VA: 0x143FAD0
	private void <Start>b__26_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4CD70 Offset: 0xE4CD70 VA: 0xE4CD70
	// RVA: 0x143FAD4 Offset: 0x143FAD4 VA: 0x143FAD4
	private void <Start>b__26_2() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE392B8 Offset: 0xE392B8 VA: 0xE392B8
