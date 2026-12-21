// namespace: (global)
// kind: class
// source: dump.cs lines 524749-524929

public class ClubPickerScreen : MonoBehaviour // TypeDefIndex: 10272
{
	// Fields
	private static UI ui; // 0x0
	public ContinetalPickerScreen contpickerScreen; // 0x18
	public bool modalMode; // 0x20
	private int continentSelectedForFlags; // 0x24
	private static int countryIndex; // 0x8
	private static int leagueIndex; // 0xC
	private static int clubIndex; // 0x10
	private static int countryCodeSelected; // 0x14
	private static int leagueCodeSelected; // 0x18
	private static int clubCodeSelected; // 0x1C
	private static short clubIdPicked; // 0x20
	public static List<int> countriesSelected; // 0x28
	private static Dictionary<int, List<int>> leaguesSelected; // 0x30
	private static Dictionary<int, List<short>> clubsSelected; // 0x38
	public List<string> countryFlags; // 0x28
	private GameObject clubList; // 0x30
	private GameObject[] newTeamBoxes; // 0x38
	public Sprite StarOn; // 0x40
	public Sprite StarOff; // 0x48
	public Sprite StarHalf; // 0x50
	[HeaderAttribute] // RVA: 0xE474F8 Offset: 0xE474F8 VA: 0xE474F8
	public Text expectedPostionText; // 0x58
	public Text budgetText; // 0x60
	public Text selectTeam; // 0x68
	public Text countriesToSelect; // 0x70
	public Text backButtonText; // 0x78
	[HeaderAttribute] // RVA: 0xE47530 Offset: 0xE47530 VA: 0xE47530
	public Button backBtn; // 0x80
	public Button leagueSettings; // 0x88

	// Methods

	// RVA: 0x1490DF4 Offset: 0x1490DF4 VA: 0x1490DF4
	private void Start() { }

	// RVA: 0x1491144 Offset: 0x1491144 VA: 0x1491144
	private void Close() { }

	// RVA: 0x14912B0 Offset: 0x14912B0 VA: 0x14912B0
	private void Awake() { }

	// RVA: 0x1491410 Offset: 0x1491410 VA: 0x1491410
	private void UpdateSelectedCountryCount() { }

	// RVA: 0x149179C Offset: 0x149179C VA: 0x149179C
	private void ClearCountryList() { }

	// RVA: 0x14918E0 Offset: 0x14918E0 VA: 0x14918E0
	private void ClearLeagueList() { }

	// RVA: 0x1491A38 Offset: 0x1491A38 VA: 0x1491A38
	private void drawLeaguesFromSelectedCountries() { }

	// RVA: 0x1492128 Offset: 0x1492128 VA: 0x1492128
	public void DrawCountryList() { }

	// RVA: 0x14923D4 Offset: 0x14923D4 VA: 0x14923D4
	private void SelectContinent(List<int> continentCountries) { }

	// RVA: 0x14932E8 Offset: 0x14932E8 VA: 0x14932E8
	public void DrawClubPickerChina() { }

	// RVA: 0x14935C0 Offset: 0x14935C0 VA: 0x14935C0
	private void GetClubImagesWithTimeout(int leagueID = -1, int countryID = -1) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5E878 Offset: 0xE5E878 VA: 0xE5E878
	// RVA: 0x1493274 Offset: 0x1493274 VA: 0x1493274
	public IEnumerator GrabImagesThenShowClubPicker(int leagueID = -1, int countryID = -1, bool showClubPicker = True) { }

	// RVA: 0x1494C74 Offset: 0x1494C74 VA: 0x1494C74
	private void DoneWithImageLoading(object res) { }

	// RVA: 0x14927A8 Offset: 0x14927A8 VA: 0x14927A8
	private void PopulateAvailableLeaguesClubs() { }

	// RVA: 0x1491AE4 Offset: 0x1491AE4 VA: 0x1491AE4
	public void DrawClubPicker(int leagueID = 0, int countryID = 0) { }

	// RVA: 0x1496FB0 Offset: 0x1496FB0 VA: 0x1496FB0
	public void SetupCounrtyPickerModal(GameObject modal) { }

	// RVA: 0x1497B60 Offset: 0x1497B60 VA: 0x1497B60
	private void SelectDeselectAll(bool selecting, List<string> countryPickerFlags, GameObject optionsPanel) { }

	// RVA: 0x1494C78 Offset: 0x1494C78 VA: 0x1494C78
	public void DrawFlags(bool firstTimeOpen) { }

	// RVA: 0x1497F6C Offset: 0x1497F6C VA: 0x1497F6C
	private void DeselectCountries(GameObject optionsPanel) { }

	// RVA: 0x1498070 Offset: 0x1498070 VA: 0x1498070
	public void SearchForClub(string searchString) { }

	// RVA: 0x14986E8 Offset: 0x14986E8 VA: 0x14986E8
	public void SelectClubFromSearch(string value, Dictionary<short, string> searchResults) { }

	// RVA: 0x14986C8 Offset: 0x14986C8 VA: 0x14986C8
	private static bool SearchString(string clubName, string searchString) { }

	// RVA: 0x1493534 Offset: 0x1493534 VA: 0x1493534
	private void ResetScreen() { }

	// RVA: 0x1498B84 Offset: 0x1498B84 VA: 0x1498B84
	private void ResetText() { }

	// RVA: 0x1498F24 Offset: 0x1498F24 VA: 0x1498F24
	private void DrawClubPickerCountries() { }

	// RVA: 0x1499284 Offset: 0x1499284 VA: 0x1499284
	private string ChangeCountry(int countrySelectedIndex) { }

	// RVA: 0x14953F0 Offset: 0x14953F0 VA: 0x14953F0
	private void DrawLeagues() { }

	// RVA: 0x149940C Offset: 0x149940C VA: 0x149940C
	private string ChangeLeague(int leagueSelectedIndex) { }

	// RVA: 0x14959A8 Offset: 0x14959A8 VA: 0x14959A8
	private void DrawClubs() { }

	// RVA: 0x1499A64 Offset: 0x1499A64 VA: 0x1499A64
	private void SelectTeam(GameObject teamsPanel, int teamToSelect) { }

	// RVA: 0x1499850 Offset: 0x1499850 VA: 0x1499850
	private int calculateExpectedPosition(int clubChosen) { }

	// RVA: 0x14995E4 Offset: 0x14995E4 VA: 0x14995E4
	private void calculateStarRating(GameObject container, int clubChosen) { }

	// RVA: 0x1499C28 Offset: 0x1499C28 VA: 0x1499C28
	private string ChangeClubs(int clubSelectedIndex) { }

	// RVA: 0x1499E64 Offset: 0x1499E64 VA: 0x1499E64
	public void LaunchPickClubCoroutine(short clubID) { }

	// RVA: 0x1493724 Offset: 0x1493724 VA: 0x1493724
	private HashSet<string> GetChosenCountryClubImageInfo(int selectedLeagueID = -1, int selectedCountryID = -1) { }

	[IteratorStateMachineAttribute] // RVA: 0xE5E8DC Offset: 0xE5E8DC VA: 0xE5E8DC
	// RVA: 0x1499E90 Offset: 0x1499E90 VA: 0x1499E90
	public IEnumerator PickClub(short clubID) { }

	// RVA: 0x1499F3C Offset: 0x1499F3C VA: 0x1499F3C
	private void RunNewUserLandingScreenAnalyticsTest() { }

	// RVA: 0x149A32C Offset: 0x149A32C VA: 0x149A32C
	private void HideClubPickerUI() { }

	// RVA: 0x14999F4 Offset: 0x14999F4 VA: 0x14999F4
	private void GetAndPlayClubPopUps(GameObject obj) { }

	// RVA: 0x149A47C Offset: 0x149A47C VA: 0x149A47C
	public static short getPickedClubID() { }

	// RVA: 0x149A4E4 Offset: 0x149A4E4 VA: 0x149A4E4
	public void .ctor() { }

	// RVA: 0x149A56C Offset: 0x149A56C VA: 0x149A56C
	private static void .cctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5E940 Offset: 0xE5E940 VA: 0xE5E940
	// RVA: 0x149A67C Offset: 0x149A67C VA: 0x149A67C
	private void <DrawCountryList>b__36_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5E950 Offset: 0xE5E950 VA: 0xE5E950
	// RVA: 0x149A71C Offset: 0x149A71C VA: 0x149A71C
	private void <DrawCountryList>b__36_1() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5E960 Offset: 0xE5E960 VA: 0xE5E960
	// RVA: 0x149A7BC Offset: 0x149A7BC VA: 0x149A7BC
	private void <DrawCountryList>b__36_2() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5E970 Offset: 0xE5E970 VA: 0xE5E970
	// RVA: 0x149A85C Offset: 0x149A85C VA: 0x149A85C
	private void <DrawClubPicker>b__43_1() { }
}

// Namespace: 
