// namespace: (global)
// kind: class
// source: dump.cs lines 524462-524549

public class ChallengeSelectScreen : MonoBehaviour // TypeDefIndex: 10261
{
	// Fields
	[SerializeField] // RVA: 0xE474B8 Offset: 0xE474B8 VA: 0xE474B8
	private Text title; // 0x18
	[SerializeField] // RVA: 0xE474C8 Offset: 0xE474C8 VA: 0xE474C8
	private Text listHeader; // 0x20
	[SerializeField] // RVA: 0xE474D8 Offset: 0xE474D8 VA: 0xE474D8
	private Button backButton; // 0x28
	[SerializeField] // RVA: 0xE474E8 Offset: 0xE474E8 VA: 0xE474E8
	private Button completedToggleButton; // 0x30
	private GameObject challengeCategoryScreen; // 0x38
	private GameObject mainChallengeList; // 0x40
	private GameObject challengeDifficultyContainer; // 0x48
	private GameObject challengeDifficultyList; // 0x50
	private GameObject mainChallengeRow; // 0x58
	private GameObject challengeCompletedList; // 0x60
	private GameObject challengeCompletedContainer; // 0x68
	public MainChallenge challengeDifficultySelected; // 0x70
	public ChallengeData challengeDataSelected; // 0x78
	public string challengeIDSelected; // 0x80
	private int challengeIndexSelected; // 0x88
	private short countryCodeSelected; // 0x8C
	private Sprite ratingFull; // 0x90
	private Sprite ratingEmpty; // 0x98
	private ChallengeSelectScreen.ChallengeSelectView view; // 0xA0

	// Methods

	// RVA: 0x12F72F0 Offset: 0x12F72F0 VA: 0x12F72F0
	private void Awake() { }

	// RVA: 0x12F7408 Offset: 0x12F7408 VA: 0x12F7408
	private void OnEnable() { }

	// RVA: 0x12F740C Offset: 0x12F740C VA: 0x12F740C
	private void LaunchChallengeSelectScreen() { }

	// RVA: 0x12F7B24 Offset: 0x12F7B24 VA: 0x12F7B24
	private void ChangeView() { }

	// RVA: 0x12F7CE8 Offset: 0x12F7CE8 VA: 0x12F7CE8
	private void ChangeView(ChallengeSelectScreen.ChallengeSelectView challengeSelectView) { }

	// RVA: 0x12F7790 Offset: 0x12F7790 VA: 0x12F7790
	private void PopulateMainChallengeList() { }

	// RVA: 0x12F7E9C Offset: 0x12F7E9C VA: 0x12F7E9C
	public void PopulateChallengeList(GameObject categoryScreen, ChallengeData challengeData, int challengeID) { }

	// RVA: 0x12F81AC Offset: 0x12F81AC VA: 0x12F81AC
	private void PopulateDifficultys(ChallengeData challenge) { }

	// RVA: 0x12F94C0 Offset: 0x12F94C0 VA: 0x12F94C0
	private void SetDifficultyRating(GameObject ratingBar, int difficulty) { }

	// RVA: 0x12F9584 Offset: 0x12F9584 VA: 0x12F9584
	private void SelectChallenge(int challengeIndex) { }

	// RVA: 0x12F967C Offset: 0x12F967C VA: 0x12F967C
	private void PopulateChosenCountries(int countryCode) { }

	// RVA: 0x12F986C Offset: 0x12F986C VA: 0x12F986C
	public void LaunchChallenge() { }

	[IteratorStateMachineAttribute] // RVA: 0xE5E7F4 Offset: 0xE5E7F4 VA: 0xE5E7F4
	// RVA: 0x12F98AC Offset: 0x12F98AC VA: 0x12F98AC
	public IEnumerator StartChallenge(short clubID, int countryCode) { }

	// RVA: 0x12F9960 Offset: 0x12F9960 VA: 0x12F9960
	private void SetTrophyAwardUI(MainChallenge challenge, GameObject trophyContainer, int trophyAwarded) { }

	// RVA: 0x12F9AE8 Offset: 0x12F9AE8 VA: 0x12F9AE8
	private void PopulateCompletedChallenges(ChallengeData challenge) { }

	// RVA: 0x12FA1D0 Offset: 0x12FA1D0 VA: 0x12FA1D0
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5E858 Offset: 0xE5E858 VA: 0xE5E858
	// RVA: 0x12FA1D8 Offset: 0x12FA1D8 VA: 0x12FA1D8
	private void <LaunchChallengeSelectScreen>b__22_0() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5E868 Offset: 0xE5E868 VA: 0xE5E868
	// RVA: 0x12FA228 Offset: 0x12FA228 VA: 0x12FA228
	private void <LaunchChallengeSelectScreen>b__22_1() { }
}

// Namespace: 
