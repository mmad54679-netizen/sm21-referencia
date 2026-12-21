// namespace: (global)
// kind: class
// source: dump.cs lines 537661-537788

internal class SquadList : MonoBehaviour // TypeDefIndex: 10579
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE478F0 Offset: 0xE478F0 VA: 0xE478F0
	private OnPlayerSelected <Callback>k__BackingField; // 0x18
	private GameObject screen; // 0x20
	private GameObject panel; // 0x28
	private short clubID; // 0x30
	private GameObject SelectedRow; // 0x38
	private int selectedPlayerID; // 0x40
	private string selectedPhotoFileName; // 0x48
	private bool drawPlayerImage; // 0x50
	private int playerCount; // 0x54
	private Dictionary<int, bool> firstTeamPlayers; // 0x58
	private List<float[]> squadStats; // 0x60
	private bool isOwnSquad; // 0x68
	private bool isSquadModal; // 0x69
	private bool[] isDrawn; // 0x70
	private int currentScreen; // 0x78
	private GameObject generalHeader; // 0x80
	private GameObject statsHeader; // 0x88
	private GameObject attrHeader; // 0x90
	private GameObject contractHeader; // 0x98
	public SquadList.SortColumn LastSortType; // 0xA0
	public bool LastSortDir; // 0xA4
	public bool SortUsed; // 0xA5
	private readonly Dictionary<int, List<int>> infoToDisplay; // 0xA8
	public Dictionary<int, string> playerPhotoFileNames; // 0xB0

	// Properties
	public OnPlayerSelected Callback { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE607F0 Offset: 0xE607F0 VA: 0xE607F0
	// RVA: 0x13984B4 Offset: 0x13984B4 VA: 0x13984B4
	public OnPlayerSelected get_Callback() { }

	[CompilerGeneratedAttribute] // RVA: 0xE60800 Offset: 0xE60800 VA: 0xE60800
	// RVA: 0x13984BC Offset: 0x13984BC VA: 0x13984BC
	public void set_Callback(OnPlayerSelected value) { }

	// RVA: 0x13947F0 Offset: 0x13947F0 VA: 0x13947F0
	public void .ctor(GameObject SquadScreen, GameObject screenPanel, int currScreen, bool ownTeam = True) { }

	// RVA: 0x13984C4 Offset: 0x13984C4 VA: 0x13984C4
	public void PopulateFirstTeamPlayers(short clubID, List<int> players) { }

	// RVA: 0x139860C Offset: 0x139860C VA: 0x139860C
	private void populatePlayerStatsData(short clubID) { }

	// RVA: 0x1396538 Offset: 0x1396538 VA: 0x1396538
	public void DrawSquad(short clubID, byte sel = 1) { }

	// RVA: 0x13991E4 Offset: 0x13991E4 VA: 0x13991E4
	private void SetupHeadingToggleButtons() { }

	// RVA: 0x1398DB4 Offset: 0x1398DB4 VA: 0x1398DB4
	private void SquadListScreenSpecifics() { }

	// RVA: 0x13998F8 Offset: 0x13998F8 VA: 0x13998F8
	private void SquadRowScreenSpecifics(GameObject playerClone, int playerID) { }

	// RVA: 0x13995E8 Offset: 0x13995E8 VA: 0x13995E8
	public void SelectPlayerRow(int playerID) { }

	// RVA: 0x1398C10 Offset: 0x1398C10 VA: 0x1398C10
	public void DrawSquadRow(int playerID, GameObject playerClone, int clubID) { }

	// RVA: 0x1395F94 Offset: 0x1395F94 VA: 0x1395F94
	public void ClearSquadList() { }

	// RVA: 0x139AE84 Offset: 0x139AE84 VA: 0x139AE84
	public static List<KeyValuePair<int, int>> SortSquadByRating(List<int> Players, bool accending = True) { }

	// RVA: 0x1398980 Offset: 0x1398980 VA: 0x1398980
	public List<KeyValuePair<int, List<int>>> SortSquadByPosAndRating(List<int> Players, bool accending = True) { }

	// RVA: 0x1397664 Offset: 0x1397664 VA: 0x1397664
	public void SquadShowFirstTeam(GameObject numDisplay) { }

	// RVA: 0x1397A5C Offset: 0x1397A5C VA: 0x1397A5C
	public void SquadShowReserveTeam(GameObject numDisplay) { }

	// RVA: 0x1397EC8 Offset: 0x1397EC8 VA: 0x1397EC8
	public void SquadShowOnLoan(GameObject numDisplay) { }

	// RVA: 0x139B064 Offset: 0x139B064 VA: 0x139B064
	public void SquadShowPlayersInPos(int position, int playerID) { }

	// RVA: 0x139B1EC Offset: 0x139B1EC VA: 0x139B1EC
	public void SortByLineup() { }

	// RVA: 0x139B3C8 Offset: 0x139B3C8 VA: 0x139B3C8
	public void SquadSortRowsByString(bool accending, SquadList.SortColumn column) { }

	// RVA: 0x139B8D4 Offset: 0x139B8D4 VA: 0x139B8D4
	public void SquadSortRowsByStats(bool accending, SquadList.SortColumn column) { }

	// RVA: 0x139C01C Offset: 0x139C01C VA: 0x139C01C
	public void SquadSortRowsByInt(bool accending, SquadList.SortColumn column) { }

	// RVA: 0x13995EC Offset: 0x13995EC VA: 0x13995EC
	public void SquadSortRowsByPosRating(bool accending) { }

	// RVA: 0x1395004 Offset: 0x1395004 VA: 0x1395004
	public void ShowPlayerInfo(int infoType) { }

	// RVA: 0x139CAF8 Offset: 0x139CAF8 VA: 0x139CAF8
	public SquadList.SortColumn GetSortColumn(string toggleName) { }

	// RVA: 0x1396CA8 Offset: 0x1396CA8 VA: 0x1396CA8
	public void SortPlayerRows(bool ascending, SquadList.SortColumn column) { }

	// RVA: 0x139D0BC Offset: 0x139D0BC VA: 0x139D0BC
	public void ChangeSquadView(Dropdown squadViewDropDown) { }

	// RVA: 0x139D20C Offset: 0x139D20C VA: 0x139D20C
	public void SetClubID(short clubid) { }

	// RVA: 0x139D214 Offset: 0x139D214 VA: 0x139D214
	public void SetSquadModalFlag(bool squadModal) { }

	// RVA: 0x139D220 Offset: 0x139D220 VA: 0x139D220
	public void SetPanel(GameObject newPanel) { }
}

// Namespace: 
